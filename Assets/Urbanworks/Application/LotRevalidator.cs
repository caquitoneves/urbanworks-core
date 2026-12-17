using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    internal sealed class LotRevalidator
    {
        private readonly LotNetworkGeometry geometry;
        private readonly NetworkDelta delta;
        private readonly SetbackRules setbacks;
        private readonly Dictionary<long, List<RoadLineage>> splits = new Dictionary<long, List<RoadLineage>>();
        private readonly Dictionary<long, PhysicalRoad> sources = new Dictionary<long, PhysicalRoad>();

        internal LotRevalidator(LotNetworkGeometry geometry, SetbackRules setbacks, NetworkDelta delta = null)
        {
            this.geometry = geometry;
            this.setbacks = setbacks;
            this.delta = delta;
            if (delta == null) return;
            foreach (var road in delta.Before) sources.Add(road.Id, road);
            foreach (var item in delta.Lineage.Values)
            {
                if (item.Kind != RoadLineageKind.Split) continue;
                if (!splits.TryGetValue(item.SourceRoadId, out var list))
                    splits.Add(item.SourceRoadId, list = new List<RoadLineage>());
                list.Add(item);
            }
            foreach (var list in splits.Values) list.Sort((a, b) => a.SourceStart.CompareTo(b.SourceStart));
        }

        internal LotAssessment Evaluate(Lot lot, IReadOnlyList<AssessedFrontage> previous = null,
            IReadOnlyList<LotFrontage> references = null,bool preserveReferences = false)
        {
            var overlap = geometry.Intersect(lot.Boundary, out var nearbyRoads, out var junctions);
            double area = PolygonOps.QuantizedArea(overlap);
            Point? location = overlap.IsEmpty ? (Point?)null : overlap[0].Outer[0];
            var dependencies = new SortedSet<long>(nearbyRoads);
            var assessed = new List<AssessedFrontage>();
            var candidates = new List<LotFrontage>();
            var vertices = lot.Boundary.Vertices;
            var fronts = new bool[vertices.Count];
            bool valid = false, lost = false, ambiguous = false;
            if (references != null)
                foreach (var reference in references)
                {
                    var spans = Array.AsReadOnly(new[] { new FrontageSupport(reference.Start, reference.End, reference.RoadId) });
                    Assess(reference, spans);
                }
            else if (previous != null)
                foreach (var frontage in previous) Assess(frontage.Reference, frontage.Lineage);

            for (int edge = 0; edge < vertices.Count; edge++)
            {
                Point origin = vertices[edge];
                double length = lot.Boundary.EdgeLength(edge);
                var direction = (vertices[(edge + 1) % vertices.Count] - origin) * (1 / length);
                foreach (long id in nearbyRoads)
                    foreach (var interval in geometry.ContactIntervals(id, origin, direction, 0, length))
                    {
                        double start = interval.Start;
                        // An existing reference already considers its matching support wherever it overlaps.
                        foreach (var frontage in assessed)
                        {
                            if (frontage.Reference.EdgeIndex != edge) continue;
                            foreach (var span in frontage.Lineage)
                            {
                                if (span.RoadId != id || span.End <= start || span.Start >= interval.End) continue;
                                if (span.Start - start >= LotNetworkGeometry.MinimumFrontage)
                                    candidates.Add(new LotFrontage(edge, start, span.Start, id));
                                start = Math.Max(start, span.End);
                            }
                        }
                        if (interval.End - start >= LotNetworkGeometry.MinimumFrontage)
                            candidates.Add(new LotFrontage(edge, start, interval.End, id));
                    }
            }
            var state = PolygonOps.Exceeds(area, LotNetworkGeometry.IntrusionLimit) ? LotAssessmentState.Invalid :
                ambiguous ? LotAssessmentState.Inconclusive :
                !valid ? LotAssessmentState.NoValidFrontage :
                lost ? LotAssessmentState.ValidWithLostFrontages : LotAssessmentState.Valid;
            var roadIds = new long[dependencies.Count];
            dependencies.CopyTo(roadIds);
            var edges = Array.Empty<LotEdgeKind>();
            PlanarRegion buildable = null;
            if (state == LotAssessmentState.Valid || state == LotAssessmentState.ValidWithLostFrontages)
            {
                edges = new LotEdgeKind[fronts.Length];
                var distances = new double[fronts.Length];
                for (int i = 0; i < fronts.Length; i++)
                {
                    bool adjacent = fronts[(i + fronts.Length - 1) % fronts.Length] || fronts[(i + 1) % fronts.Length];
                    edges[i] = fronts[i] ? LotEdgeKind.Front : adjacent ? LotEdgeKind.Side : LotEdgeKind.Back;
                    distances[i] = setbacks.For(edges[i]);
                }
                buildable = BuildableArea.Calculate(lot.Boundary, distances, out _);
            }
            return new LotAssessment(lot.Id, state, area, location, assessed, candidates, roadIds, junctions,
                setbacks, edges, buildable);

            void Assess(LotFrontage reference, IReadOnlyList<FrontageSupport> prior)
            {
                Point origin = vertices[reference.EdgeIndex];
                double length = lot.Boundary.EdgeLength(reference.EdgeIndex);
                var direction = (vertices[(reference.EdgeIndex + 1) % vertices.Count] - origin) * (1 / length);
                IReadOnlyList<FrontageSupport> lineage=prior;
                if(delta!=null)
                {
                    var remapped=new List<FrontageSupport>();
                    foreach(var span in prior)
                    {
                        var piece=new List<FrontageSupport>();
                        Remap(span,origin,direction,piece);
                        remapped.AddRange(piece);
                    }
                    lineage=FrontageBindings.Normalize(remapped);
                }
                var measured = new List<FrontageSupport>();
                foreach (var span in lineage)
                {
                    dependencies.Add(span.RoadId);
                    if(span.Ambiguous)
                    {
                        measured.Add(span);
                        candidates.Add(new LotFrontage(reference.EdgeIndex,span.Start,span.End,span.RoadId));
                        continue;
                    }
                    double start = span.Start;
                    foreach (var interval in geometry.ContactIntervals(span.RoadId, origin, direction, span.Start, span.End))
                    {
                        Add(measured, start, interval.Start, span.RoadId);
                        Add(measured, interval.Start, interval.End, span.RoadId, true);
                        start = interval.End;
                    }
                    Add(measured, start, span.End, span.RoadId);
                }
                if (!preserveReferences && measured.Count == 1 && measured[0].HasContact && measured[0].RoadId != reference.RoadId)
                    reference = new LotFrontage(reference.EdgeIndex, reference.Start, reference.End, measured[0].RoadId);
                double contiguousStart = measured[0].Start;
                foreach (var span in measured)
                {
                    if (span.HasContact) fronts[reference.EdgeIndex] |=
                        span.End - contiguousStart >= LotNetworkGeometry.MinimumFrontage;
                    else contiguousStart = span.End;
                    lost |= !span.HasContact;
                    ambiguous |= span.Ambiguous;
                }
                valid |= fronts[reference.EdgeIndex];
                assessed.Add(new AssessedFrontage(reference, lineage, measured.AsReadOnly()));
            }
        }

        private void Remap(FrontageSupport span, Point origin, Point direction, List<FrontageSupport> result)
        {
            if (delta != null && splits.TryGetValue(span.RoadId, out var children))
            {
                var path = sources[span.RoadId].Path;
                var cuts = new List<(double Station, long LeftRoad, long RightRoad)>();
                double first = (path.Start - origin).Dot(direction), last = (path.End - origin).Dot(direction);
                if (first == last)
                {
                    Add(result, span.Start, span.End, span.RoadId, false, true);
                    return;
                }
                bool forward = first < last;
                for (int i = 1; i < children.Count; i++)
                {
                    double station = (path.At(path.ParameterAtDistance(children[i].SourceStart)) - origin).Dot(direction);
                    cuts.Add(forward ? (station, children[i - 1].RoadId, children[i].RoadId) :
                        (station, children[i].RoadId, children[i - 1].RoadId));
                }
                if (!forward) cuts.Reverse();
                for (int i = 1; i < cuts.Count; i++)
                    if (cuts[i - 1].Station >= cuts[i].Station)
                    {
                        Add(result, span.Start, span.End, span.RoadId, false, true);
                        return;
                    }
                double start = span.Start;
                long id = cuts[0].LeftRoad;
                foreach (var cut in cuts)
                {
                    if (cut.Station >= span.End) break;
                    if (cut.Station > start)
                    {
                        Add(result, start, cut.Station, id, false, span.Ambiguous);
                        start = cut.Station;
                    }
                    id = cut.RightRoad;
                }
                Add(result, start, span.End, id, false, span.Ambiguous);
                return;
            }
            long roadId = span.RoadId;
            if (delta != null && delta.Replaced.TryGetValue(roadId, out long survivor)) roadId = survivor;
            Add(result, span.Start, span.End, roadId, false, span.Ambiguous);
        }

        private static void Add(List<FrontageSupport> list, double start, double end, long id,
            bool contact = false, bool ambiguous = false)
        {
            if (start >= end) return;
            if (list.Count != 0)
            {
                var last = list[list.Count - 1];
                if (last.End == start && last.RoadId == id && last.Ambiguous == ambiguous && last.HasContact == contact)
                {
                    list[list.Count - 1] = new FrontageSupport(last.Start, end, id, contact, ambiguous);
                    return;
                }
            }
            list.Add(new FrontageSupport(start, end, id, contact, ambiguous));
        }
    }
}
