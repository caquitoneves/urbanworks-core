using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    public enum LotEdgeKind { Front, Side, Back }

    public readonly struct SetbackRules
    {
        public double Front { get; }
        public double Side { get; }
        public double Back { get; }
        public double Maximum => Math.Max(Front, Math.Max(Side, Back));

        public SetbackRules(double front, double side, double back)
        {
            Check(front, nameof(front));
            Check(side, nameof(side));
            Check(back, nameof(back));
            Front = front;
            Side = side;
            Back = back;
        }

        private static void Check(double distance, string name)
        {
            if (!Point.IsFinite(distance) || distance < 0) throw new ArgumentOutOfRangeException(name);
        }

        public double For(LotEdgeKind edge)
        {
            switch (edge)
            {
                case LotEdgeKind.Front: return Front;
                case LotEdgeKind.Side: return Side;
                case LotEdgeKind.Back: return Back;
                default: throw new ArgumentOutOfRangeException(nameof(edge));
            }
        }
    }

    public static class BuildableArea
    {
        private const double ChordTolerance = .00005;

        public static PlanarRegion Calculate(LotPolygon boundary, IReadOnlyList<double> setbacks, out int cornerChords)
        {
            if (boundary == null) throw new ArgumentNullException(nameof(boundary));
            if (setbacks == null) throw new ArgumentNullException(nameof(setbacks));
            var vertices = boundary.Vertices;
            int count = vertices.Count;
            if (setbacks.Count != count) throw new ArgumentException("Each edge needs a setback.", nameof(setbacks));

            var normals = new Point[count];
            var strips = new List<IReadOnlyList<Point>>(count);
            for (int i = 0; i < count; i++)
            {
                var start = vertices[i];
                var end = vertices[(i + 1) % count];
                var edge = end - start;
                var normal = edge.Left * (1 / boundary.EdgeLength(i));
                normals[i] = normal;
                double distance = setbacks[i];
                if (!Point.IsFinite(distance) || distance < 0) throw new ArgumentOutOfRangeException(nameof(setbacks));
                if (distance > 0)
                {
                    var offset = normal * distance;
                    strips.Add(new[] { start, end, end + offset, start + offset });
                }
            }

            cornerChords = 0;
            for (int i = 0; i < count; i++)
            {
                int previous = (i + count - 1) % count;
                var vertex = vertices[i];
                double a = setbacks[previous], b = setbacks[i];
                if (Math.Max(a, b) == 0 ||
                    ExactPredicates.Orientation(vertices[previous], vertex, vertices[(i + 1) % count]) >= 0) continue;
                var incoming = normals[previous];
                var outgoing = normals[i];
                double theta = Math.Atan2(-incoming.Left.Dot(outgoing), incoming.Dot(outgoing));
                double difference = Math.Abs(b - a);
                double bound = 6 * difference + 3 * theta * difference + theta * theta * Math.Max(a, b);
                int chords = Math.Max(1, checked((int)Math.Ceiling(Math.Sqrt(bound / (8 * ChordTolerance)))));
                cornerChords += chords;
                var sector = new Point[chords + 2];
                sector[0] = vertex;
                sector[1] = vertex + incoming * a;
                sector[chords + 1] = vertex + outgoing * b;
                for (int j = 1; j < chords; j++)
                {
                    double t = (double)j / chords;
                    double radius = a + (b - a) * (t * t * (3 - 2 * t));
                    var normal = incoming * Math.Cos(theta * t) - incoming.Left * Math.Sin(theta * t);
                    sector[j + 1] = vertex + normal * radius;
                }
                strips.Add(sector);
            }
            return PolygonOps.DifferenceSurfaces(boundary, strips);
        }
    }
}
