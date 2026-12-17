using System;
using System.Collections.Generic;
using Clipper2Lib;

namespace Urbanworks.Domain
{
    // A region in plan: one or more parts, each an outer ring (positive area) with zero or more holes
    // (negative area). Results of PolygonOps; may be concave, non-orthogonal, multi-part and holed
    // (ADR 0010 §2). Immutable: rings are exposed read-only.
    public sealed class PlanarRegion
    {
        public sealed class Part
        {
            private readonly Point[] outer;
            private readonly Point[][] holes;
            internal Part(Point[] outer,Point[][] holes){this.outer=outer;this.holes=holes;}
            public IReadOnlyList<Point> Outer=>Array.AsReadOnly(outer);
            public int HoleCount=>holes.Length;
            public IReadOnlyList<Point> Hole(int i)=>Array.AsReadOnly(holes[i]);
            internal IEnumerable<Point[]> Rings(){yield return outer;foreach(var h in holes)yield return h;}
        }

        private readonly Part[] parts;
        internal PlanarRegion(Part[] parts){this.parts=parts;}

        public static readonly PlanarRegion Empty=new PlanarRegion(Array.Empty<Part>());
        public static PlanarRegion Of(LotPolygon lot)
        {
            var ring=new Point[lot.Count];
            for(int i=0;i<ring.Length;i++)ring[i]=lot.Vertices[i];
            return new PlanarRegion(new[]{new Part(ring,Array.Empty<Point[]>())});
        }

        public int PartCount=>parts.Length;
        public Part this[int i]=>parts[i];
        public bool IsEmpty=>parts.Length==0;

        // Net area in square metres (outer rings minus holes), computed in double on the result rings.
        public double Area
        {
            get
            {
                double total=0;
                foreach(var part in parts)
                    foreach(var ring in part.Rings())total+=PolygonOps.SignedArea(ring);
                return total;
            }
        }

        internal IEnumerable<Point[]> Rings(){foreach(var part in parts)foreach(var ring in part.Rings())yield return ring;}
    }

    // Facade over Clipper2 (ADR 0010 §2, PolygonOps contract). Authoritative geometry stays in double
    // and never round-trips through the library; boolean results are derived products.
    // Contract:
    //  1. Every operation runs at Precision = 4 decimal places of the metre (0.1 mm), passed explicitly.
    //  2. No operation with an implicit precision is used or exposed: Clipper2 defaults to 2 places for
    //     PathsD, and Clipper.Union(PathsD, FillRule) cannot take a precision at all.
    //  3. Lot boundaries reach this facade only as validated LotPolygon (degenerate rings refused before).
    //  4. Threshold decisions use Exceeds: strict comparison on the quantized result. At 4 places the
    //     rounding can decide only cases within about 2e-4 m² of a 0.5 m² limit (C2 PoC, U08.0).
    //  5. Clipper2 sources compile with nullable enabled in Unity and in the model tools (0 warnings).
    public static class PolygonOps
    {
        public const int Precision=4;

        public static PlanarRegion Intersection(PlanarRegion a,PlanarRegion b)=>Run(ClipType.Intersection,a,b);
        public static PlanarRegion Union(PlanarRegion a,PlanarRegion b)=>Run(ClipType.Union,a,b);
        public static PlanarRegion Difference(PlanarRegion a,PlanarRegion b)=>Run(ClipType.Difference,a,b);

        // True when the area of the overlap of a and b is strictly greater than limit (m²).
        public static bool OverlapExceeds(PlanarRegion a,PlanarRegion b,double limit)=>Exceeds(Intersection(a,b).Area,limit);
        public static bool Exceeds(double measured,double limit)=>measured>limit;

        private static PlanarRegion Run(ClipType operation,PlanarRegion a,PlanarRegion b)
        {
            if(a==null)throw new ArgumentNullException(nameof(a));
            if(b==null)throw new ArgumentNullException(nameof(b));
            var clipper=new ClipperD(Precision);
            clipper.AddSubject(Paths(a));
            clipper.AddClip(Paths(b));
            var tree=new PolyTreeD();
            clipper.Execute(operation,FillRule.NonZero,tree);
            var parts=new List<PlanarRegion.Part>();
            Collect(tree,parts);
            return parts.Count==0?PlanarRegion.Empty:new PlanarRegion(parts.ToArray());
        }

        private static PathsD Paths(PlanarRegion region)
        {
            var paths=new PathsD();
            foreach(var ring in region.Rings())
            {
                var path=new PathD(ring.Length);
                foreach(var p in ring)path.Add(new PointD(p.X,p.Z));
                paths.Add(path);
            }
            return paths;
        }

        // Outer rings are tree nodes that are not holes; their direct children are holes, and islands
        // inside holes appear as further outer rings.
        private static void Collect(PolyPathD node,List<PlanarRegion.Part> parts)
        {
            for(int i=0;i<node.Count;i++)
            {
                var outer=node[i];
                if(outer.Polygon==null)continue;
                var holes=new List<Point[]>();
                for(int j=0;j<outer.Count;j++)
                {
                    var hole=outer[j];
                    if(hole.Polygon!=null)holes.Add(Ring(hole.Polygon));
                    Collect(hole,parts);
                }
                parts.Add(new PlanarRegion.Part(Ring(outer.Polygon),holes.ToArray()));
            }
        }

        private static Point[] Ring(PathD path)
        {
            var ring=new Point[path.Count];
            for(int i=0;i<ring.Length;i++)ring[i]=new Point(path[i].x,path[i].y);
            return ring;
        }

        internal static double SignedArea(Point[] ring)
        {
            double twice=0;
            for(int i=0;i<ring.Length;i++)
            {
                var a=ring[i];var b=ring[(i+1)%ring.Length];
                twice+=a.X*b.Z-b.X*a.Z;
            }
            return twice/2;
        }
    }
}
