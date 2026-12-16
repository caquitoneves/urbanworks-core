using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    public sealed partial class Alignment
    {
        private static double Cross(Point a,Point b)=>a.X*b.Z-a.Z*b.X;
        public double DistanceAt(double t)
        {
            if(t<=0)return 0;
            if(t>=1)return Length;
            int i=Array.BinarySearch(parameters,t);
            if(i>=0)return Distances[i];
            i=(~i)-1;
            return Distances[i]+Arc(parameters[i],t);
        }

        // Estimativa pela corda mais próxima e projeção ortogonal no eixo analítico.
        public double Project(Point p)
        {
            double best=double.PositiveInfinity,t=0;
            for(int i=1;i<Axis.Count;i++)
            {
                var v=Axis[i]-Axis[i-1];
                double u=Math.Max(0,Math.Min(1,(p-Axis[i-1]).Dot(v)/v.Dot(v)));
                double d=(Axis[i-1]+v*u-p).Length;
                if(d>=best)continue;
                best=d;t=parameters[i-1]+u*(parameters[i]-parameters[i-1]);
            }
            for(int i=0;i<10;i++)
            {
                var v=Derivative(t);
                var r=At(t)-p;
                double denom=v.Dot(v)+r.Dot((End-Control*2+Start)*2);
                if(denom<=1e-14)break;
                double next=Math.Max(0,Math.Min(1,t-r.Dot(v)/denom));
                if(Math.Abs(next-t)<1e-13)break;
                t=next;
            }
            return t;
        }

        // Conservative pre-filter: a quadratic Bézier lies inside the triangle of its
        // control points, so when the bounding boxes of the two triangles stay apart by
        // more than the margin, no point of one curve is within the margin of the other.
        public bool HullBoxesMeet(Alignment other,double margin)
        {
            double minX=Math.Min(Start.X,Math.Min(Control.X,End.X)),maxX=Math.Max(Start.X,Math.Max(Control.X,End.X));
            double minZ=Math.Min(Start.Z,Math.Min(Control.Z,End.Z)),maxZ=Math.Max(Start.Z,Math.Max(Control.Z,End.Z));
            double otherMinX=Math.Min(other.Start.X,Math.Min(other.Control.X,other.End.X));
            double otherMaxX=Math.Max(other.Start.X,Math.Max(other.Control.X,other.End.X));
            double otherMinZ=Math.Min(other.Start.Z,Math.Min(other.Control.Z,other.End.Z));
            double otherMaxZ=Math.Max(other.Start.Z,Math.Max(other.Control.Z,other.End.Z));
            return !(maxX+margin<otherMinX || otherMaxX+margin<minX || maxZ+margin<otherMinZ || otherMaxZ+margin<minZ);
        }

        // Os segmentos geram candidatos. Somente a solução nas duas curvas
        // originais pode definir um nó físico.
        public IEnumerable<(double A,double B)> Crossings(Alignment other)
        {
            for(int i=1;i<Axis.Count;i++)
            for(int j=1;j<other.Axis.Count;j++)
            {
                Point a=Axis[i-1],b=other.Axis[j-1],u=Axis[i]-a,v=other.Axis[j]-b;
                double det=Cross(u,v);
                if(Math.Abs(det)<1e-14)continue;
                double l=Cross(b-a,v)/det,r=Cross(b-a,u)/det;
                if(l<-.001 || l>1.001 || r<-.001 || r>1.001)continue;
                double t=parameters[i-1]+l*(parameters[i]-parameters[i-1]);
                double s=other.parameters[j-1]+r*(other.parameters[j]-other.parameters[j-1]);
                for(int k=0;k<12;k++)
                {
                    var delta=other.At(s)-At(t);
                    if(delta.Length<1e-9)break;
                    var x=Derivative(t);
                    var y=other.Derivative(s);
                    double divisor=Cross(x,y);
                    if(Math.Abs(divisor)<1e-14)break;
                    t+=Cross(delta,y)/divisor;
                    s+=Cross(delta,x)/divisor;
                }
                if(!(t>=-1e-9 && t<=1+1e-9 && s>=-1e-9 && s<=1+1e-9))continue;
                t=Math.Max(0,Math.Min(1,t));s=Math.Max(0,Math.Min(1,s));
                if((At(t)-other.At(s)).Length<1e-6)yield return (t,s);
            }
        }

        public bool Slice(double from,double to,Point a,Point b,out Alignment path,out string reason)
        {
            double s=DistanceAt(from),e=DistanceAt(to);
            var grade=new VerticalProfile(Grade.Height(s,Length),Grade.Height(e,Length),
                Grade.Slope(s,Length),Grade.Slope(e,Length));
            return TryCreate(a,a+Derivative(from)*((to-from)*.5),b,Width,grade,out path,out reason);
        }
    }
}
