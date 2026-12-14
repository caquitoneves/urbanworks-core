using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public enum PickKind { None, Node, Junction, Road, Arc, PerimeterNode }

    // Resultado de consulta em planta. Não guarda referências mutáveis da rede:
    // identidades persistentes e medidas no estado canônico da revisão consultada.
    public readonly struct NetworkPick
    {
        public readonly PickKind Kind;
        public readonly long NodeId, RoadId, ArcId;
        // Segmento (span) da via, faixa do perfil a partir da borda esquerda e seu tipo.
        public readonly int Span, Band;
        public readonly string BandKind;
        // Estaca ao longo do eixo e afastamento lateral (positivo à esquerda).
        public readonly double Station, Offset;
        public readonly int Arms;
        public readonly long Revision;
        public readonly Point Location;

        internal NetworkPick(PickKind kind,long node,long road,int span,int band,string bandKind,
            double station,double offset,int arms,long revision,Point location,long arc=0)
        {
            ArcId=arc;Kind=kind;NodeId=node;RoadId=road;Span=span;Band=band;BandKind=bandKind;
            Station=station;Offset=offset;Arms=arms;Revision=revision;Location=location;
        }

        public bool IsEmpty=>Kind==PickKind.None;
        public bool SameTarget(NetworkPick other)=>Kind==other.Kind && ArcId==other.ArcId && NodeId==other.NodeId &&
            RoadId==other.RoadId && Span==other.Span && Band==other.Band;
    }

    public sealed partial class Sketchbook
    {
        public PhysicalRoad Road(long id)=>slots.TryGetValue(id,out int slot)?roads[slot]:null;

        public Band[] Bands(string profile)=>profiles!=null && profiles.TryGetValue(profile,out var bands)?bands:null;

        // Ordem: pontas e junções dentro do raio do cursor, superfície das junções, seção das vias.
        // A consulta é em planta; desníveis sobrepostos não são distinguidos.
        public NetworkPick Pick(Point p,double nodeRadius)
        {
            long nodeId=0;
            double nearest=nodeRadius*nodeRadius;
            Point nodeAt=default;
            void Offer(long id,Point q)
            {
                var d=q-p;double dd=d.Dot(d);
                if(dd>nearest || dd==nearest && nodeId!=0 && id>nodeId)return;
                nearest=dd;nodeId=id;nodeAt=q;
            }
            // Só pontas e junções: passagens internas são técnicas e não são selecionáveis.
            foreach(var pair in ends)Offer(pair.Key,pair.Value.Point);
            foreach(var pair in RingsNear(p,nodeRadius))
            {
                var ring=pair.Value;
                foreach(var n in ring.Graph.Nodes)Offer(n.Key,ring.At(ring.Center.Value,n.Value,ring.Radius));
            }
            if(nodeId!=0 && !ends.ContainsKey(nodeId))
                return new NetworkPick(PickKind.PerimeterNode,nodeId,0,-1,-1,null,0,0,Degree(nodeId),Revision,nodeAt);
            if(nodeId!=0)
                return new NetworkPick(PickKind.Node,nodeId,0,-1,-1,null,0,0,NodeDegree(nodeId),Revision,nodeAt);

            foreach(var pair in RingsNear(p,nodeRadius))
            {
                var ring=pair.Value;
                var d=p-ring.Center.Value;
                if(d.Length<ring.Inner || d.Length>ring.Outer)continue;
                long arc=ring.Graph.ArcAt(Math.Atan2(d.Z,d.X));
                if(arc!=0)return new NetworkPick(PickKind.Arc,pair.Key,0,-1,-1,null,0,0,0,Revision,p,arc);
                return default;
            }
            foreach(var pair in Layout.Nodes)
            {
                var patch=pair.Value[0].Patch;
                if(patch==null)continue;
                foreach(var face in patch.Faces)
                    if(Inside(p,face.A.P,face.B.P,face.C.P))
                        return new NetworkPick(PickKind.Junction,pair.Key,face.RoadId,-1,face.BandIndex,face.Kind,
                            0,0,pair.Value.Count,Revision,pair.Value[0].Origin);
            }

            PhysicalRoad best=null;
            double bestOffset=double.PositiveInfinity,bestT=0;
            foreach(var road in roads)
            {
                var path=road.Path;
                double t=path.Project(p);
                double station=path.DistanceAt(t);
                // Fora do recorte a seção pertence à junção, não à via.
                if(station<Layout.Trim(road.Id,true)-1e-9 || station>path.Length-Layout.Trim(road.Id,false)+1e-9)continue;
                double offset=(p-path.At(t)).Dot(path.TangentAt(t).Left);
                if(Math.Abs(offset)>path.Width*.5+1e-9 || Math.Abs(offset)>=Math.Abs(bestOffset))continue;
                best=road;bestOffset=offset;bestT=t;
            }
            if(best==null)return default;
            int span=0;
            while(span<best.Path.Spans.Count-1 && bestT>best.Path.Spans[span].To)span++;
            int band=-1;string kind=null;
            var bands=Bands(best.ProfileId);
            if(RoadSection.TryCreate(bands,best.Path.Width,out var section,out _))
            {
                double x=section.Width*.5-bestOffset;
                var slice=section.Scan();
                while(slice.MoveNext())
                {
                    band=slice.Index;kind=slice.Element.kind;
                    if(x<=slice.To+1e-9)break;
                }
            }
            return new NetworkPick(PickKind.Road,0,best.Id,span,band,kind,best.Path.DistanceAt(bestT),
                bestOffset,0,Revision,best.Path.At(bestT));
        }

        // Via entre junções: a unidade visual de seleção. Atravessa nós de continuidade
        // em linha (grau 2, sem recorte) e para em junções, esquinas em L, pontas livres
        // ou ao fechar um anel. Os segmentos
        // internos de até 100 m não interferem. Ordem: da ponta inicial para a final.
        public List<PhysicalRoad> Stretch(long roadId)
        {
            var list=new List<PhysicalRoad>();
            var first=Road(roadId);
            if(first==null)return list;
            list.Add(first);
            var seen=new HashSet<long>{first.Id};
            void Walk(long node,bool forward)
            {
                while(ends.TryGetValue(node,out var joint) && joint.Arms.Count==2)
                {
                    // Esquina em L também tem grau 2, mas é junção: só o nó em linha (sem recorte) continua.
                    foreach(long id in joint.Arms)
                    {
                        var arm=roads[slots[id]];
                        if(Layout.Trim(arm.Id,arm.StartId==node)>0)return;
                    }
                    PhysicalRoad next=null;
                    foreach(long id in joint.Arms)if(!seen.Contains(id))next=roads[slots[id]];
                    if(next==null)return;
                    seen.Add(next.Id);
                    if(forward)list.Add(next);else list.Insert(0,next);
                    node=next.StartId==node?next.EndId:next.StartId;
                }
            }
            Walk(first.EndId,true);
            Walk(first.StartId,false);
            return list;
        }

        public bool TryNode(long id,out Point position)
        {
            position=default;
            foreach(var ring in Layout.Rings.Values)
                if(ring.Graph.Nodes.TryGetValue(id,out double a))
                {position=ring.At(ring.Center.Value,a,ring.Radius);return true;}
            if(ends.TryGetValue(id,out var node)){position=node.Point;return true;}
            foreach(var road in roads)
                for(int i=1;i<road.NodeIds.Count-1;i++)
                    if(road.NodeIds[i]==id){position=road.Position(i);return true;}
            return false;
        }

        // Nós intermediários não estão em ends: grau 2 por definição.
        private int NodeDegree(long id)=>ends.TryGetValue(id,out var node)?node.Arms.Count:2;

        private static bool Inside(Point p,Point a,Point b,Point c)
        {
            double Side(Point u,Point v)=>(v.X-u.X)*(p.Z-u.Z)-(v.Z-u.Z)*(p.X-u.X);
            double d1=Side(a,b),d2=Side(b,c),d3=Side(c,a);
            bool negative=d1<0 || d2<0 || d3<0,positive=d1>0 || d2>0 || d3>0;
            return !(negative && positive);
        }
    }
}
