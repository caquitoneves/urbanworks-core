using System;
using System.Linq;
using System.Numerics;
using System.Reflection;
using Urbanworks.Domain;

// U08.1 · lot geometry: LotPolygon validation and canonical form, PolygonOps facade contract (ADR 0010 §2).
static class LotPolygonChecks
{
    static void Check(bool passed,string name)
    {
        if(!passed)throw new Exception("U08.1 · "+name);
    }

    static LotPolygon Valid(string name,params Point[] ring)
    {
        Check(LotPolygon.TryCreate(ring,out var lot,out var fault,out _),name+" is valid ("+fault+")");
        return lot;
    }

    static void Refused(string name,LotPolygonFault expected,params Point[] ring)
    {
        Check(!LotPolygon.TryCreate(ring,out var lot,out var fault,out _) && lot==null && fault==expected,
            name+" refused as "+expected+" (got "+fault+")");
    }

    static Point P(double x,double z)=>new Point(x,z);
    static LotPolygon Rect(double x0,double z0,double x1,double z1)=>Valid("rectangle",P(x0,z0),P(x1,z0),P(x1,z1),P(x0,z1));

    public static void Run()
    {
        // Required shapes: triangle, L-shaped (concave), narrow and long.
        var triangle=Valid("triangle",P(0,0),P(30,0),P(10,25));
        Check(triangle.Area==375,"triangle area");
        var l=Valid("L-shaped lot",P(0,0),P(30,0),P(30,12),P(12,12),P(12,40),P(0,40));
        Check(l.Area==696,"L-shaped area");
        var narrow=Valid("narrow long lot",P(0,0),P(4.5,0),P(4.5,220),P(0,220));
        Check(narrow.Area==990,"narrow long area");

        // Canonical form: positive orientation, lexicographically smallest vertex first, -0.0 normalized.
        var clockwise=Valid("clockwise input",P(10,25),P(30,0),P(0,0));
        Check(clockwise.Vertices.SequenceEqual(new[]{P(0,0),P(30,0),P(10,25)}),"canonical orientation and start");
        var negativeZero=Valid("negative zero",P(-0.0,-0.0),P(5,0),P(5,5));
        Check(BitConverter.DoubleToInt64Bits(negativeZero.Vertices[0].X)==0 &&
            BitConverter.DoubleToInt64Bits(negativeZero.Vertices[0].Z)==0,"-0.0 becomes +0.0");
        Check(Math.Abs(l.EdgeLength(1)-12)==0,"edge length formula");

        // Degenerate rings are refused with a reason, before any library sees them.
        Refused("two vertices",LotPolygonFault.TooFewVertices,P(0,0),P(1,0));
        Refused("NaN",LotPolygonFault.NonFiniteCoordinate,P(0,0),P(double.NaN,0),P(0,5));
        Refused("infinity",LotPolygonFault.NonFiniteCoordinate,P(0,0),P(10,double.PositiveInfinity),P(0,5));
        Refused("beyond 1e7 m",LotPolygonFault.CoordinateOutOfRange,P(0,0),P(1.0e7+1,0),P(0,5));
        Refused("closed ring with repeated first vertex",LotPolygonFault.RepeatedVertex,P(0,0),P(10,0),P(10,10),P(0,0));
        Refused("consecutive coincident vertices",LotPolygonFault.RepeatedVertex,P(0,0),P(10,0),P(10,0),P(10,10));
        Refused("short edge",LotPolygonFault.ShortEdge,P(0,0),P(10,0),P(10,5e-7),P(0,10));
        Refused("bow-tie",LotPolygonFault.SelfIntersection,P(0,0),P(10,10),P(10,0),P(0,10));
        Refused("vertex touching a non-adjacent edge",LotPolygonFault.SelfIntersection,
            P(0,0),P(10,0),P(10,10),P(6,10),P(5,0),P(4,10),P(0,10));
        Refused("fold-back spike",LotPolygonFault.SelfIntersection,P(0,0),P(10,0),P(10,10),P(10,4),P(0,10));
        Refused("collinear triangle",LotPolygonFault.SelfIntersection,P(0,0),P(5,0),P(10,0));
        Refused("area below 1 mm²",LotPolygonFault.AreaBelowLimit,P(0,0),P(1000,0),P(500,1e-9));
        // One subnormal step above the edge is not touching.
        Valid("notch one step above the edge",P(0,0),P(10,0),P(10,10),P(6,10),P(5,double.Epsilon),P(4,10),P(0,10));

        // Exact predicates agree with an independent exact evaluation on near-degenerate triples.
        var orientation=typeof(LotPolygon).Assembly.GetType("Urbanworks.Domain.ExactPredicates",true)
            .GetMethod("Orientation",BindingFlags.Static|BindingFlags.Public|BindingFlags.NonPublic);
        var random=new Random(81);
        int naiveWrong=0;
        for(int i=0;i<20000;i++)
        {
            var a=P(.5,.5);var b=P(12,12);
            double x=24+(random.Next(256)-128)*Math.Pow(2,-48);
            double z=24+(random.Next(256)-128)*Math.Pow(2,-48);
            var c=P(x,z);
            int expected=Exact(a,b,c);
            Check((int)orientation.Invoke(null,new object[]{a,b,c})==expected,"exact orientation");
            double naive=(b.X-a.X)*(c.Z-a.Z)-(b.Z-a.Z)*(c.X-a.X);
            if(Math.Sign(naive)!=expected)naiveWrong++;
        }

        // PolygonOps: holes, multi-part, precision 4, thresholds, determinism.
        var yard=PolygonOps.Difference(PlanarRegion.Of(Rect(0,0,30,30)),PlanarRegion.Of(Rect(10,10,20,20)));
        Check(yard.PartCount==1 && yard[0].HoleCount==1 && Math.Abs(yard.Area-800)<1e-9,"courtyard: one part with one hole, 800 m²");
        var split=PolygonOps.Difference(PlanarRegion.Of(Rect(0,0,40,20)),PlanarRegion.Of(Rect(18,-1,22,21)));
        Check(split.PartCount==2 && Math.Abs(split.Area-720)<1e-9,"strip across the lot yields two parts");
        var union=PolygonOps.Union(PlanarRegion.Of(Rect(0,0,10,10)),PlanarRegion.Of(Rect(5,0,15,10)));
        Check(union.PartCount==1 && Math.Abs(union.Area-150)<1e-9,"union of overlapping lots");
        var quantized=PolygonOps.Intersection(PlanarRegion.Of(Rect(0,0,10.123456,10)),PlanarRegion.Of(Rect(5,0,20,10)));
        double edge=quantized[0].Outer.Max(p=>p.X);
        Check(Math.Abs(edge-10.1235)<1e-12,"results are quantized at 4 decimal places (10.123456 → "+edge+")");
        Check(PolygonOps.Precision==4,"precision constant");
        // Threshold rule on both sides of a 0.5 m² invasion limit, far from the origin.
        foreach(double origin in new[]{0.0,-9876.54321,10000.123456})
        {
            var lot=PlanarRegion.Of(Rect(origin,origin,origin+20.123456789,origin+30.987654321));
            foreach(double eps in new[]{1e-3,-1e-3})
            {
                double w=.73,h=(.5+eps)/w;
                var road=PlanarRegion.Of(Rect(origin+20.123456789-w,origin+30.987654321-h,origin+40,origin+50));
                Check(PolygonOps.OverlapExceeds(lot,road,.5)==(eps>0),$"invasion threshold at 0.5 m² {(eps>0?"+":"-")}1e-3 (origin {origin})");
            }
        }
        var first=PolygonOps.Difference(PlanarRegion.Of(l),PlanarRegion.Of(Rect(-5,-5,35,3)));
        var second=PolygonOps.Difference(PlanarRegion.Of(l),PlanarRegion.Of(Rect(-5,-5,35,3)));
        Check(Enumerable.Range(0,first.PartCount).All(i=>first[i].Outer.SequenceEqual(second[i].Outer)),"deterministic results");
        // The facade exposes no Clipper2 type in the public surface of the Domain.
        foreach(var type in typeof(PolygonOps).Assembly.GetExportedTypes())
            foreach(var member in type.GetMembers(BindingFlags.Public|BindingFlags.Instance|BindingFlags.Static|BindingFlags.DeclaredOnly))
            {
                var types=member switch
                {
                    MethodInfo m=>m.GetParameters().Select(p=>p.ParameterType).Append(m.ReturnType),
                    PropertyInfo p=>new[]{p.PropertyType},
                    FieldInfo f=>new[]{f.FieldType},
                    _=>Enumerable.Empty<Type>()
                };
                Check(types.All(t=>t.Namespace!="Clipper2Lib"),"no Clipper2 type in "+type.Name+"."+member.Name);
            }
        Console.WriteLine($"U08.1 · LotPolygon and PolygonOps: triangle, L-shaped and narrow lots valid; 12 degenerate rings refused with reason; exact orientation in 20000 near-collinear cases (naive sign wrong in {naiveWrong}); hole, multi-part, union, precision 4, 0.5 m² threshold ±1e-3, determinism and no Clipper2 type exposed");
    }

    // Independent exact orientation: rational values from the IEEE fields, cross-multiplied.
    static int Exact(Point a,Point b,Point c)
    {
        static (BigInteger n,int e) R(double v)
        {
            long bits=BitConverter.DoubleToInt64Bits(v);
            int e=(int)((bits>>52)&0x7FF);long m=bits&((1L<<52)-1);
            if(e==0)e=1;else m|=1L<<52;
            return (bits<0?-m:m,e-1075);
        }
        var vs=new[]{a.X,a.Z,b.X,b.Z,c.X,c.Z}.Select(R).ToArray();
        int low=vs.Min(v=>v.e);
        var s=vs.Select(v=>v.n*BigInteger.Pow(2,v.e-low)).ToArray();
        return ((s[2]-s[0])*(s[5]-s[1])-(s[3]-s[1])*(s[4]-s[0])).Sign;
    }
}
