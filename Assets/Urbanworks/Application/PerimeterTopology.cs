using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        // Os eixos físicos prolongam-se até a origem do recorte. A adjacência
        // viária usa o contato na borda, inclusive em componentes separados.
        public long TopologicalEndpoint(PhysicalRoad road,bool start)
        {
            long id=start?road.StartId:road.EndId;
            var ring=Layout.CircleAt(id);
            return ring==null?id:ring.Graph.Ports[road.Id];
        }

        public IEnumerable<long> Neighbors(long id)
        {
            foreach(var ring in Layout.Rings.Values)
                if(ring.Graph.Nodes.ContainsKey(id))
                    foreach(var arc in ring.Graph.Arcs.Values)
                    {
                        if(arc.From==id)yield return arc.To;
                        if(arc.To==id)yield return arc.From;
                    }
            foreach(var road in roads)
            {
                long a=TopologicalEndpoint(road,true),b=TopologicalEndpoint(road,false);
                if(a==id)yield return b;
                if(b==id)yield return a;
            }
        }

        private static double ContactAngle(PhysicalRoad road,long id,double radius)
        {
            bool start=road.StartId==id;
            var path=road.Path;
            var center=start?path.Start:path.End;
            double lo=0,hi=1;
            for(int i=0;i<50;i++)
            {
                double t=(lo+hi)*.5;
                if((path.At(start?t:1-t)-center).Length<radius)lo=t;
                else hi=t;
            }
            var d=path.At(start?hi:1-hi)-center;
            return Math.Atan2(d.Z,d.X);
        }

        private bool BindRings(List<PhysicalRoad> plan,ref IReadOnlyDictionary<long,Roundabout> specs,
            ref long next,out string error,bool migrate=false,bool strict=false)
        {
            error=null;
            specs??=Layout.Rings;
            if(specs.Count==0)return true;
            var result=new Dictionary<long,Roundabout>(specs);
            var arms=new Dictionary<long,List<PhysicalRoad>>();
            void Add(long id,PhysicalRoad road)
            {
                if(!result.ContainsKey(id))return;
                if(!arms.TryGetValue(id,out var list))arms[id]=list=new List<PhysicalRoad>();
                list.Add(road);
            }
            foreach(var road in plan){Add(road.StartId,road);Add(road.EndId,road);}
            foreach(var pair in specs)
            {
                var ring=pair.Value;
                long id=pair.Key;
                var graph=ring.Graph??Layout.CircleAt(id)?.Graph??RingGraph.Seed(255,ref next);
                var ports=new Dictionary<long,long>();
                if(arms.TryGetValue(id,out var list))foreach(var road in list)
                {
                    double angle=ContactAngle(road,id,ring.Outer);
                    double tolerance=1e-6/ring.Radius;
                    long node=graph.NodeAt(angle,tolerance);
                    bool known=graph.Ports.TryGetValue(road.Id,out long old) && old==node;
                    if(strict && !known){error="Vínculo de acesso inconsistente.";return false;}
                    if(node==0)graph=graph.Split(angle,tolerance,ref next,out node,migrate);
                    if(graph==null || (!known && !migrate && graph.Incidence(node)==0))
                    {error="Acesso em abertura da rotatória.";return false;}
                    ports.Add(road.Id,node);
                }
                if(strict && graph.Ports.Count!=ports.Count){error="Acesso inexistente.";return false;}
                graph=graph.Bind(ports);
                if(graph!=ring.Graph)result[id]=ring.WithGraph(graph);
            }
            specs=result;
            return true;
        }

        public Change SplitArc(long id,long arc,Point at,out string error)
        {
            error="Escolha o interior de um arco.";
            var ring=Layout.CircleAt(id);
            if(ring==null || !at.Finite)return null;
            var d=at-ring.Center.Value;
            double angle=Math.Atan2(d.Z,d.X);
            if(d.Length<ring.Inner || d.Length>ring.Outer || arc==0 || ring.Graph.ArcAt(angle)!=arc)return null;
            long next=nextNode;
            var graph=ring.Graph.Split(angle,1e-6/ring.Radius,ref next,out _);
            if(graph==ring.Graph)return null;
            var rings=new Dictionary<long,Roundabout>(Layout.Rings){[id]=ring.WithGraph(graph)};
            var affected=new List<PhysicalRoad>();
            var arms=Layout.ArmsAt(id);
            if(arms!=null)foreach(var arm in arms)affected.Add(arm.Road);
            return CheckedChange(affected.ToArray(),affected.ToArray(),next,out error,0,out _,null,rings);
        }
    }
}
