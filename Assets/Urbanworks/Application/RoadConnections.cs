using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        private readonly struct Cut
        {
            public readonly double T;
            public readonly long Node;
            public readonly Point Position;
            public Cut(double t,long node,Point p){T=t;Node=node;Position=p;}
        }

        public bool SnapToRoad(Point input,double radius,out Point result)
            =>SnapToRoad(input,radius,out result,0,0);

        public bool SnapToRoad(Point input,double radius,out Point result,long excludedNode,long excludedRoad=0)
        {
            if(NearestEndpoint(input,0,radius,out result,excludedNode)!=0)return true;
            return FindAxis(input,radius,false,out result,excludedNode,excludedRoad)!=null;
        }

        // A seleção cobre a seção inteira. O encaixe fica restrito ao eixo
        // dentro da tolerância do cursor e dá prioridade a nós existentes.
        public PhysicalRoad FindAxis(Point input,double radius,bool includeWidth,out Point projection)
            =>FindAxis(input,radius,includeWidth,out projection,0,0);

        public PhysicalRoad FindAxis(Point input,double radius,bool includeWidth,out Point projection,
            long excludedNode,long excludedRoad=0)
        {
            PhysicalRoad best=null;
            double nearest=double.PositiveInfinity;
            projection=input;
            var local=RoadsNear(input,radius);
            for(int i=0;i<local.Count;i++)
            {
                var road=local[i];
                if(road.Id==excludedRoad || road.StartId==excludedNode || road.EndId==excludedNode)continue;
                var path=road.Path;
                double t=path.Project(input);
                if(Math.Abs(path.HeightAt(path.DistanceAt(t)))>1e-6)continue;
                var p=path.At(t);
                if(InsideRingTrim(road,path.DistanceAt(t)))continue;
                double d=(input-p).Length;
                double limit=includeWidth?Math.Max(radius,path.Width*.5):radius;
                if(d>limit || d>nearest || (d==nearest && best!=null && road.Id>=best.Id))continue;
                nearest=d;projection=p;best=road;
            }
            return best;
        }

        internal bool InsideRingTrim(PhysicalRoad road,double station)=>
            Layout.CircleAt(road.StartId)!=null && station<Layout.Trim(road.Id,true) ||
            Layout.CircleAt(road.EndId)!=null && road.Path.Length-station<Layout.Trim(road.Id,false);

        private Change SplitAtCrossings(string profile,Alignment path,long a,long b,long next,out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;
            var incoming=new List<Cut>{new Cut(0,a,path.Start),new Cut(1,b,path.End)};
            var before=new List<PhysicalRoad>();
            var replacements=new List<PhysicalRoad>();
            var additions=new List<PhysicalRoad>();
            var splits=new Dictionary<long,RoadLineage>();
            long id=nextRoad;
            foreach(var old in roads)
            {
                var axis=old.Path;
                var cuts=new List<Cut>{new Cut(0,old.StartId,axis.Start),new Cut(1,old.EndId,axis.End)};
                var hits=new List<(double A,double B)>(path.Crossings(axis));
                // Um T sobre uma curva pode acabar entre a corda e o eixo.
                void Endpoint(double t)
                {
                    var p=path.At(t);
                    double s=axis.Project(p);
                    if((axis.At(s)-p).Length<1e-7)hits.Add((t,s));
                    p=axis.At(t);
                    s=path.Project(p);
                    if((path.At(s)-p).Length<1e-7)hits.Add((s,t));
                }
                Endpoint(0);Endpoint(1);
                foreach(var hit in hits)
                {
                    double t=hit.A,s=hit.B;
                    if(Math.Abs(path.HeightAt(path.DistanceAt(t))-axis.HeightAt(axis.DistanceAt(s)))>1e-6)
                    {
                        error="Desnível sem estrutura validada";
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.GradeConflict,path.At(t),0,id,old.Id);
                        return null;
                    }
                    Point p=path.At(t);
                    int ni=incoming.FindIndex(c=>(c.Position-p).Length<1e-6);
                    int oi=cuts.FindIndex(c=>(c.Position-p).Length<1e-6);
                    if(ni>=0 && oi>=0)
                    {
                        if(incoming[ni].Node!=cuts[oi].Node)
                        {
                            error="Pontas incompatíveis";
                            diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,p,
                                incoming[ni].Node,id,old.Id);
                            return null;
                        }
                        continue;
                    }
                    long node;
                    if(ni>=0){node=incoming[ni].Node;p=incoming[ni].Position;}
                    else if(oi>=0){node=cuts[oi].Node;p=cuts[oi].Position;}
                    else
                    {
                        node=NearestEndpoint(p,path.HeightAt(path.DistanceAt(t)),1e-6,out var snapped);
                        if(node!=0)p=snapped;
                        else
                        {
                            for(int k=1;k<old.NodeIds.Count-1;k++)
                                if((old.Position(k)-p).Length<1e-6){node=old.NodeIds[k];break;}
                            if(node==0)node=next++;
                        }
                    }
                    if(ni<0)incoming.Add(new Cut(t,node,p));
                    if(oi<0)cuts.Add(new Cut(s,node,p));
                }
                if(cuts.Count==2)continue;
                before.Add(old);
                if(!Pieces(axis,old.ProfileId,old.Id,cuts,out error))return null;
            }
            long firstNew=id;
            if(!Pieces(path,profile,0,incoming,out error))return null;
            replacements.AddRange(additions);
            return CheckedChange(before.ToArray(),replacements.ToArray(),next,out error,firstNew,out diagnostic,splits:splits);

            bool Pieces(Alignment source,string key,long original,List<Cut> cuts,out string reason)
            {
                cuts.Sort((x,y)=>x.T.CompareTo(y.T));
                reason="";
                for(int i=1;i<cuts.Count;i++)
                {
                    var first=cuts[i-1];var last=cuts[i];
                    Alignment piece=source;
                    if(cuts.Count>2 && !source.Slice(first.T,last.T,first.Position,last.Position,out piece,out reason))
                        return false;
                    bool reuse=i==1 && original!=0;
                    var ids=Allocate(piece,first.Node,last.Node,ref next);
                    var road=new PhysicalRoad(reuse?original:id++,key,piece,ids);
                    (reuse?replacements:additions).Add(road);
                    if(original!=0)
                        splits.Add(road.Id,new RoadLineage(road,RoadLineageKind.Split,original,
                            source.DistanceAt(first.T),source.DistanceAt(last.T)));
                }
                return true;
            }
        }

        // Contacts are accepted only within 1e-6 m of both axes (Crossings and Touch), so a
        // 1 mm margin on the control-point boxes never discards a contact found below.
        private const double ContactMargin=1e-3;

        private static bool NewContact(PhysicalRoad a,PhysicalRoad b,out Point location)
        {
            location=default;
            if(!a.Path.HullBoxesMeet(b.Path,ContactMargin))return false;
            foreach(var hit in a.Path.Crossings(b.Path))
            {
                long x=hit.A<1e-8?a.StartId:hit.A>1-1e-8?a.EndId:0;
                long y=hit.B<1e-8?b.StartId:hit.B>1-1e-8?b.EndId:0;
                if(x==0 || x!=y){location=a.Path.At(hit.A);return true;}
            }
            return Touch(a,b,out location) || Touch(b,a,out location);
            static bool Touch(PhysicalRoad source,PhysicalRoad target,out Point contact)
            {
                var axis=target.Path;
                bool Interior(Point p,out Point point)
                {
                    double t=axis.Project(p);
                    var q=axis.At(t);
                    if(t<=1e-8 || t>=1-1e-8 || (q-p).Length>=1e-6){point=default;return false;}
                    point=q;
                    return true;
                }
                if(Interior(source.Path.Start,out contact))return true;
                return Interior(source.Path.End,out contact);
            }
        }

        private Change CheckedChange(PhysicalRoad[] before,PhysicalRoad[] after,long next,out string error,long firstNew,out SpatialDiagnostic? diagnostic,
            PhysicalRoad[] removed=null,IReadOnlyDictionary<long,Roundabout> rings=null,
            Dictionary<long,RoadLineage> splits=null,Dictionary<long,long> replaced=null)
        {
            diagnostic=null;
            var plan=new List<PhysicalRoad>(roads);
            for(int i=0;i<before.Length;i++)plan[slots[before[i].Id]]=after[i];
            for(int i=before.Length;i<after.Length;i++)plan.Add(after[i]);
            if(removed!=null)foreach(var road in removed)plan.Remove(road);
            if(!BindRings(plan,ref rings,ref next,out error))return null;
            if(!JunctionLayout.TryPlan(plan,out var layout,out error,out diagnostic,profiles,Layout,null,rings))return null;
            var footprints=new RoadFootprint(layout);
            foreach(var edited in after)
                foreach(var other in plan)
                    if(edited.Id!=other.Id && footprints.Intersects(edited,other,out var hit))
                    {
                        diagnostic=hit;
                        error="As vias se sobrepõem. Afaste os eixos.";
                        return null;
                    }

            var changed=new HashSet<long>();
            foreach(var road in after)if(road.Id>=firstNew)changed.Add(road.Id);
            var junctions=new List<IReadOnlyList<JunctionLayout.Arm>>();
            foreach(var arms in layout.Groups)
            {
                if(arms.Count<2)continue;
                foreach(var arm in arms)
                    if(changed.Contains(arm.Road.Id)){junctions.Add(arms);break;}
            }
            var change=new Change(this,before,after,next,junctions,layout,replaced);
            var kept=new HashSet<long>();
            foreach(var road in after)foreach(long id in road.NodeIds)kept.Add(id);
            foreach(long id in layout.Rings.Keys)kept.Add(id);
            var retired=new SortedSet<long>();
            foreach(var road in before)foreach(long id in road.NodeIds)if(!kept.Contains(id))retired.Add(id);
            if(removed!=null)foreach(var road in removed)foreach(long id in road.NodeIds)if(!kept.Contains(id))retired.Add(id);
            foreach(var pair in Layout.Rings)
            {
                var current=layout.CircleAt(pair.Key);
                if(current==pair.Value)continue;
                if(current==null && !ends.ContainsKey(pair.Key))retired.Add(pair.Key);
                foreach(long node in pair.Value.Graph.Nodes.Keys)
                    if(current==null || !current.Graph.Nodes.ContainsKey(node))retired.Add(node);
            }
            change.RetiredNodes=new List<long>(retired);
            if(removed!=null)
            {
                change.Removed=new (PhysicalRoad,int)[removed.Length];
                for(int i=0;i<removed.Length;i++)change.Removed[i]=(removed[i],slots[removed[i].Id]);
            }
            // Frontage contact and geometric sampling margins. U08.5 adds its applicable setbacks.
            change.Delta=new NetworkDelta(change,Layout,LotNetworkGeometry.Contact+LotNetworkGeometry.SamplingAllowance,splits);
            if(!EvaluateLots(change,plan,out error,out diagnostic))return null;
            return change;
        }
    }
}
