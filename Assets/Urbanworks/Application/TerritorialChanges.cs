using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        private bool EvaluateLots(Change change, IReadOnlyList<PhysicalRoad> plan, out string error,
            out SpatialDiagnostic? diagnostic)
        {
            error = "";
            diagnostic = null;
            if (Lots.Count == 0) return true;
            var ids = Lots.CandidateLookup.Find(change.Delta);
            if (ids.Count == 0) return true;
            var evaluator = new LotRevalidator(new LotNetworkGeometry(plan, change.PreviewLayout), setbacks, change.Delta);
            var changes = new List<LotAssessmentChange>(ids.Count);
            foreach (long id in ids)
            {
                Lots.TryGet(id, out var lot);
                var prior = Lots.Assessment(id);
                var result = evaluator.Evaluate(lot, prior?.Frontages);
                if (result.State == LotAssessmentState.Invalid)
                {
                    diagnostic = new SpatialDiagnostic(SpatialDiagnosticKind.LotIntrusion,
                        result.IntrusionLocation.GetValueOrDefault(), area: result.IntrusionArea, lotId: id);
                    error = $"A via invade o lote {id} em {result.IntrusionArea:0.###} m².";
                    return false;
                }
                changes.Add(new LotAssessmentChange(prior, result));
            }
            change.LotAssessments = changes.AsReadOnly();
            return true;
        }

        public IReadOnlyList<LotAssessment> RebuildLotAssessments()
        {
            var result = new List<LotAssessment>(Lots.Count);
            if (Lots.Count == 0) return result.AsReadOnly();
            var evaluator = new LotRevalidator(new LotNetworkGeometry(roads, Layout), setbacks);
            foreach (var lot in Lots.All)
                result.Add(evaluator.Evaluate(lot, Lots.Assessment(lot.Id)?.Frontages,preserveReferences:true));
            return result.AsReadOnly();
        }

        private LotChange AssessLots(LotChangeKind kind, Lot[] removed, Lot[] added, long next,
            out LotDiagnostic diagnostic, IReadOnlyList<LotFrontage> references = null,
            IReadOnlyList<Point> deformed = null, LotNetworkGeometry network = null,
            IReadOnlyList<AssessedFrontage> approved = null)
        {
            var results = new SortedDictionary<long, LotAssessmentChange>();
            diagnostic = default;
            foreach (var predecessor in removed)
                results.Add(predecessor.Id, new LotAssessmentChange(Lots.Assessment(predecessor.Id), null));
            if (added.Length > 0)
            {
                var evaluator = new LotRevalidator(network ?? new LotNetworkGeometry(roads, Layout), setbacks);
                foreach (var lot in added)
                {
                    results.TryGetValue(lot.Id, out var prior);
                    var inherited = approved ?? (references == null ?
                        RemapFrontages(removed, lot, deformed, kind==LotChangeKind.Merge) : null);
                    var result = evaluator.Evaluate(lot, inherited, references, preserveReferences: approved != null);
                    if (result.State == LotAssessmentState.Invalid)
                    {
                        diagnostic = new LotDiagnostic(LotRefusal.RoadIntrusion, lot.Id,
                            area: result.IntrusionArea, location: result.IntrusionLocation);
                        return null;
                    }
                    results[lot.Id] = new LotAssessmentChange(prior?.Before, result);
                }
            }
            return new LotChange(this, kind, removed, added, next, new List<LotAssessmentChange>(results.Values).AsReadOnly());
        }

        // A canonical edge may get a different index or be subdivided by a lot command.
        // Preserve the portions still lying on the same boundary; never infer a new support
        // from a nearby road. A removed or displaced boundary ends the reference in the entry.
        private IReadOnlyList<AssessedFrontage> RemapFrontages(Lot[] predecessors, Lot successor,
            IReadOnlyList<Point> deformed,bool merge)
        {
            var mapped=new List<(AssessedFrontage Front,long LotId,bool StartsAtEnd,bool EndsAtEnd)>();
            var vertices = successor.Boundary.Vertices;
            foreach (var predecessor in predecessors)
            {
                var old = Lots.Assessment(predecessor.Id);
                var oldVertices = predecessor.Boundary.Vertices;
                foreach (var frontage in old.Frontages)
                {
                    var reference = frontage.Reference;
                    var origin = oldVertices[reference.EdgeIndex];
                    var end = oldVertices[(reference.EdgeIndex + 1) % oldVertices.Count];
                    double oldLength = predecessor.Boundary.EdgeLength(reference.EdgeIndex);
                    var axis = (end - origin) * (1 / oldLength);
                    var newStart = deformed == null ? origin : deformed[reference.EdgeIndex];
                    var newEnd = deformed == null ? end : deformed[(reference.EdgeIndex + 1) % oldVertices.Count];
                    for (int edge = 0; edge < vertices.Count; edge++)
                    {
                        var a = vertices[edge];
                        var b = vertices[(edge + 1) % vertices.Count];
                        double length = successor.Boundary.EdgeLength(edge);
                        double Offset(double station)
                        {
                            if (deformed == null) return station - (a - origin).Dot(axis);
                            double mapped = (station / oldLength) * length;
                            return a.X == newStart.X && a.Z == newStart.Z ? mapped : length - mapped;
                        }
                        if (deformed == null)
                        {
                            if (!successor.Boundary.IsEdgeCollinear(edge,origin,end) || (b - a).Dot(axis) <= 0) continue;
                        }
                        else if (!(Same(a,newStart) && Same(b,newEnd)) && !(Same(a,newEnd) && Same(b,newStart))) continue;
                        double x=Offset(reference.Start), y=Offset(reference.End);
                        double start = Math.Max(0, Math.Min(x,y)), stop = Math.Min(length, Math.Max(x,y));
                        if (start >= stop) continue;
                        var spans = new List<FrontageSupport>();
                        foreach (var span in merge?frontage.Supports:frontage.Lineage)
                        {
                            x=Offset(span.Start);y=Offset(span.End);
                            double lo = Math.Max(start, Math.Min(x,y)), hi = Math.Min(stop, Math.Max(x,y));
                            if (lo < hi) spans.Add(new FrontageSupport(lo,hi,span.RoadId,span.HasContact,span.Ambiguous));
                        }
                        var front=new AssessedFrontage(new LotFrontage(edge,start,stop,reference.RoadId),
                            spans.AsReadOnly(),Array.Empty<FrontageSupport>());
                        mapped.Add((front,predecessor.Id,reference.Start==0,reference.End==oldLength));
                    }
                }
            }
            mapped.Sort((a, b) =>
            {
                var x=a.Front.Reference;
                var y=b.Front.Reference;
                int edge=x.EdgeIndex.CompareTo(y.EdgeIndex);
                if(edge!=0)return edge;
                int start=x.Start.CompareTo(y.Start);
                return start==0?x.RoadId.CompareTo(y.RoadId):start;
            });
            var output=new List<AssessedFrontage>();
            for(int i=0;i<mapped.Count;)
            {
                var first=mapped[i++];
                var reference=first.Front.Reference;
                var spans=new List<FrontageSupport>(first.Front.Lineage);
                var tail=first;
                double end=reference.End;
                while(merge && i<mapped.Count && mapped[i].Front.Reference.EdgeIndex==reference.EdgeIndex)
                {
                    var candidate=mapped[i];
                    var next=candidate.Front.Reference;
                    if(next.Start>=end && (candidate.LotId==tail.LotId || !tail.EndsAtEnd ||
                        !candidate.StartsAtEnd || HasPredecessorEdge(reference.EdgeIndex,end,next.Start)))break;
                    if(next.Start>end)
                    {
                        foreach(var left in tail.Front.Lineage)
                            if(left.End==end)
                                foreach(var right in candidate.Front.Lineage)
                                    if(right.Start==next.Start)
                                    {
                                        spans.Add(new FrontageSupport(end,next.Start,left.RoadId,left.HasContact,left.Ambiguous));
                                        spans.Add(new FrontageSupport(end,next.Start,right.RoadId,right.HasContact,right.Ambiguous));
                                    }
                    }
                    spans.AddRange(candidate.Front.Lineage);
                    if(next.End>end){end=next.End;tail=candidate;}
                    i++;
                }
                output.Add(new AssessedFrontage(new LotFrontage(reference.EdgeIndex,reference.Start,end,reference.RoadId),
                    FrontageBindings.Normalize(spans),Array.Empty<FrontageSupport>()));
            }
            return output.AsReadOnly();

            bool HasPredecessorEdge(int edge,double start,double end)
            {
                if(start==end)return false;
                var origin=vertices[edge];
                var tip=vertices[(edge+1)%vertices.Count];
                var axis=(tip-origin)*(1/successor.Boundary.EdgeLength(edge));
                foreach(var predecessor in predecessors)
                {
                    var boundary=predecessor.Boundary;
                    var ring=boundary.Vertices;
                    for(int e=0;e<ring.Count;e++)
                    {
                        if(!boundary.IsEdgeCollinear(e,origin,tip))continue;
                        double a=(ring[e]-origin).Dot(axis);
                        double b=(ring[(e+1)%ring.Count]-origin).Dot(axis);
                        if(Math.Min(a,b)<end && Math.Max(a,b)>start)return true;
                    }
                }
                return false;
            }

            static bool Same(Point a,Point b)=>a.X==b.X && a.Z==b.Z;
        }
    }
}
