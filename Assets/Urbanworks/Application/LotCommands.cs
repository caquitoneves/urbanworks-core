using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Lot commands (U08.3). Each command proposes a LotChange without touching the state; Commit applies
    // it and records it in the shared history. Authoritative boundaries always come from the caller as
    // validated LotPolygon: PolygonOps only checks overlap and coverage, never produces a lot boundary.
    public sealed partial class Sketchbook
    {
        // Lots may touch but not overlap. Overlap and coverage are measured on quantized results, so the
        // structural tolerance follows the quantization (0.1 mm): 1e-4 m² per metre of perimeter involved.
        public const double LotToleranceRate=1.0e-4;

        public LotBook Lots {get;}=new LotBook();

        public LotChange CreateLot(LotPolygon boundary,out LotDiagnostic diagnostic)
            =>CreateLot(boundary,Array.Empty<LotFrontage>(),out diagnostic);

        public LotChange CreateLot(LotPolygon boundary,IReadOnlyList<LotFrontage> frontages,out LotDiagnostic diagnostic)
        {
            var lot=new Lot(Lots.NextLotId,boundary);
            if(Overlaps(lot.Boundary,null,out diagnostic))return null;
            var ordered=new List<LotFrontage>(frontages??throw new ArgumentNullException(nameof(frontages)));
            ordered.Sort((a,b)=>a.EdgeIndex==b.EdgeIndex?a.Start.CompareTo(b.Start):a.EdgeIndex.CompareTo(b.EdgeIndex));
            for(int i=0;i<ordered.Count;i++)
            {
                var f=ordered[i];
                if(f.EdgeIndex<0 || f.EdgeIndex>=boundary.Count || !Point.IsFinite(f.Start) || !Point.IsFinite(f.End) ||
                    f.Start<0 || f.RoadId<=0 || f.RoadId>=nextRoad)
                {
                    diagnostic=new LotDiagnostic(LotRefusal.InvalidFrontage,lot.Id,f.RoadId);
                    return null;
                }
                double length=boundary.EdgeLength(f.EdgeIndex);
                if(f.End>length && f.End-length<=1e-9)
                    ordered[i]=f=new LotFrontage(f.EdgeIndex,f.Start,length,f.RoadId);
                if(f.End<=f.Start || f.End>length ||
                    i>0 && ordered[i-1].EdgeIndex==f.EdgeIndex && ordered[i-1].End>f.Start)
                {
                    diagnostic=new LotDiagnostic(LotRefusal.InvalidFrontage,lot.Id,f.RoadId);
                    return null;
                }
            }
            return AssessLots(LotChangeKind.Create,Array.Empty<Lot>(),new[]{lot},Lots.NextLotId+1,out diagnostic,ordered);
        }

        public LotChange ReshapeLot(long lotId,LotPolygon boundary,out LotDiagnostic diagnostic)
        {
            if(!Lots.TryGet(lotId,out var old)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,lotId);return null;}
            if(old.Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lotId);return null;}
            if(Overlaps(boundary,new[]{lotId},out diagnostic))return null;
            return AssessLots(LotChangeKind.Reshape,new[]{old},new[]{new Lot(lotId,boundary,old.Definition)},Lots.NextLotId,out diagnostic);
        }

        public LotChange MoveLotVertex(long lotId,int vertex,Point to,out LotDiagnostic diagnostic)
        {
            if(!Lots.TryGet(lotId,out var old)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,lotId);return null;}
            if(old.Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lotId);return null;}
            var ring=new Point[old.Boundary.Count];
            for(int i=0;i<ring.Length;i++)ring[i]=old.Boundary.Vertices[i];
            if(vertex<0 || vertex>=ring.Length)throw new ArgumentOutOfRangeException(nameof(vertex));
            ring[vertex]=to;
            if(!LotPolygon.TryCreate(ring,out var boundary,out var fault,out _))
            {
                diagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,lotId,0,fault);
                return null;
            }
            if(Overlaps(boundary,new[]{lotId},out diagnostic))return null;
            return AssessLots(LotChangeKind.Reshape,new[]{old},new[]{new Lot(lotId,boundary,old.Definition)},Lots.NextLotId,
                out diagnostic,deformed:ring);
        }

        public LotChange DeleteLot(long lotId,out LotDiagnostic diagnostic)
        {
            if(!Lots.TryGet(lotId,out var old)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,lotId);return null;}
            if(old.Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lotId);return null;}
            return AssessLots(LotChangeKind.Delete,new[]{old},Array.Empty<Lot>(),Lots.NextLotId,out diagnostic);
        }

        // The pieces must tile the lot: each inside it, pairwise without overlap and together covering it.
        public LotChange SplitLot(long lotId,IReadOnlyList<LotPolygon> pieces,out LotDiagnostic diagnostic)
        {
            if(!Lots.TryGet(lotId,out var old)){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,lotId);return null;}
            if(old.Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lotId);return null;}
            if(pieces==null || pieces.Count<2){diagnostic=new LotDiagnostic(LotRefusal.TooFewPieces,lotId);return null;}
            var region=PlanarRegion.Of(old.Boundary);
            var union=PlanarRegion.Empty;
            double perimeter=Perimeter(old.Boundary);
            foreach(var piece in pieces)perimeter+=Perimeter(piece);
            double tolerance=LotToleranceRate*perimeter;
            for(int i=0;i<pieces.Count;i++)
            {
                var p=PlanarRegion.Of(pieces[i]);
                if(PolygonOps.Difference(p,region).Area>tolerance){diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch,lotId);return null;}
                for(int j=0;j<i;j++)
                    if(PolygonOps.OverlapExceeds(p,PlanarRegion.Of(pieces[j]),tolerance)){diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch,lotId);return null;}
                union=PolygonOps.Union(union,p);
            }
            if(PolygonOps.Difference(region,union).Area>tolerance){diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch,lotId);return null;}
            var added=new Lot[pieces.Count];
            long next=Lots.NextLotId;
            for(int i=0;i<added.Length;i++)added[i]=new Lot(next++,pieces[i],old.Definition);
            return AssessLots(LotChangeKind.Split,new[]{old},added,next,out diagnostic);
        }

        // The merged boundary must match the union of the lots it replaces.
        public LotChange MergeLots(IReadOnlyList<long> lotIds,LotPolygon merged,out LotDiagnostic diagnostic)
        {
            if(lotIds==null || lotIds.Count<2){diagnostic=new LotDiagnostic(LotRefusal.TooFewPieces);return null;}
            var removed=new Lot[lotIds.Count];
            var seen=new HashSet<long>();
            var union=PlanarRegion.Empty;
            double perimeter=Perimeter(merged);
            for(int i=0;i<removed.Length;i++)
            {
                if(!seen.Add(lotIds[i])){diagnostic=new LotDiagnostic(LotRefusal.DuplicateLot,lotIds[i]);return null;}
                if(!Lots.TryGet(lotIds[i],out removed[i])){diagnostic=new LotDiagnostic(LotRefusal.UnknownLot,lotIds[i]);return null;}
                if(removed[i].Definition.IsLocked){diagnostic=new LotDiagnostic(LotRefusal.LockedLot,lotIds[i]);return null;}
                if(i>0 && !removed[0].Definition.Equals(removed[i].Definition))
                {diagnostic=new LotDiagnostic(LotRefusal.IncompatibleDefinitions,lotIds[i]);return null;}
                union=PolygonOps.Union(union,PlanarRegion.Of(removed[i].Boundary));
                perimeter+=Perimeter(removed[i].Boundary);
            }
            Array.Sort(removed,(a,b)=>a.Id.CompareTo(b.Id));
            double tolerance=LotToleranceRate*perimeter;
            var region=PlanarRegion.Of(merged);
            if(PolygonOps.Difference(region,union).Area>tolerance || PolygonOps.Difference(union,region).Area>tolerance)
            {
                diagnostic=new LotDiagnostic(LotRefusal.PiecesDoNotMatch,removed[0].Id);
                return null;
            }
            if(Overlaps(merged,lotIds,out diagnostic))return null;
            return AssessLots(LotChangeKind.Merge,removed,new[]{new Lot(Lots.NextLotId,merged,removed[0].Definition)},Lots.NextLotId+1,out diagnostic);
        }

        public bool Commit(LotChange change)
        {
            if(change==null || change.Owner!=this || change.Version!=Revision)return false;
            Lots.Apply(change,true);
            Lots.Apply(change.Assessments,true);
            Revision++;
            history.RemoveRange(cursor,history.Count-cursor);
            history.Add(new Entry(null,change));cursor++;
            Lots.NextLotId=change.NextLotId;
            return true;
        }

        private bool Overlaps(LotPolygon boundary,IReadOnlyCollection<long> ignored,out LotDiagnostic diagnostic)
        {
            var region=PlanarRegion.Of(boundary);
            double own=Perimeter(boundary);
            foreach(var other in Lots.All)
            {
                if(ignored!=null && Contains(ignored,other.Id))continue;
                double tolerance=LotToleranceRate*(own+Perimeter(other.Boundary));
                if(PolygonOps.OverlapExceeds(region,PlanarRegion.Of(other.Boundary),tolerance))
                {
                    diagnostic=new LotDiagnostic(LotRefusal.Overlap,0,other.Id);
                    return true;
                }
            }
            diagnostic=default;
            return false;
        }

        private static bool Contains(IReadOnlyCollection<long> ids,long id)
        {
            foreach(long x in ids)if(x==id)return true;
            return false;
        }

        private static double Perimeter(LotPolygon p)
        {
            double total=0;
            for(int i=0;i<p.Count;i++)total+=p.EdgeLength(i);
            return total;
        }
    }
}
