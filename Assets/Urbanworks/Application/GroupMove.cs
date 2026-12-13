using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        public Change MoveGroup(IEnumerable<long> roadIds,IEnumerable<long> nodeIds,Point delta,
            out string error,out SpatialDiagnostic? diagnostic)
        {
            diagnostic=null;error="Seleção ou deslocamento inválido";
            if(!delta.Finite || delta.Length<1e-6)return null;
            var nodes=new HashSet<long>(nodeIds);
            foreach(long id in roadIds)
            {
                var road=Road(id);
                if(road==null)return null;
                nodes.Add(road.StartId);nodes.Add(road.EndId);
            }
            var affected=new SortedSet<long>();
            foreach(long id in nodes)
            {
                if(!ends.TryGetValue(id,out var node))return null;
                affected.UnionWith(node.Arms);
                long near=NearestEndpoint(node.Point+delta,node.Height,1e-6,out _);
                if(near!=0 && !nodes.Contains(near))
                {
                    diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.ConnectionConflict,node.Point+delta,near);
                    return null;
                }
            }
            if(affected.Count==0)return null;
            var before=new List<PhysicalRoad>();
            var after=new List<PhysicalRoad>();
            long next=nextNode;
            foreach(long id in affected)
            {
                var road=Road(id);
                var a=road.Path;
                bool first=nodes.Contains(road.StartId),last=nodes.Contains(road.EndId);
                Alignment path;
                if(first && last)
                {
                    if(!Alignment.TryCreate(a.Start+delta,a.Control+delta,a.End+delta,a.Width,a.Grade,out path,out error))return null;
                }
                else if(!road.MoveEndpoint(first?road.StartId:road.EndId,(first?a.Start:a.End)+delta,out path,out error))return null;
                var moved=new PhysicalRoad(id,road.ProfileId,path,Allocate(path,road.StartId,road.EndId,ref next,road));
                foreach(var other in roads)
                    if(!affected.Contains(other.Id) && NewContact(moved,other,out var contact))
                    {
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.UnintendedCrossing,contact,0,id,other.Id);
                        error="O movimento criaria outro cruzamento";return null;
                    }
                foreach(var other in after)
                    if(NewContact(moved,other,out var hit))
                    {
                        diagnostic=new SpatialDiagnostic(SpatialDiagnosticKind.UnintendedCrossing,hit,0,id,other.Id);
                        error="O movimento criaria outro cruzamento";return null;
                    }
                before.Add(road);after.Add(moved);
            }
            return CheckedChange(before.ToArray(),after.ToArray(),next,out error,0,out diagnostic);
        }
    }
}
