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

        // Intersect with the union of road strips and junction faces. Orient every
        // cell positively so overlapping cells represent one area in NonZero fill.
        public static PlanarRegion IntersectSurfaces(LotPolygon lot,IEnumerable<IReadOnlyList<Point>> cells)
        {
            var paths=new PathsD();
            foreach(var cell in cells)
            {
                double area=0;
                var origin=cell[0];
                for(int i=1;i+1<cell.Count;i++)
                    area+=(cell[i]-origin).Left.Dot(cell[i+1]-origin);
                if(area==0)continue;
                var path=new PathD(cell.Count);
                foreach(var point in cell)path.Add(new PointD(point.X,point.Z));
                if(area<0)path.Reverse();
                paths.Add(path);
            }
            return Run(ClipType.Intersection,Paths(PlanarRegion.Of(lot)),paths);
        }

        // Subtract the union of independently generated setback strips and corner sectors.
        // Use the same grid as the boolean operation to remove duplicate vertices and
        // orient all exterior paths positively before applying NonZero fill.
        internal static PlanarRegion DifferenceSurfaces(LotPolygon lot,IEnumerable<IReadOnlyList<Point>> surfaces)
        {
            double scale=Math.Pow(10,Precision);
            var paths=new PathsD();
            foreach(var surface in surfaces)
            {
                var grid=new Path64(surface.Count);
                foreach(var point in surface)
                {
                    var snapped=new Point64(point.X*scale,point.Z*scale);
                    if(grid.Count==0 || snapped!=grid[grid.Count-1])grid.Add(snapped);
                }
                if(grid.Count>1 && grid[0]==grid[grid.Count-1])grid.RemoveAt(grid.Count-1);
                if(grid.Count<3)continue;
                decimal twice=0;
                var origin=grid[0];
                for(int i=1;i+1<grid.Count;i++)
                {
                    var a=grid[i];var b=grid[i+1];
                    twice+=((decimal)a.X-origin.X)*((decimal)b.Y-origin.Y)-
                        ((decimal)a.Y-origin.Y)*((decimal)b.X-origin.X);
                }
                if(twice==0)continue;
                if(twice<0)grid.Reverse();
                var path=new PathD(grid.Count);
                foreach(var point in grid)path.Add(new PointD(point.X/scale,point.Y/scale));
                paths.Add(path);
            }
            return Run(ClipType.Difference,Paths(PlanarRegion.Of(lot)),paths);
        }

        // For a boolean result on the 0.1 mm grid, compute the area before converting
        // back to double. This makes threshold equality independent of map translation.
        public static double QuantizedArea(PlanarRegion region)
        {
            const double scale=10000;
            decimal twice=0;
            foreach(var ring in region.Rings())
            {
                decimal ox=(decimal)Math.Round(ring[0].X*scale),oz=(decimal)Math.Round(ring[0].Z*scale);
                for(int i=1;i+1<ring.Length;i++)
                {
                    decimal ax=(decimal)Math.Round(ring[i].X*scale)-ox;
                    decimal az=(decimal)Math.Round(ring[i].Z*scale)-oz;
                    decimal bx=(decimal)Math.Round(ring[i+1].X*scale)-ox;
                    decimal bz=(decimal)Math.Round(ring[i+1].Z*scale)-oz;
                    twice+=ax*bz-az*bx;
                }
            }
            return (double)(twice/200000000m);
        }

        private static PlanarRegion Run(ClipType operation,PlanarRegion a,PlanarRegion b)
        {
            if(a==null)throw new ArgumentNullException(nameof(a));
            if(b==null)throw new ArgumentNullException(nameof(b));
            return Run(operation,Paths(a),Paths(b));
        }

        private static PlanarRegion Run(ClipType operation,PathsD subject,PathsD clip)
        {
            var clipper=new ClipperD(Precision);
            clipper.AddSubject(subject);
            clipper.AddClip(clip);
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
