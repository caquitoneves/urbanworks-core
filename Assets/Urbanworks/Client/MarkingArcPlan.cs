using System;
using System.Collections.Generic;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    internal sealed class MarkingArcPlan
    {
        internal sealed class Piece
        {
            // Traços resolvidos por recorte (linha inicial, divisa). Conservados para que a próxima
            // preparação reaproveite a peça inteira (M4.5d).
            private readonly Dictionary<(int row,int band),List<ResolvedStroke>> strokes=
                new Dictionary<(int,int),List<ResolvedStroke>>();
            private Dictionary<(int row,int band),List<StrokePhases.PhaseSlice>> slots=
                new Dictionary<(int,int),List<StrokePhases.PhaseSlice>>();
            // Distribuição da peça anterior, reaproveitada quando todas as partes foram herdadas (M4.5d).
            private Dictionary<(int row,int band),List<StrokePhases.PhaseSlice>> inheritedSlots;

            // Entradas que determinam a peça, comparadas exatamente na próxima preparação.
            internal object Source;
            internal PhysicalRoad RoadA,RoadB;
            internal Band[] BandsA,BandsB;
            internal IMarkingResolver Resolver;
            internal double StartTrim,EndTrim;
            internal Crosswalk First,Last;
            internal (double,bool) PhaseA,PhaseB;
            // Seções da via calculadas uma única vez e compartilhadas com a malha (M4.5e).
            internal List<(Point left,Point right,double distance)> Rows;

            public void Add((int,int) slot,IReadOnlyList<ResolvedStroke> list)
            {
                if(list.Count==0)return;
                if(!strokes.TryGetValue(slot,out var target))strokes.Add(slot,target=new List<ResolvedStroke>());
                target.AddRange(list);
            }

            public void Collect(List<ResolvedStroke> target)
            {
                foreach(var list in strokes.Values)target.AddRange(list);
            }

            internal IEnumerable<ResolvedStroke> Strokes()
            {
                foreach(var list in strokes.Values)foreach(var stroke in list)yield return stroke;
            }

            // Mesma peça com os mesmos traços; as fases são resolvidas de novo pela geração vigente.
            internal Piece CarryFrom()
            {
                var copy=new Piece{Source=Source,RoadA=RoadA,RoadB=RoadB,BandsA=BandsA,BandsB=BandsB,Resolver=Resolver,
                    StartTrim=StartTrim,EndTrim=EndTrim,First=First,Last=Last,PhaseA=PhaseA,PhaseB=PhaseB,Rows=Rows};
                foreach(var entry in strokes)copy.strokes.Add(entry.Key,entry.Value);
                copy.inheritedSlots=slots;
                return copy;
            }

            public void Resolve(StrokePhases.Result phases,StrokePhases.Result previous=null)
            {
                if(inheritedSlots!=null && previous!=null)
                {
                    bool same=true;
                    foreach(var stroke in Strokes())if(!phases.SameSlices(previous,stroke)){same=false;break;}
                    var inherited=inheritedSlots;
                    inheritedSlots=null;
                    if(same){slots=inherited;return;}
                }
                foreach(var entry in strokes)
                {
                    var ordered=new List<StrokePhases.PhaseSlice>();
                    foreach(var stroke in entry.Value)
                    {
                        var parts=phases.SlicesOf(stroke);
                        // A malha conserva a ordem física mesmo com a fase percorrendo o arco ao contrário.
                        if(parts.Count==2 && Math.Min(parts[0].From,parts[0].To)>Math.Min(parts[1].From,parts[1].To))
                        {
                            ordered.Add(parts[1]);
                            ordered.Add(parts[0]);
                        }
                        else ordered.AddRange(parts);
                    }
                    slots.Add(entry.Key,ordered);
                }
            }

            public IReadOnlyList<StrokePhases.PhaseSlice> SlicesAt((int,int) slot)
            {
                if(slots.TryGetValue(slot,out var parts))return parts;
                return Array.Empty<StrokePhases.PhaseSlice>();
            }

            // Compara a assinatura das divisas, emendas e fases exatamente.
            public static bool SameArc(Piece left,Piece right)
            {
                if(ReferenceEquals(left,right))return true;
                if(left==null || right==null)return false;
                if(ReferenceEquals(left.slots,right.slots))return true;
                if(left.slots.Count!=right.slots.Count)return false;
                foreach(var entry in left.slots)
                {
                    var a=entry.Value;
                    var b=right.SlicesAt(entry.Key);
                    if(a.Count!=b.Count)return false;
                    for(int i=0;i<a.Count;i++)
                    {
                        var x=a[i];var y=b[i];
                        if(x.From!=y.From || x.To!=y.To || x.OriginNode!=y.OriginNode ||
                            !x.Stroke.Boundary.Equals(y.Stroke.Boundary) ||
                            x.Stroke.StrokeIndex!=y.Stroke.StrokeIndex || !x.Stroke.Spec.Equals(y.Stroke.Spec) ||
                            !x.SamePhases(y))return false;
                    }
                }
                return true;
            }
        }

        private readonly Dictionary<(bool node,long id),Piece> paint=new Dictionary<(bool,long),Piece>();
        public MarkingChains Chains {get;}
        // Arcos e fases desta geração. A próxima preparação os consulta (M4.5a) e os compartilha
        // quando as entradas coincidem exatamente; o plano não guarda a geração anterior.
        internal StrokeArcWork Work {get;}
        internal StrokePhases.Result Phases {get;}
        // M4.5d/e: peças reaproveitadas inteiras e reconstruídas; seções calculadas pelo plano.
        internal int ReusedPieces {get;private set;}
        internal int RebuiltPieces {get;private set;}
        internal int SectionsComputed {get;private set;}

        public MarkingArcPlan(JunctionLayout layout,Func<string,Band[]> bandsOf,IMarkingResolver resolver,MarkingArcPlan previous=null)
        {
            // M4.5e: cadeias herdadas onde nenhum nó mudou.
            Chains=MarkingChains.Build(layout,previous?.Chains);
            if(resolver==null)return;
            var roads=new Dictionary<long,PhysicalRoad>();
            foreach(var node in layout.Nodes)
                foreach(var arm in node.Value)roads[arm.Road.Id]=arm.Road;

            var work=Work=new StrokeArcWork(previous?.Work);
            // Uma peça anterior vale inteira quando todas as entradas que a determinam coincidem:
            // a mesma via ou transição (objetos imutáveis), perfil, resolvedor, recortes e travessias,
            // a coordenada da cadeia e, para cada divisa desenhada, as mesmas relações na cadeia.
            bool SameChains(Piece old)
            {
                foreach(var stroke in old.Strokes())
                    if(!Chains.Boundaries.SameRelations(previous.Chains.Boundaries,stroke.Boundary))return false;
                return true;
            }
            Piece Reuse((bool,long) key,Func<Piece,bool> same)
            {
                if(previous==null || !previous.paint.TryGetValue(key,out var old) || !same(old) || !SameChains(old))return null;
                var piece=old.CarryFrom();
                work.Carry(piece.Strokes());
                ReusedPieces++;
                return piece;
            }
            foreach(var road in roads.Values)
            {
                var key=(false,road.Id);
                var bands=bandsOf(road.ProfileId);
                double start=layout.Trim(road.Id,true),end=layout.Trim(road.Id,false);
                var first=layout.Crossing(road.Id,true);var last=layout.Crossing(road.Id,false);
                var phase=Chains.Phase(road.Id);
                var piece=Reuse(key,old=>ReferenceEquals(old.Source,road) && ReferenceEquals(old.BandsA,bands) &&
                    ReferenceEquals(old.Resolver,resolver) && old.StartTrim.Equals(start) && old.EndTrim.Equals(end) &&
                    ReferenceEquals(old.First,first) && ReferenceEquals(old.Last,last) && old.PhaseA.Equals(phase));
                if(piece==null)
                {
                    piece=new Piece{Source=road,BandsA=bands,Resolver=resolver,StartTrim=start,EndTrim=end,
                        First=first,Last=last,PhaseA=phase};
                    new StripBuffers(piece,resolver,work).AppendRoad(road,bands,layout,false,Chains);
                    SectionsComputed++;
                    RebuiltPieces++;
                }
                paint.Add(key,piece);
            }
            foreach(var node in layout.Nodes)
            {
                var patch=node.Value[0].Patch;
                if(patch==null || !patch.IsTransition)continue;
                var key=(true,node.Key);
                var ra=roads[patch.RoadA];var rb=roads[patch.RoadB];
                var bandsA=bandsOf(ra.ProfileId);var bandsB=bandsOf(rb.ProfileId);
                var phaseA=Chains.Phase(ra.Id);var phaseB=Chains.Phase(rb.Id);
                var piece=Reuse(key,old=>ReferenceEquals(old.Source,patch) && ReferenceEquals(old.RoadA,ra) &&
                    ReferenceEquals(old.RoadB,rb) && ReferenceEquals(old.BandsA,bandsA) && ReferenceEquals(old.BandsB,bandsB) &&
                    ReferenceEquals(old.Resolver,resolver) && old.PhaseA.Equals(phaseA) && old.PhaseB.Equals(phaseB));
                if(piece==null)
                {
                    piece=new Piece{Source=patch,RoadA=ra,RoadB=rb,BandsA=bandsA,BandsB=bandsB,Resolver=resolver,
                        PhaseA=phaseA,PhaseB=phaseB};
                    new StripBuffers(piece,resolver,work).TransitionLines(patch,id=>roads[id],bandsOf,Chains);
                    RebuiltPieces++;
                }
                paint.Add(key,piece);
            }

            var strokes=new List<ResolvedStroke>();
            foreach(var piece in paint.Values)piece.Collect(strokes);
            var phases=Phases=StrokePhases.Compute(strokes,Chains.Boundaries,previous:previous?.Phases);
            foreach(var piece in paint.Values)piece.Resolve(phases,previous?.Phases);
        }

        public Piece At((bool,long) key)=>paint.TryGetValue(key,out var piece)?piece:null;
    }
}
