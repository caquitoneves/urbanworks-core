using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    internal sealed class LotNetworkGeometry
    {
        // C2 test values from the Strategic Plan §5.2. They are not a regional standard.
        internal const double Contact = .5;
        internal const double IntrusionLimit = .5;
        internal const double MinimumFrontage = 5;
        internal const double SamplingAllowance = .025;
        private readonly JunctionLayout layout;
        private readonly SortedDictionary<long, PhysicalRoad> roads = new SortedDictionary<long, PhysicalRoad>();
        private readonly SortedDictionary<long, JunctionPatch> patches = new SortedDictionary<long, JunctionPatch>();
        private readonly Dictionary<long, List<(Point left, Point right, double distance)>> sections =
            new Dictionary<long, List<(Point left, Point right, double distance)>>();

        internal LotNetworkGeometry(IEnumerable<PhysicalRoad> roads, JunctionLayout layout)
        {
            this.layout = layout;
            var nodes = new SortedSet<long>(layout.Rings.Keys);
            foreach (var road in roads)
            {
                this.roads.Add(road.Id, road);
                nodes.Add(road.StartId);
                nodes.Add(road.EndId);
            }
            foreach (long id in nodes)
            {
                var patch = layout.PatchAt(id);
                if (patch != null && patch.Faces.Count > 0) patches.Add(id, patch);
            }
        }

        internal static NetworkEnvelope Bounds(LotPolygon boundary)
        {
            var vertices = boundary.Vertices;
            var box = new NetworkEnvelope(vertices[0], vertices[0]);
            for (int i = 1; i < vertices.Count; i++) box = box.Include(vertices[i]);
            return box;
        }

        internal static NetworkEnvelope Bounds(JunctionPatch patch)
        {
            var point = patch.Faces[0].A.P;
            var box = new NetworkEnvelope(point, point);
            foreach (var face in patch.Faces)
                box = box.Include(face.A.P).Include(face.B.P).Include(face.C.P);
            return box;
        }

        internal PlanarRegion Intersect(LotPolygon lot, out long[] nearbyRoads, out long[] nearbyJunctions)
        {
            var exact = Bounds(lot);
            var query = exact.Expand(Contact + SamplingAllowance);
            var roadIds = new List<long>();
            var junctionIds = new List<long>();
            var cells = new List<IReadOnlyList<Point>>();
            foreach (var pair in roads)
            {
                var envelope = NetworkEnvelope.Of(pair.Value);
                if (!envelope.Intersects(query)) continue;
                roadIds.Add(pair.Key);
                if (!envelope.Intersects(exact)) continue;
                var rows = Sections(pair.Value);
                for (int i = 1; i < rows.Count; i++)
                    cells.Add(new[] { rows[i - 1].left, rows[i - 1].right, rows[i].right, rows[i].left });
            }
            foreach (var pair in patches)
            {
                var envelope = Bounds(pair.Value);
                if (!envelope.Intersects(query)) continue;
                junctionIds.Add(pair.Key);
                if (!envelope.Intersects(exact)) continue;
                foreach (var face in pair.Value.Faces)
                    cells.Add(new[] { face.A.P, face.B.P, face.C.P });
            }
            nearbyRoads = roadIds.ToArray();
            nearbyJunctions = junctionIds.ToArray();
            return cells.Count == 0 ? PlanarRegion.Empty : PolygonOps.IntersectSurfaces(lot, cells);
        }

        internal List<(double Start, double End)> ContactIntervals(long roadId, Point origin, Point direction,
            double start, double end, bool? side = null, int segment = 0)
        {
            var intervals = new List<(double Start, double End)>();
            if (!roads.TryGetValue(roadId, out var road)) return intervals;
            var rows = Sections(road);
            int first=segment==0?1:segment;
            int limit=segment==0?rows.Count:segment+1;
            if (side!=false && layout.HasOuterSidewalk(roadId, true))
                for (int i = first; i < limit; i++) Add(rows[i - 1].left, rows[i].left);
            if (side!=true && layout.HasOuterSidewalk(roadId, false))
                for (int i = first; i < limit; i++) Add(rows[i - 1].right, rows[i].right);
            intervals.Sort((a, b) => a.Start.CompareTo(b.Start));
            int count = 0;
            for (int i = 0; i < intervals.Count; i++)
            {
                var interval = intervals[i];
                if (count > 0 && interval.Start <= intervals[count - 1].End)
                {
                    var previous = intervals[count - 1];
                    intervals[count - 1] = (previous.Start, Math.Max(previous.End, interval.End));
                }
                else intervals[count++] = interval;
            }
            intervals.RemoveRange(count, intervals.Count - count);
            return intervals;

            // Intersect the frontage's line with a capsule around a sidewalk segment.
            // Its middle rectangle and endpoint disks cover every point within Contact.
            void Add(Point a, Point b)
            {
                Disk(a);
                Disk(b);
                var axis = b - a;
                double length = axis.Length;
                if (length == 0) return;
                axis *= 1 / length;
                Point offset = origin - a;
                double low = start, high = end;
                if (Restrict(ref low, ref high, offset.Dot(axis), direction.Dot(axis), 0, length) &&
                    Restrict(ref low, ref high, offset.Dot(axis.Left), direction.Dot(axis.Left), -Contact, Contact))
                    intervals.Add((low, high));
            }

            void Disk(Point center)
            {
                var offset = center - origin;
                double along = offset.Dot(direction), normal = offset.Dot(direction.Left);
                double square = Contact * Contact - normal * normal;
                if (square <= 0) return;
                double radius = Math.Sqrt(square);
                double low = Math.Max(start, along - radius), high = Math.Min(end, along + radius);
                if (low < high) intervals.Add((low, high));
            }
        }

        private static bool Restrict(ref double start, ref double end, double offset, double slope, double min, double max)
        {
            if (slope == 0) return offset >= min && offset <= max;
            double a = (min - offset) / slope, b = (max - offset) / slope;
            start = Math.Max(start, Math.Min(a, b));
            end = Math.Min(end, Math.Max(a, b));
            return start < end;
        }

        private List<(Point left, Point right, double distance)> Sections(PhysicalRoad road)
        {
            if (!sections.TryGetValue(road.Id, out var rows))
            {
                rows = new List<(Point left, Point right, double distance)>();
                layout.Sections(road, rows);
                sections.Add(road.Id, rows);
            }
            return rows;
        }
    }
}
