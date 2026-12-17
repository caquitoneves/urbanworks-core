using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Uma proposta pertence à sessão e à revisão que a produziu. Seus IDs são
    // tentativos até Commit. Undo não devolve IDs ao contador.
    public sealed partial class Sketchbook
    {
        private readonly Dictionary<string,Band[]> profiles;
        // Temporary U08.5 scenario parameters, from the Strategic Plan §5.2.
        private readonly SetbackRules setbacks;
        public JunctionLayout Layout {get;private set;}
        // Natural ground of the city. Not persisted yet (TERR section, U08.6): every network opens on FlatTerrain.Zero.
        public ITerrain Terrain {get;} = FlatTerrain.Zero;
        public Sketchbook(IReadOnlyDictionary<string,Band[]> catalog=null,CrosswalkProfile crossings=null)
            :this(new SetbackRules(3,1.5,2),catalog,crossings)
        {
        }

        public Sketchbook(SetbackRules setbacks,IReadOnlyDictionary<string,Band[]> catalog=null,CrosswalkProfile crossings=null)
        {
            this.setbacks=setbacks;
            if(catalog!=null)
            {
                profiles=new Dictionary<string,Band[]>();
                foreach(var pair in catalog)
                    profiles[pair.Key]=Array.ConvertAll(pair.Value,b=>new Band{kind=b.kind,direction=b.direction,width=b.width});
            }
            JunctionLayout.TryPlan(Array.Empty<PhysicalRoad>(),out var empty,out _,profiles,null,crossings);
            Layout=empty;
        }

        public sealed class Change
        {
            internal readonly Sketchbook Owner;
            internal JunctionLayout Proposed;
            internal readonly IReadOnlyDictionary<long,Roundabout> OldRings,NewRings;
            public JunctionLayout PreviewLayout=>Proposed;
            public int Rebuilt {get;}
            public long BuildTicks {get;}
            internal readonly long Version, NextNode;
            internal readonly PhysicalRoad[] Before;
            public IReadOnlyList<PhysicalRoad> After { get; }
            public IReadOnlyList<IReadOnlyList<JunctionLayout.Arm>> Junctions {get;}
            // Vias retiradas pela operação, com a posição que ocupavam. A fusão registra
            // aqui o ID removido e, em Replaced, o ID que o substitui.
            internal (PhysicalRoad Road,int Index)[] Removed=Array.Empty<(PhysicalRoad,int)>();
            public IReadOnlyDictionary<long,long> Replaced {get;}
            public NetworkDelta Delta {get;internal set;}
            public IReadOnlyList<LotAssessmentChange> LotAssessments {get;internal set;}=Array.Empty<LotAssessmentChange>();
            // Nós que existiam nas vias alteradas e deixam de existir (Desfazer os restaura).
            public IReadOnlyList<long> RetiredNodes {get;internal set;}=Array.Empty<long>();
            public IReadOnlyList<PhysicalRoad> RemovedRoads {get{var list=new PhysicalRoad[Removed.Length];for(int i=0;i<list.Length;i++)list[i]=Removed[i].Road;return list;}}
            internal Change(Sketchbook owner,PhysicalRoad[] before,PhysicalRoad[] after,long next,
                List<IReadOnlyList<JunctionLayout.Arm>> junctions,JunctionLayout layout, Dictionary<long,long> replaced)
            {
                OldRings=owner.Layout.Rings;NewRings=layout.Rings;
                Proposed=layout;Rebuilt=layout.Rebuilt;BuildTicks=layout.BuildTicks;
                Owner=owner;Version=owner.Revision;Before=before;
                Junctions=junctions.AsReadOnly();After=Array.AsReadOnly(after);NextNode=next;
                Replaced=new System.Collections.ObjectModel.ReadOnlyDictionary<long,long>(
                    replaced??new Dictionary<long,long>());
            }
        }

        private sealed class Junction
        {
            public readonly Point Point;
            public readonly double Height;
            public readonly HashSet<long> Arms=new HashSet<long>();
            public Junction(Point point,double height){Point=point;Height=height;}
        }

        private readonly Dictionary<long,Junction> ends=new Dictionary<long,Junction>();
        private readonly Dictionary<long,int> slots=new Dictionary<long,int>();
        private readonly List<PhysicalRoad> roads=new List<PhysicalRoad>();
        // One undoable step of the city (ADR 0010 §4): a network change, a lot change, or both. Undo
        // reverts the territorial part first and the network part last; Redo applies them in reverse.
        private sealed class Entry
        {
            public readonly Change Network;
            public readonly LotChange Lots;
            public Entry(Change network,LotChange lots){Network=network;Lots=lots;}
        }
        private readonly List<Entry> history=new List<Entry>();
        private int cursor;
        private long nextNode=1,nextRoad=1;
        public long Revision {get; private set;}
        public int Count=>roads.Count;
        public bool CanUndo=>cursor>0;
        public bool CanRedo=>cursor<history.Count;
        public PhysicalRoad this[int index]=>roads[index];
        public int Degree(long id)
        {
            if(ends.TryGetValue(id,out var node))return node.Arms.Count;
            foreach(var ring in Layout.Rings.Values)if(ring.Graph.Nodes.ContainsKey(id))
            {
                int degree=ring.Graph.Incidence(id);
                foreach(long port in ring.Graph.Ports.Values)if(port==id)degree++;
                return degree;
            }
            return 0;
        }

        public long NearestEndpoint(Point point,double height,double radius,out Point snapped)
            =>NearestEndpoint(point,height,radius,out snapped,0);

        public long NearestEndpoint(Point point,double height,double radius,out Point snapped,long excludedNode)
        {
            snapped=point;
            long best=0;
            double limit=radius*radius;
            foreach(var pair in NodesNear(point,Math.Abs(radius)))
            {
                if(pair.Key==excludedNode)continue;
                var node=pair.Value;
                if(Math.Abs(node.Height-height)>1e-6)continue;
                var delta=node.Point-point;
                double distance=delta.Dot(delta);
                if(distance>limit || (distance==limit && best!=0 && pair.Key>best))continue;
                limit=distance;best=pair.Key;snapped=node.Point;
            }
            return best;
        }

        private static long[] Allocate(Alignment path,long a,long b,ref long next,PhysicalRoad previous=null)
        {
            var ids=new long[path.Spans.Count+1];
            ids[0]=a;
            ids[ids.Length-1]=b;
            for(int i=1;i<ids.Length-1;i++)
                ids[i]=previous!=null && previous.NodeIds.Count==ids.Length?previous.NodeIds[i]:next++;
            return ids;
        }

        // Coincidência das tangentes na mesma direção cria braços sobrepostos.
        private bool Overlap(long node,Point direction,long except=0)
            =>Overlap(node,direction,out _,except);

        private bool Overlap(long node,Point direction,out long conflictingRoad,long except=0)
        {
            conflictingRoad=0;
            if(!ends.TryGetValue(node,out var joint))return false;
            foreach(long id in joint.Arms)
                if(id!=except && (roads[slots[id]].Outward(node)-direction).Length<1e-8)
                {conflictingRoad=id;return true;}
            return false;
        }

        private long ConnectionId(Point point,double height)
        {
            foreach(long key in Layout.Isolated.Keys)
                if((Layout.CircleAt(key).Center.Value-point).Length<1e-7 && Math.Abs(height)<1e-6)return key;
            long id=NearestEndpoint(point,height,0,out _);
            if(id!=0)return id;
            foreach(var road in roads)
                for(int i=1;i<road.NodeIds.Count-1;i++)
                    if((road.Position(i)-point).Length<1e-8 && Math.Abs(road.Elevation(i)-height)<1e-6)
                        return road.NodeIds[i];
            return 0;
        }

        public Change Propose(string profile,Alignment path,out string error)
            =>Propose(profile,path,out error,out _);

        public Change Propose(string profile,Alignment path,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            error="Perfil ou traçado inválido";
            if(path==null || string.IsNullOrWhiteSpace(profile))return null;
            long next=nextNode;
            long a=ConnectionId(path.Start,path.Grade.StartHeight);
            long b=ConnectionId(path.End,path.Grade.EndHeight);
            if(a==0)a=next++;
            if(b==0)b=next++;
            if(a==b)
            {
                error="Saída já ocupada";
                diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,path.Start,a);
                return null;
            }
            if(Overlap(a,path.TangentAt(0),out long atStart))
            {
                error="Saída já ocupada";
                diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,ends[a].Point,a,atStart);
                return null;
            }
            if(Overlap(b,path.TangentAt(1)*-1,out long atEnd))
            {
                error="Saída já ocupada";
                diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,ends[b].Point,b,atEnd);
                return null;
            }
            return SplitAtCrossings(profile,path,a,b,next,out error,out diagnostic);
        }

        public Change Move(long node,Point target,out string error)
            =>Move(node,target,out error,out _);

        public Change Move(long node,Point target,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            error="Ponta indisponível";
            if(!target.Finite || !ends.TryGetValue(node,out var anchor))return null;
            if((target-anchor.Point).Length<1e-6)return null;
            long ringId=RimAt(target,1e-6,out _);
            if(ringId!=0)
            {
                error="Conecte uma ponta livre à borda.";
                if(anchor.Arms.Count!=1 || Layout.CircleAt(node)!=null)return null;
                foreach(long roadId in anchor.Arms)
                {
                    var old=Road(roadId);
                    bool start=old.StartId==node;
                    if(old.StartId==ringId || old.EndId==ringId ||
                       !old.MoveEndpoint(node,target,out var visible,out error) ||
                       !ExtendToRing(ringId,visible,start,out var extended,out error))return null;
                    long counter=nextNode;
                    var ids=Allocate(extended,start?ringId:old.StartId,start?old.EndId:ringId,ref counter,old);
                    var replacement=new PhysicalRoad(old.Id,old.ProfileId,extended,ids);
                    foreach(var other in roads)
                        if(other.Id!=old.Id && NewContact(replacement,other,out var conflict))
                        {
                            error="O acesso criaria outro cruzamento.";
                            diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,conflict,other.Id);
                            return null;
                        }
                    return CheckedChange(new[]{old},new[]{replacement},counter,out error,0,out diagnostic);
                }
            }
            long nearby=NearestEndpoint(target,anchor.Height,1e-6,out var snappedTarget);
            if(nearby!=0)
            {
                error="A fusão requer uma junção";
                diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,snappedTarget,nearby);
                return null;
            }

            var arms=new List<long>(anchor.Arms);
            arms.Sort();
            var before=new PhysicalRoad[arms.Count];
            var after=new PhysicalRoad[arms.Count];
            long next=nextNode;
            for(int i=0;i<arms.Count;i++)
            {
                var road=roads[slots[arms[i]]];
                if(!road.MoveEndpoint(node,target,out var path,out error))return null;
                var ids=Allocate(path,road.StartId,road.EndId,ref next,road);
                var moved=new PhysicalRoad(road.Id,road.ProfileId,path,ids);
                long other=node==road.StartId?road.EndId:road.StartId;
                if(Overlap(other,moved.Outward(other),out long occupied,road.Id))
                {
                    error="Saída já ocupada";
                    diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,ends[other].Point,
                        other,road.Id,occupied);
                    return null;
                }
                for(int j=0;j<i;j++)
                    if((after[j].Outward(node)-moved.Outward(node)).Length<1e-8)
                    {
                        error="Saída já ocupada";
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,target,node,
                            after[j].Id,moved.Id);
                        return null;
                    }
                before[i]=road;after[i]=moved;
            }
            error="";
            // Arrastar preserva a topologia. A subdivisão é exclusiva da criação.
            for(int i=0;i<after.Length;i++)
            {
                foreach(var other in roads)
                    if(!anchor.Arms.Contains(other.Id) && NewContact(after[i],other,out var contact))
                    {
                        error="O movimento criaria outro cruzamento";
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.UnintendedCrossing,contact,0,
                            after[i].Id,other.Id);
                        return null;
                    }
                for(int j=0;j<i;j++)
                    if(NewContact(after[i],after[j],out var contact))
                    {
                        error="O movimento criaria outro cruzamento";
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.UnintendedCrossing,contact,0,
                            after[i].Id,after[j].Id);
                        return null;
                    }
            }
            return CheckedChange(before,after,next,out error,0,out diagnostic);
        }

        private void Link(PhysicalRoad road)
        {
            void Attach(long id,Point point,double height)
            {
                if(!ends.TryGetValue(id,out var node))ends.Add(id,node=new Junction(point,height));
                node.Arms.Add(road.Id);
            }
            Attach(road.StartId,road.Path.Start,road.Path.Grade.StartHeight);
            Attach(road.EndId,road.Path.End,road.Path.Grade.EndHeight);
        }

        private void Unlink(PhysicalRoad road)
        {
            void Detach(long id)
            {
                if(ends[id].Arms.Remove(road.Id) && ends[id].Arms.Count==0)ends.Remove(id);
            }
            Detach(road.StartId);
            Detach(road.EndId);
        }

        // Primeiro vêm as substituições com ID preservado, depois os novos
        // trechos. Desfazer remove só o sufixo da operação e restaura os originais.
        private void Reindex()
        {
            slots.Clear();
            for(int i=0;i<roads.Count;i++)slots.Add(roads[i].Id,i);
        }

        private void Apply(Change change,bool forward)
        {
            int existing=change.Before.Length;
            if(!forward && change.Removed.Length>0)
            {
                // Reinserção na posição original: a ordem da rede e o UWR1 voltam idênticos.
                var removed=new List<(PhysicalRoad Road,int Index)>(change.Removed);
                removed.Sort((a,b)=>a.Index.CompareTo(b.Index));
                foreach(var item in removed){roads.Insert(item.Index,item.Road);Link(item.Road);}
                Reindex();
            }
            if(!forward)
                for(int i=change.After.Count-1;i>=existing;i--)
                {
                    var road=change.After[i];
                    Unlink(road);slots.Remove(road.Id);roads.RemoveAt(roads.Count-1);
                }
            for(int i=0;i<existing;i++)Unlink(roads[slots[change.Before[i].Id]]);
            for(int i=0;i<existing;i++)
            {
                var road=forward?change.After[i]:change.Before[i];
                roads[slots[road.Id]]=road;
                Link(road);
            }
            if(forward)
                for(int i=existing;i<change.After.Count;i++)
                {
                    var road=change.After[i];
                    slots.Add(road.Id,roads.Count);roads.Add(road);Link(road);
                }
            if(forward && change.Removed.Length>0)
            {
                var removed=new List<(PhysicalRoad Road,int Index)>(change.Removed);
                removed.Sort((a,b)=>b.Index.CompareTo(a.Index));
                foreach(var item in removed){Unlink(roads[item.Index]);roads.RemoveAt(item.Index);}
                Reindex();
            }
            if(forward && change.Proposed!=null)Layout=change.Proposed;
            else
            {
                if(!JunctionLayout.TryPlan(roads,out var restored,out string error,profiles,Layout,null,forward?change.NewRings:change.OldRings))
                    throw new InvalidOperationException(error);
                Layout=restored;
            }
            change.Proposed=null;
            Revision++;
        }

        public bool Commit(Change change)
        {
            if(change==null || change.Owner!=this || change.Version!=Revision)return false;
            Apply(change,true);
            Lots.Apply(change.LotAssessments,true);
            history.RemoveRange(cursor,history.Count-cursor);
            history.Add(new Entry(change,null));cursor++;
            nextNode=change.NextNode;
            nextRoad+=change.After.Count-change.Before.Length;
            // A fusão não devolve o ID removido ao contador: identificadores nunca são reutilizados.
            return true;
        }

        public void Undo()
        {
            if(!CanUndo)return;
            var entry=history[--cursor];
            if(entry.Lots!=null)
            {
                Lots.Apply(entry.Lots,false);Lots.Apply(entry.Lots.Assessments,false);
                if(entry.Network==null)Revision++;
            }
            if(entry.Network!=null){Lots.Apply(entry.Network.LotAssessments,false);Apply(entry.Network,false);}
        }

        public void Redo()
        {
            if(!CanRedo)return;
            var entry=history[cursor++];
            if(entry.Network!=null){Apply(entry.Network,true);Lots.Apply(entry.Network.LotAssessments,true);}
            if(entry.Lots!=null)
            {
                Lots.Apply(entry.Lots,true);Lots.Apply(entry.Lots.Assessments,true);
                if(entry.Network==null)Revision++;
            }
        }
    }
}
