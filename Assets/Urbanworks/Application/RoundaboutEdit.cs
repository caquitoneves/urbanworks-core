using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        // Pontas livres são substituídas pelo centro apenas na proposta. Os
        // braços já conectados preservam o nó, mesmo ao ajustar o raio.
        public Change EditRing(long node,Point center,Roundabout ring,IEnumerable<long> tips,
            IReadOnlyDictionary<long,double> angles,out string error)
        {
            error="Escolha um nó ou pelo menos três pontas livres.";
            if(!center.Finite || (node!=0 && !ends.ContainsKey(node)))return null;
            long next=nextNode;
            var selected=new SortedDictionary<long,long>();
            if(node==0)node=next++;
            else
            {
                center=ends[node].Point;
                foreach(long id in ends[node].Arms)selected.Add(id,node);
            }
            if(tips!=null)foreach(long tip in tips)
            {
                if(!ends.TryGetValue(tip,out var endpoint) || endpoint.Arms.Count!=1 || tip==node)return null;
                foreach(long id in endpoint.Arms)if(!selected.TryAdd(id,tip))return null;
            }
            if(selected.Count<3)return null;
            var before=new List<PhysicalRoad>();var after=new List<PhysicalRoad>();
            foreach(var item in selected)
            {
                var r=Road(item.Key);
                before.Add(r);
                var path=r.Path;
                bool start=r.StartId==item.Value;
                bool rotate=angles!=null && angles.ContainsKey(r.Id);
                if(!rotate && item.Value==node){after.Add(r);continue;}
                if(!rotate)
                {
                    if(!r.MoveEndpoint(item.Value,center,out path,out error))return null;
                }
                else
                {
                    double angle=angles[r.Id];
                    var far=start?path.End:path.Start;
                    var h=center+new Point(Math.Cos(angle),Math.Sin(angle))*((far-center).Length*.5);
                    if(!Alignment.TryCreate(start?center:far,h,start?far:center,path.Width,path.Grade,out path,out error))return null;
                }
                var ids=Allocate(path,start?node:r.StartId,start?r.EndId:node,ref next,r);
                after.Add(new PhysicalRoad(r.Id,r.ProfileId,path,ids));
            }
            error="O acesso criaria outro cruzamento. Reposicione a entrada.";
            for(int i=0;i<after.Count;i++)
            {
                if(after[i]==before[i])continue;
                foreach(var other in roads)
                    if(!selected.ContainsKey(other.Id) && NewContact(after[i],other,out _))return null;
                for(int j=0;j<after.Count;j++)
                    if(j!=i && NewContact(after[i],after[j],out _))return null;
            }
            var rings=new Dictionary<long,Roundabout>(Layout.Rings);
            if(ring==null){if(!rings.Remove(node))return null;}
            else rings[node]=ring;
            return CheckedChange(before.ToArray(),after.ToArray(),next,out error,0,out _,null,rings);
        }
    }
}
