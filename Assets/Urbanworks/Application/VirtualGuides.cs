using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Prolongamento do eixo a partir de uma ponta livre, no sentido de saída da via.
    public readonly struct Extension
    {
        public readonly long Node;
        public readonly Point Origin, Direction;
        public Extension(long node,Point origin,Point direction){Node=node;Origin=origin;Direction=direction;}
    }

    public readonly struct ExtensionSnap
    {
        public readonly Point Point;
        public readonly Extension First, Second;
        public readonly bool Crossing;
        public ExtensionSnap(Point point,Extension first,Extension second,bool crossing)
        {Point=point;First=first;Second=second;Crossing=crossing;}
    }

    public sealed partial class Sketchbook
    {
        // Alcance das referências virtuais. Parâmetro de interface deste laboratório, não norma.
        public const double ExtensionReach=160;

        public bool FreeEnd(long node,out Point arrival)
        {
            arrival=default;
            if(!ends.TryGetValue(node,out var joint) || joint.Arms.Count!=1 || Math.Abs(joint.Height)>1e-6)return false;
            foreach(long id in joint.Arms)arrival=roads[slots[id]].Outward(node)*-1;
            return true;
        }

        public List<Extension> Extensions()
        {
            var list=new List<Extension>();
            foreach(var pair in ends)
                if(FreeEnd(pair.Key,out var direction))list.Add(new Extension(pair.Key,pair.Value.Point,direction));
            list.Sort((a,b)=>a.Node.CompareTo(b.Node));
            return list;
        }

        // Cruzamento de dois prolongamentos tem precedência sobre um prolongamento isolado.
        public bool SnapToExtension(Point p,double radius,out ExtensionSnap snap)
        {
            snap=default;
            if(!p.Finite || radius<=0)return false;
            var rays=Extensions();
            double best=radius;
            bool found=false;
            for(int i=0;i<rays.Count;i++)
                for(int j=i+1;j<rays.Count;j++)
                {
                    var a=rays[i];var b=rays[j];
                    double det=a.Direction.X*b.Direction.Z-a.Direction.Z*b.Direction.X;
                    if(Math.Abs(det)<1e-6)continue;
                    var w=b.Origin-a.Origin;
                    double s=(w.X*b.Direction.Z-w.Z*b.Direction.X)/det;
                    double t=(w.X*a.Direction.Z-w.Z*a.Direction.X)/det;
                    if(s<=1e-6 || t<=1e-6 || s>ExtensionReach || t>ExtensionReach)continue;
                    var x=a.Origin+a.Direction*s;
                    double d=(x-p).Length;
                    if(d>best)continue;
                    best=d;found=true;snap=new ExtensionSnap(x,a,b,true);
                }
            if(found)return true;
            foreach(var ray in rays)
            {
                double s=(p-ray.Origin).Dot(ray.Direction);
                if(s<=radius || s>ExtensionReach)continue;
                var x=ray.Origin+ray.Direction*s;
                double d=(x-p).Length;
                if(d>best)continue;
                best=d;found=true;snap=new ExtensionSnap(x,ray,default,false);
            }
            return found;
        }
    }
}
