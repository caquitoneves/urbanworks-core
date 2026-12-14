using System;

namespace Urbanworks.Domain
{
    // Metres from the left edge looking along the alignment. A reversed
    // junction mouth mirrors the distances but retains catalog indices.
    public readonly struct RoadSection
    {
        private readonly Band[] bands;
        public readonly double Width;
        private RoadSection(Band[] bands,double width){this.bands=bands;Width=width;}

        public static bool TryCreate(Band[] bands,double width,out RoadSection section,out string error)
        {
            section=default;
            error="Elemento de perfil inválido";
            if(bands==null || bands.Length==0 || !Point.IsFinite(width) || width<=0)return false;
            double sum=0;
            for(int i=0;i<bands.Length;i++)
            {
                var b=bands[i];
                if(b==null || !Point.IsFinite(b.width) || b.width<=0 || string.IsNullOrEmpty(b.kind) ||
                    (b.kind=="Sidewalk" && i!=0 && i!=bands.Length-1))return false;
                sum+=b.width;
                if(i<bands.Length-1 && sum>=width)return false;
            }
            if(Math.Abs(sum-width)>1e-6){error="Largura incompatível com o perfil";return false;}
            section=new RoadSection(bands,width);
            error=null;
            return true;
        }

        public Cursor Scan(bool reverse=false)=>new Cursor(this,reverse);

        public struct Cursor
        {
            private readonly RoadSection section;
            private readonly bool reverse;
            private int ordinal;
            public int Index=>reverse?section.bands.Length-1-ordinal:ordinal;
            public Band Element=>section.bands[Index];
            public double From {get;private set;}
            public double To {get;private set;}

            internal Cursor(RoadSection section,bool reverse)
            {
                this.section=section;this.reverse=reverse;ordinal=-1;From=To=0;
            }

            public bool MoveNext()
            {
                if(++ordinal>=section.bands.Length)return false;
                From=To;
                To=ordinal==section.bands.Length-1?section.Width:From+Element.width;
                return true;
            }
        }
    }
}
