using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public Change ChangeProfile(long id,string profile,out string reason)
        {
            var road=Road(id);
            reason="Perfil indisponível";
            if(road==null || profile==null || road.ProfileId==profile || profiles==null ||
                !profiles.TryGetValue(profile,out var bands))return null;
            double width=0;
            foreach(var band in bands)width+=band.width;
            var a=road.Path;
            if(!Alignment.TryCreate(a.Start,a.Control,a.End,width,a.Grade,out var path,out reason))return null;
            long next=nextNode;
            var changed=new PhysicalRoad(id,profile,path,Allocate(path,road.StartId,road.EndId,ref next,road));
            return CheckedChange(new[]{road},new[]{changed},next,out reason,0,out _);
        }

        public Change RemoveRoad(long id,out string reason)
        {
            var road=Road(id);
            reason="Via indisponível";
            if(road==null)return null;
            var affected=new SortedSet<long>(ends[road.StartId].Arms);
            affected.UnionWith(ends[road.EndId].Arms);
            affected.Remove(id);
            var adjacent=new List<PhysicalRoad>();
            foreach(long key in affected)adjacent.Add(Road(key));
            var neighbors=adjacent.ToArray();
            return CheckedChange(neighbors,neighbors,nextNode,out reason,0,out _,new[]{road});
        }
    }
}
