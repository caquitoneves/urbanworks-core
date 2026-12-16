using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Primitivas universais de sinalização longitudinal (M1 da especificação USA P0).
    // Só geometria e aparência opaca: nenhuma cor legal, função ou regra regional.

    public enum StrokePatternKind { Continuous, Dashed }

    // Padrão longitudinal em metros. A fase vem da coordenada contínua da cadeia.
    public readonly struct StrokePattern : IEquatable<StrokePattern>
    {
        public readonly StrokePatternKind Kind;
        public readonly double Segment, Gap;
        private StrokePattern(StrokePatternKind kind,double segment,double gap){Kind=kind;Segment=segment;Gap=gap;}

        public static StrokePattern Continuous => default;

        public static StrokePattern Dashed(double segment,double gap)
        {
            if(!Point.IsFinite(segment+gap) || segment<=0 || gap<=0)
                throw new ArgumentOutOfRangeException(nameof(segment),"Traço e vão precisam ser positivos.");
            return new StrokePattern(StrokePatternKind.Dashed,segment,gap);
        }

        public double Period => Kind==StrokePatternKind.Dashed?Segment+Gap:0;

        public bool Equals(StrokePattern other)=>Kind==other.Kind && Segment==other.Segment && Gap==other.Gap;
        public override bool Equals(object obj)=>obj is StrokePattern other && Equals(other);
        public override int GetHashCode()=>HashCode.Combine(Kind,Segment,Gap);
    }

    // Lado geométrico cuja circulação a mensagem do traço governa (§4.1). Não move o traço.
    public enum StrokeSide { Both, Left, Right }

    // Como o grupo se apoia na linha de referência da divisa (§4.1).
    public enum StrokeAnchor { Centered, InsideLeft, InsideRight }

    // Um traço longitudinal. Offset em metros a partir da linha de referência,
    // positivo para a direita do referencial da divisa. ColorToken é opaco.
    public readonly struct StrokeSpec : IEquatable<StrokeSpec>
    {
        public readonly double Offset, Width;
        public readonly string ColorToken;
        public readonly StrokePattern Pattern;
        public readonly StrokeSide Governs;

        public StrokeSpec(double offset,double width,string colorToken,StrokePattern pattern,StrokeSide governs=StrokeSide.Both)
        {
            if(!Point.IsFinite(offset+width) || width<=0)
                throw new ArgumentOutOfRangeException(nameof(width),"Traço com largura inválida.");
            if(string.IsNullOrWhiteSpace(colorToken))
                throw new ArgumentException("Traço sem token de cor.",nameof(colorToken));
            Offset=offset;Width=width;ColorToken=colorToken;Pattern=pattern;Governs=governs;
        }

        public bool Equals(StrokeSpec other)=>Offset==other.Offset && Width==other.Width &&
            ColorToken==other.ColorToken && Pattern.Equals(other.Pattern) && Governs==other.Governs;
        public override bool Equals(object obj)=>obj is StrokeSpec other && Equals(other);
        public override int GetHashCode()=>HashCode.Combine(Offset,Width,ColorToken,Pattern,Governs);
    }

    // Traços paralelos independentes aplicados a uma divisa. Linhas duplas e mistas
    // são composições: cada traço tem deslocamento, largura, cor e padrão próprios.
    public sealed class StrokeGroup : IEquatable<StrokeGroup>
    {
        public StrokeAnchor Anchor {get;}
        public IReadOnlyList<StrokeSpec> Strokes {get;}

        public StrokeGroup(StrokeAnchor anchor,IEnumerable<StrokeSpec> strokes)
        {
            if(strokes==null)throw new ArgumentNullException(nameof(strokes));
            var list=new List<StrokeSpec>(strokes);
            if(list.Count==0)throw new ArgumentException("Grupo sem traços.",nameof(strokes));
            Anchor=anchor;Strokes=list.AsReadOnly();
        }

        public StrokeGroup WithAnchor(StrokeAnchor anchor)=>anchor==Anchor?this:new StrokeGroup(anchor,Strokes);

        // Envoltória lateral do grupo, sem ajuste: menor e maior extremidade dos traços.
        public (double Left,double Right) Envelope
        {
            get
            {
                double left=double.PositiveInfinity,right=double.NegativeInfinity;
                foreach(var s in Strokes){left=Math.Min(left,s.Offset-s.Width*.5);right=Math.Max(right,s.Offset+s.Width*.5);}
                return (left,right);
            }
        }

        // Extensão lateral do traço index em relação à linha de referência, ajustada às
        // larguras das bandas vizinhas: centrado, o grupo encolhe até caber na menor
        // banda; ancorado, encosta na linha por dentro de uma banda e não a ultrapassa.
        public (double From,double To) Extent(int index,double leftWidth,double rightWidth)
        {
            var s=Strokes[index];
            double from=s.Offset-s.Width*.5,to=s.Offset+s.Width*.5;
            var envelope=Envelope;
            switch(Anchor)
            {
                case StrokeAnchor.InsideLeft:
                    from-=envelope.Right;to-=envelope.Right;
                    return (Math.Max(from,-leftWidth),Math.Max(to,-leftWidth));
                case StrokeAnchor.InsideRight:
                    from-=envelope.Left;to-=envelope.Left;
                    return (Math.Min(from,rightWidth),Math.Min(to,rightWidth));
                default:
                    double half=Math.Max(Math.Abs(envelope.Left),Math.Abs(envelope.Right));
                    double scale=half>0?Math.Min(1,Math.Min(leftWidth,rightWidth)/half):1;
                    return (from*scale,to*scale);
            }
        }

        public bool Equals(StrokeGroup other)
        {
            if(ReferenceEquals(this,other))return true;
            if(other==null || Anchor!=other.Anchor || Strokes.Count!=other.Strokes.Count)return false;
            for(int i=0;i<Strokes.Count;i++)if(!Strokes[i].Equals(other.Strokes[i]))return false;
            return true;
        }
        public override bool Equals(object obj)=>Equals(obj as StrokeGroup);
        public override int GetHashCode()
        {
            int hash=(int)Anchor;
            foreach(var s in Strokes)hash=HashCode.Combine(hash,s);
            return hash;
        }
        public static bool Same(StrokeGroup a,StrokeGroup b)=>a==null?b==null:a.Equals(b);
    }
}
