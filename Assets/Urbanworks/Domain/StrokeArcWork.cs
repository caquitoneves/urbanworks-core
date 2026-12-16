using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Preparação opt-in dos arcos do M4.3. A malha não recebe as amostras adicionais.
    //
    // M4.5a: os intervalos de arco de um traço são função exclusiva da curva de origem (a via ou
    // a transição, objetos imutáveis), da posição transversal do traço nessa curva e dos parâmetros
    // de amostragem. Essa é a chave exata da memória. Um traço cuja chave coincide, bit a bit, com
    // um traço da preparação anterior recebe o mesmo vetor de intervalos, sem nova integração;
    // qualquer diferença integra de novo. A memória guarda só a geração anterior.
    public sealed class StrokeArcWork
    {
        private const double ErrorPerMetre=5e-7;

        // Identidade da curva integrada. Source é o Alignment (via) ou o JunctionPatch (transição),
        // comparados por referência: são imutáveis e o layout só reaproveita o objeto quando a
        // geometria não mudou. Fraction é a posição transversal na via; Group e Stroke identificam
        // o traço na transição. Os parâmetros de amostragem completam a chave.
        internal readonly struct Key:IEquatable<Key>
        {
            public readonly object Source;
            public readonly int Boundary,Stroke;
            public readonly double Fraction;
            public readonly StrokeGroup Group;
            public Key(object source,int boundary,int stroke,double fraction,StrokeGroup group)
            {Source=source;Boundary=boundary;Stroke=stroke;Fraction=fraction;Group=group;}
            public bool Equals(Key other)=>ReferenceEquals(Source,other.Source) && Boundary==other.Boundary &&
                Stroke==other.Stroke && Fraction.Equals(other.Fraction) && Equals(Group,other.Group);
            public override bool Equals(object obj)=>obj is Key other && Equals(other);
            public override int GetHashCode()=>HashCode.Combine(
                System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(Source),Boundary,Stroke,Fraction);
        }

        internal sealed class Entry
        {
            public double[] Parameters;
            public double[] Intervals;
            public long Subdivisions;
        }

        private readonly Dictionary<Key,List<Entry>> previous;
        private readonly Dictionary<Key,List<Entry>> current=new Dictionary<Key,List<Entry>>();

        public StrokeArcWork(StrokeArcWork previous=null)=>this.previous=previous?.current;

        // M4.5d: a ponta final de um intervalo é a ponta inicial do seguinte. A função avaliada é
        // pura, então o mesmo parâmetro devolve o mesmo ponto; reaproveitar a avaliação não altera
        // nenhum bit do resultado. Desligável só para a demonstração de equivalência.
        internal bool ShareEndpoints=true;

        // Integração feita nesta preparação.
        public long Evaluations {get;private set;}
        public long Subdivisions {get;private set;}
        // Traços integrados e traços que reaproveitaram o vetor da geração anterior.
        public int ComputedStrokes {get;private set;}
        public int ReusedStrokes {get;private set;}
        // Subdivisões que valem para o plano vigente, integradas agora ou reaproveitadas.
        public long CurrentSubdivisions {get;private set;}
        // Bytes retidos pela geração vigente: intervalos e parâmetros da chave.
        public long RetainedPayloadBytes {get;private set;}
        public long RetainedKeyBytes {get;private set;}

        internal double[] Prepare(Key key,int count,Func<int,double> parameter,Func<double,Point> evaluate,out bool reused)
        {
            var parameters=new double[count];
            for(int i=0;i<count;i++)parameters[i]=parameter(i);
            var found=Find(current,key,parameters)??Find(previous,key,parameters);
            if(found!=null)
            {
                reused=true;
                ReusedStrokes++;
                Keep(key,found);
                lastKey=key;lastEntry=found;
                return found.Intervals;
            }
            reused=false;
            long before=Subdivisions;
            var entry=new Entry{Parameters=parameters,Intervals=Integrate(parameters,evaluate)};
            entry.Subdivisions=Subdivisions-before;
            ComputedStrokes++;
            Keep(key,entry);
            lastKey=key;lastEntry=entry;
            return entry.Intervals;
        }

        internal Key lastKey;
        internal Entry lastEntry;

        // M4.5d: traços de uma peça reaproveitada inteira entram na geração vigente com o mesmo
        // vetor, para continuarem disponíveis à próxima preparação.
        public void Carry(IEnumerable<ResolvedStroke> strokes)
        {
            foreach(var stroke in strokes)
            {
                if(!(stroke.ArcEntry is Entry entry))continue;
                ReusedStrokes++;
                CarriedStrokes++;
                stroke.ArcReused=true;
                Keep(stroke.ArcKey,entry);
            }
        }
        public int CarriedStrokes {get;private set;}

        private static Entry Find(Dictionary<Key,List<Entry>> memory,Key key,double[] parameters)
        {
            if(memory==null || !memory.TryGetValue(key,out var list))return null;
            foreach(var entry in list)
            {
                var p=entry.Parameters;
                if(p.Length!=parameters.Length)continue;
                bool same=true;
                for(int i=0;i<p.Length && same;i++)same=p[i].Equals(parameters[i]);
                if(same)return entry;
            }
            return null;
        }

        private void Keep(Key key,Entry entry)
        {
            if(!current.TryGetValue(key,out var list))current.Add(key,list=new List<Entry>(1));
            if(list.Contains(entry))return;
            list.Add(entry);
            CurrentSubdivisions+=entry.Subdivisions;
            RetainedPayloadBytes+=entry.Intervals.Length*sizeof(double);
            RetainedKeyBytes+=entry.Parameters.Length*sizeof(double);
        }

        private double[] Integrate(double[] parameters,Func<double,Point> evaluate)
        {
            int count=parameters.Length;
            var intervals=new double[count-1];
            Point At(double value){Evaluations++;return evaluate(value);}
            double Step(double a,double b,Point first,Point mid,Point last,int depth)
            {
                double m=(a+b)*.5;
                var q1=At((a+m)*.5);var q3=At((m+b)*.5);
                double coarse=(mid-first).Length+(last-mid).Length;
                double fine=(q1-first).Length+(mid-q1).Length+(q3-mid).Length+(last-q3).Length;
                double correction=Math.Max(0,fine-coarse)/3;
                if(correction<=ErrorPerMetre*Math.Abs(b-a))return fine+correction;
                if(depth>=20)throw new InvalidOperationException("Integração do arco não convergiu.");
                Subdivisions++;
                return Step(a,m,first,q1,mid,depth+1)+Step(m,b,mid,q3,last,depth+1);
            }
            // Últimas duas pontas avaliadas: cobrem parâmetros crescentes e decrescentes.
            // Comparação pelos bits do parâmetro: só o mesmo valor exato reaproveita o ponto.
            long t1=0,t2=0;int known=0;Point p1=default,p2=default;
            Point End(double t)
            {
                long bits=BitConverter.DoubleToInt64Bits(t);
                if(ShareEndpoints)
                {
                    if(known>=1 && bits==t1)return p1;
                    if(known>=2 && bits==t2)return p2;
                }
                var p=At(t);
                t2=t1;p2=p1;t1=bits;p1=p;known=Math.Min(2,known+1);
                return p;
            }
            for(int i=1;i<count;i++)
            {
                double a=parameters[i-1],b=parameters[i];
                if(a==b)continue;
                if(a>b)(a,b)=(b,a);
                var first=End(a);var middle=At((a+b)*.5);var last=End(b);
                intervals[i-1]=Step(a,b,first,middle,last,0);
            }
            return intervals;
        }
    }
}
