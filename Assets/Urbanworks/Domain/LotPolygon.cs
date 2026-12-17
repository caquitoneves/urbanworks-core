using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    public enum LotPolygonFault
    {
        None,
        TooFewVertices,
        NonFiniteCoordinate,
        CoordinateOutOfRange,
        RepeatedVertex,
        ShortEdge,
        SelfIntersection,
        AreaBelowLimit
    }

    // Boundary of a lot in plan (ADR 0010 §2, ADR 0008 §5): a simple polygon, concave allowed, without
    // holes, in metres (double). Validation happens here, before any geometry library sees the ring;
    // a degenerate ring is refused with a reason and never repaired. The stored ring is canonical:
    // positive signed area and the lexicographically smallest vertex first.
    public sealed class LotPolygon
    {
        public const double MaxCoordinate=1.0e7;   // |X|, |Z| limit, ADR 0008 §5.2
        public const double MinArea=1.0e-6;        // structural limit, not a game rule
        public const double MinEdgeLength=1.0e-6;  // structural limit, not a game rule

        private readonly Point[] vertices;

        private LotPolygon(Point[] canonical,double area)
        {
            vertices=canonical;
            Area=area;
        }

        public IReadOnlyList<Point> Vertices=>Array.AsReadOnly(vertices);
        public int Count=>vertices.Length;
        public double Area {get;}

        // Edge i runs from vertex i to vertex (i + 1) mod n; single length formula of ADR 0008 §5.2.
        public double EdgeLength(int i)=>Length(vertices[i],vertices[(i+1)%vertices.Length]);
        public bool IsEdgeCollinear(int edge,Point a,Point b)=>
            ExactPredicates.Orientation(a,b,vertices[edge])==0 &&
            ExactPredicates.Orientation(a,b,vertices[(edge+1)%vertices.Length])==0;

        public bool Contains(Point point)
        {
            bool inside = false;
            for (int i = 0, j = vertices.Length - 1; i < vertices.Length; j = i++)
            {
                var a = vertices[j];
                var b = vertices[i];
                int side = ExactPredicates.Orientation(a, b, point);
                if (side == 0 && (point-a).Dot(point-b) <= 0) return true;
                if ((a.Z > point.Z) != (b.Z > point.Z) && (side > 0) == (b.Z > a.Z)) inside = !inside;
            }
            return inside;
        }

        public static bool TryCreate(IReadOnlyList<Point> input,out LotPolygon lot,out LotPolygonFault fault,out int at)
        {
            lot=null;at=-1;
            if(input==null || input.Count<3){fault=LotPolygonFault.TooFewVertices;return false;}
            int n=input.Count;
            var ring=new Point[n];
            for(int i=0;i<n;i++)
            {
                var p=input[i];
                if(!p.Finite){fault=LotPolygonFault.NonFiniteCoordinate;at=i;return false;}
                if(Math.Abs(p.X)>MaxCoordinate || Math.Abs(p.Z)>MaxCoordinate){fault=LotPolygonFault.CoordinateOutOfRange;at=i;return false;}
                ring[i]=new Point(p.X+0.0,p.Z+0.0); // -0.0 + 0.0 is +0.0: canonical zero
            }
            var seen=new HashSet<(double,double)>();
            for(int i=0;i<n;i++)
                if(!seen.Add((ring[i].X,ring[i].Z))){fault=LotPolygonFault.RepeatedVertex;at=i;return false;}
            for(int i=0;i<n;i++)
                if(Length(ring[i],ring[(i+1)%n])<MinEdgeLength){fault=LotPolygonFault.ShortEdge;at=i;return false;}
            if(!Simple(ring,out at)){fault=LotPolygonFault.SelfIntersection;return false;}
            double twice=0;
            for(int i=0;i<n;i++)
            {
                var a=ring[i];var b=ring[(i+1)%n];
                twice+=a.X*b.Z-b.X*a.Z;
            }
            double signedArea=twice/2;
            if(Math.Abs(signedArea)<MinArea){fault=LotPolygonFault.AreaBelowLimit;at=-1;return false;}
            if(signedArea<0)Array.Reverse(ring);
            int first=0;
            for(int i=1;i<n;i++)
                if(ring[i].X<ring[first].X || (ring[i].X==ring[first].X && ring[i].Z<ring[first].Z))first=i;
            var canonical=new Point[n];
            for(int i=0;i<n;i++)canonical[i]=ring[(first+i)%n];
            lot=new LotPolygon(canonical,Math.Abs(signedArea));
            fault=LotPolygonFault.None;
            return true;
        }

        private static double Length(Point a,Point b)
        {
            double dx=b.X-a.X,dz=b.Z-a.Z;
            return Math.Sqrt(dx*dx+dz*dz);
        }

        // Simple ring test with exact predicates: non-adjacent edges must not meet at all (touching
        // counts), and adjacent edges may share only their common vertex (no fold-back overlap).
        private static bool Simple(Point[] ring,out int at)
        {
            int n=ring.Length;
            for(int i=0;i<n;i++)
            {
                var a=ring[i];var b=ring[(i+1)%n];
                for(int j=i+1;j<n;j++)
                {
                    var c=ring[j];var d=ring[(j+1)%n];
                    bool next=j==i+1,previous=i==0 && j==n-1;
                    if(next)
                    {
                        // a-b then b-d: they overlap beyond b only if d lies on a-b's line, back over a-b.
                        if(ExactPredicates.Orientation(a,b,d)==0 && ExactPredicates.DotSign(b,a,d)>0){at=j;return false;}
                        continue;
                    }
                    if(previous)
                    {
                        // c-a then a-b: overlap beyond a only if c lies on a-b's line, over a-b.
                        if(ExactPredicates.Orientation(a,b,c)==0 && ExactPredicates.DotSign(a,b,c)>0){at=j;return false;}
                        continue;
                    }
                    if(ExactPredicates.SegmentsMeet(a,b,c,d)){at=i;return false;}
                }
            }
            at=-1;
            return true;
        }
    }
}
