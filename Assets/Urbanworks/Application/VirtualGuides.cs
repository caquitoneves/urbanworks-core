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
        // É o caso sem direção de chegada do alinhamento relacional (AlignEnd).
        public bool SnapToExtension(Point p,double radius,out ExtensionSnap snap)
        {
            snap=default;
            if(!AlignEnd(new EndAlignmentQuery{Cursor=p,Tolerance=radius,ExtensionsOnly=true},out var hit))return false;
            static Extension Ray(EndReference r)=>new Extension(r.Node,r.Origin,r.Exit);
            snap=new ExtensionSnap(hit.Position,Ray(hit.First),hit.HasSecond?Ray(hit.Second):default,hit.HasSecond);
            return true;
        }
    }
}
