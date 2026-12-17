using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public enum RoadLineageKind { Same, Split, Merge, New }

    public readonly struct RoadLineage
    {
        public long RoadId { get; }
        public RoadLineageKind Kind { get; }
        // Station interval on the pre-edit axis. Merge predecessors are the survivor and
        // the sources named by Replaced. New roads have no source.
        public long SourceRoadId { get; }
        public double SourceStart { get; }
        public double SourceEnd { get; }

        internal RoadLineage(PhysicalRoad road, RoadLineageKind kind, long source = 0,
            double start = 0, double end = 0)
        {
            RoadId = road.Id;
            Kind = kind;
            SourceRoadId = source;
            SourceStart = start;
            SourceEnd = end;
        }
    }

    public readonly struct NetworkEnvelope
    {
        public Point Min { get; }
        public Point Max { get; }
        internal NetworkEnvelope(Point a, Point b)
        {
            Min = new Point(Math.Min(a.X, b.X), Math.Min(a.Z, b.Z));
            Max = new Point(Math.Max(a.X, b.X), Math.Max(a.Z, b.Z));
        }

        internal NetworkEnvelope Include(Point point) => new NetworkEnvelope(
            new Point(Math.Min(Min.X, point.X), Math.Min(Min.Z, point.Z)),
            new Point(Math.Max(Max.X, point.X), Math.Max(Max.Z, point.Z)));

        internal NetworkEnvelope Expand(double distance)
        {
            var offset = new Point(distance, distance);
            return new NetworkEnvelope(Min - offset, Max + offset);
        }

        public bool Intersects(NetworkEnvelope other) =>
            Min.X <= other.Max.X && Max.X >= other.Min.X && Min.Z <= other.Max.Z && Max.Z >= other.Min.Z;

        internal static NetworkEnvelope Of(PhysicalRoad road)
        {
            var path = road.Path;
            return new NetworkEnvelope(path.Start, path.End).Include(path.Control).Expand(path.Width * .5);
        }
    }

    public sealed class NetworkDelta
    {
        public IReadOnlyList<PhysicalRoad> Before { get; }
        public IReadOnlyList<PhysicalRoad> After { get; }
        public IReadOnlyList<PhysicalRoad> Removed { get; }
        public IReadOnlyList<long> RemovedWithoutSuccessor { get; }
        public IReadOnlyDictionary<long, long> Replaced { get; }
        public IReadOnlyDictionary<long, RoadLineage> Lineage { get; }
        public IReadOnlyList<long> ChangedJunctions { get; }
        public IReadOnlyList<NetworkEnvelope> DirtyRegion { get; }

        internal NetworkDelta(Sketchbook.Change change, JunctionLayout prior, double margin,
            Dictionary<long, RoadLineage> splits)
        {
            Before = Array.AsReadOnly(change.Before);
            After = change.After;
            var removedRoads = new PhysicalRoad[change.Removed.Length];
            for (int i = 0; i < removedRoads.Length; i++) removedRoads[i] = change.Removed[i].Road;
            Removed = Array.AsReadOnly(removedRoads);
            Replaced = change.Replaced;
            var before = new Dictionary<long, PhysicalRoad>();
            var nodes = new SortedSet<long>(prior.Rings.Keys);
            nodes.UnionWith(change.PreviewLayout.Rings.Keys);
            var boxes = new List<NetworkEnvelope>();
            var removed = new List<long>();
            void Add(PhysicalRoad road)
            {
                nodes.Add(road.StartId);
                nodes.Add(road.EndId);
                boxes.Add(NetworkEnvelope.Of(road).Expand(margin));
            }
            foreach (var road in Before) { before.Add(road.Id, road); Add(road); }
            foreach (var road in Removed)
            {
                Add(road);
                if (!Replaced.ContainsKey(road.Id)) removed.Add(road.Id);
            }
            removed.Sort();
            RemovedWithoutSuccessor = removed.AsReadOnly();
            var survivors = new HashSet<long>(Replaced.Values);
            var lineage = new SortedDictionary<long, RoadLineage>();
            foreach (var road in After)
            {
                Add(road);
                if (splits != null && splits.TryGetValue(road.Id, out var split))
                    lineage.Add(road.Id, split);
                else if (before.TryGetValue(road.Id, out var source))
                    lineage.Add(road.Id, new RoadLineage(road,
                        survivors.Contains(road.Id) ? RoadLineageKind.Merge : RoadLineageKind.Same,
                        source.Id, 0, source.Path.Length));
                else lineage.Add(road.Id, new RoadLineage(road, RoadLineageKind.New));
            }
            Lineage = new System.Collections.ObjectModel.ReadOnlyDictionary<long, RoadLineage>(lineage);
            var junctions = new List<long>();
            foreach (long id in nodes)
            {
                var old = prior.PatchAt(id);
                var next = change.PreviewLayout.PatchAt(id);
                if (ReferenceEquals(old, next)) continue;
                junctions.Add(id);
                AddPatch(old);
                AddPatch(next);
            }
            ChangedJunctions = junctions.AsReadOnly();
            DirtyRegion = boxes.AsReadOnly();

            void AddPatch(JunctionPatch patch)
            {
                if (patch == null || patch.Faces.Count == 0) return;
                boxes.Add(LotNetworkGeometry.Bounds(patch).Expand(margin));
            }
        }
    }
}
