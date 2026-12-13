using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;

namespace Urbanworks.Domain
{
    // Cada arco percorre a circunferência da Roundabout em ângulo crescente (X,Z).
    public sealed class RingGraph
    {
        public readonly struct Arc
        {
            public readonly long Id,From,To;
            public readonly double Start,Sweep;
            public double End=>Start+Sweep;
            internal Arc(long id,long from,long to,double start,double end)
            {Id=id;From=from;To=to;Start=start;Sweep=Normalize(end-start);}
        }

        public const double Turn=2*Math.PI;
        public static double Normalize(double a)=>a<0?(a%Turn+Turn)%Turn:a%Turn;
        public readonly IReadOnlyDictionary<long,double> Nodes;
        public readonly IReadOnlyDictionary<long,Arc> Arcs;
        // ID da via -> nó de contato. O centro continua sendo a origem de recorte.
        public readonly IReadOnlyDictionary<long,long> Ports;

        private RingGraph(Dictionary<long,double> nodes,Dictionary<long,Arc> arcs,Dictionary<long,long> ports)
        {
            Nodes=new ReadOnlyDictionary<long,double>(nodes);
            Arcs=new ReadOnlyDictionary<long,Arc>(arcs);
            Ports=new ReadOnlyDictionary<long,long>(ports);
        }

        public static RingGraph Restore(Dictionary<long,double> nodes,List<(long id,long from,long to)> edges,
            Dictionary<long,long> ports,double tolerance)
        {
            var order=new List<long>(nodes.Keys);
            order.Sort((x,y)=>nodes[x].CompareTo(nodes[y]));
            var successor=new Dictionary<long,long>();
            for(int i=0;i<order.Count;i++)
            {
                long a=order[i],b=order[(i+1)%order.Count];
                if(!(nodes[a]>=0 && nodes[a]<Turn) || Normalize(nodes[b]-nodes[a])<=tolerance)return null;
                successor.Add(a,b);
            }
            var arcs=new Dictionary<long,Arc>();
            var used=new HashSet<long>(ports.Values);
            foreach(var e in edges)
            {
                if(!successor.TryGetValue(e.from,out long to) || to!=e.to)return null;
                successor.Remove(e.from);
                var arc=new Arc(e.id,e.from,to,nodes[e.from],nodes[to]);
                if(arc.Sweep>Roundabout.Step+1e-9)return null;
                arcs.Add(e.id,arc);used.Add(e.from);used.Add(to);
            }
            if(arcs.Count==0 || !used.SetEquals(nodes.Keys))return null;
            return new RingGraph(new Dictionary<long,double>(nodes),arcs,new Dictionary<long,long>(ports));
        }

        public static RingGraph Seed(byte mask,ref long next)
        {
            var nodes=new Dictionary<long,double>();
            var arcs=new Dictionary<long,Arc>();
            long first=next;
            next=checked(next+8);
            for(int i=0;i<8;i++)
                if((mask&(1<<i))!=0)
                {
                    long a=first+i,b=first+(i+1)%8;
                    nodes[a]=Normalize((i-.5)*Roundabout.Step);
                    nodes[b]=Normalize((i+.5)*Roundabout.Step);
                    arcs.Add(next,new Arc(next,a,b,nodes[a],nodes[b]));
                    next=checked(next+1);
                }
            return new RingGraph(nodes,arcs,new Dictionary<long,long>());
        }

        public long NodeAt(double angle,double tolerance)
        {
            foreach(var p in Nodes)
                if(Math.Abs(Math.IEEERemainder(angle-p.Value,Turn))<=tolerance)return p.Key;
            return 0;
        }

        public long ArcAt(double angle)
        {
            foreach(var a in Arcs.Values)
                if(Normalize(angle-a.Start)<a.Sweep)return a.Id;
            return 0;
        }

        public int Incidence(long id)
        {
            int count=0;
            foreach(var a in Arcs.Values)if(a.From==id || a.To==id)count++;
            return count;
        }

        public double Boundary(double angle)
        {
            double distance=Turn;
            foreach(double a in Nodes.Values)
            {
                double d=Normalize(a-angle);
                if(d>1e-10 && d<distance)distance=d;
            }
            return angle+distance;
        }

        // Como em SegmentTopology, o lado inicial conserva o ID original.
        public RingGraph Split(double angle,double tolerance,ref long next,out long node,bool legacy=false)
        {
            angle=Normalize(angle);
            node=NodeAt(angle,tolerance);
            if(node!=0)return this;
            long id=ArcAt(angle);
            if(id==0 && !legacy)return null;
            node=next;
            next=checked(next+1);
            var nodes=new Dictionary<long,double>(Nodes){[node]=angle};
            var arcs=new Dictionary<long,Arc>(Arcs);
            if(id!=0)
            {
                var a=arcs[id];
                arcs[id]=new Arc(id,a.From,node,a.Start,angle);
                arcs.Add(next,new Arc(next,node,a.To,angle,nodes[a.To]));
                next=checked(next+1);
            }
            return new RingGraph(nodes,arcs,new Dictionary<long,long>(Ports));
        }

        public RingGraph Bind(Dictionary<long,long> ports)
        {
            bool same=ports.Count==Ports.Count;
            foreach(var p in ports)if(!Ports.TryGetValue(p.Key,out long id) || id!=p.Value)same=false;
            return same?this:Prune(new Dictionary<long,Arc>(Arcs),ports);
        }

        private RingGraph Prune(Dictionary<long,Arc> arcs,Dictionary<long,long> ports)
        {
            var nodes=new Dictionary<long,double>();
            foreach(var a in arcs.Values){nodes[a.From]=Nodes[a.From];nodes[a.To]=Nodes[a.To];}
            foreach(long p in ports.Values)nodes[p]=Nodes[p];
            return new RingGraph(nodes,arcs,new Dictionary<long,long>(ports));
        }

        public RingGraph Without(long id)
        {
            var arcs=new Dictionary<long,Arc>(Arcs);
            if(!arcs.Remove(id))return null;
            return Prune(arcs,new Dictionary<long,long>(Ports));
        }
    }
}
