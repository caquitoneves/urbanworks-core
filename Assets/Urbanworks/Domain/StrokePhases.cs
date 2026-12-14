using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Arco individual e fase dos traços (M4.3; proposta do M4, §4.2–§4.4, decisão C1).
    // Ainda sem consumidor no renderizador. Derivado, nunca persistido; sem regra nem aparência.
    //
    // Trecho: sequência máxima de ResolvedStroke em que o mesmo traço continua sem interrupção.
    // Dois traços se encadeiam quando (a) as divisas são a mesma ou estão ligadas pelas cadeias de
    // divisa, (b) o grupo é o mesmo a menos do espelhamento do referencial (uma via com o eixo
    // invertido descreve o mesmo traço físico com deslocamentos, âncora e lado governado espelhados)
    // e (c) as pontas centrais coincidem no sentido canônico da cadeia; é essa coincidência, e não o
    // índice no grupo, que identifica o mesmo traço físico. Mais de um sucessor ou antecessor possível
    // encerra o trecho (sem herança de fase). Fase: Φ = S(nascimento) + arco acumulado sobre a
    // polilinha central do traço; um anel fechado começa na menor coordenada (nó de origem).
    public static class StrokePhases
    {
        public const double SeamTolerance=1e-6;

        public sealed class Trecho
        {
            public IReadOnlyList<ResolvedStroke> Parts {get;internal set;}
            public bool Closed {get;internal set;}
            public double Seed {get;internal set;}
        }

        public sealed class Result
        {
            private readonly Dictionary<ResolvedStroke,double[]> phases;
            internal Result(Dictionary<ResolvedStroke,double[]> phases,List<Trecho> trechos){this.phases=phases;Trechos=trechos.AsReadOnly();}
            public IReadOnlyList<Trecho> Trechos {get;}
            // Fase por amostra, na ordem original das amostras do traço.
            public IReadOnlyList<double> Of(ResolvedStroke stroke)=>phases[stroke];
            public bool Has(ResolvedStroke stroke)=>phases.ContainsKey(stroke);
        }

        private static Point Center(ResolvedStroke s,int i)=>(s.Left[i]+s.Right[i])*.5;
        // Sentido canônico: coordenada da cadeia crescente ao longo das amostras.
        private static bool Reversed(ResolvedStroke s)=>s.Coordinates[s.Count-1]<s.Coordinates[0];
        private static Point Start(ResolvedStroke s)=>Center(s,Reversed(s)?s.Count-1:0);
        private static Point End(ResolvedStroke s)=>Center(s,Reversed(s)?0:s.Count-1);
        private static double StartCoordinate(ResolvedStroke s)=>Reversed(s)?s.Coordinates[s.Count-1]:s.Coordinates[0];

        // Mesmo grupo no mesmo referencial ou no referencial espelhado.
        public static bool SamePhysicalGroup(StrokeGroup a,StrokeGroup b)
        {
            if(a==null || b==null)return false;
            if(a.Equals(b))return true;
            if(a.Strokes.Count!=b.Strokes.Count)return false;
            var mirrored=Mirror(b.Anchor);
            if(a.Anchor!=mirrored)return false;
            var x=new List<StrokeSpec>(a.Strokes);
            var y=new List<StrokeSpec>();
            foreach(var s in b.Strokes)
                y.Add(new StrokeSpec(-s.Offset,s.Width,s.ColorToken,s.Pattern,s.Governs==StrokeSide.Left?StrokeSide.Right:s.Governs==StrokeSide.Right?StrokeSide.Left:StrokeSide.Both));
            x.Sort((p,q)=>p.Offset.CompareTo(q.Offset));y.Sort((p,q)=>p.Offset.CompareTo(q.Offset));
            for(int i=0;i<x.Count;i++)if(!x[i].Equals(y[i]))return false;
            return true;
        }

        private static StrokeAnchor Mirror(StrokeAnchor anchor)=>
            anchor==StrokeAnchor.InsideLeft?StrokeAnchor.InsideRight:anchor==StrokeAnchor.InsideRight?StrokeAnchor.InsideLeft:StrokeAnchor.Centered;

        public static Result Compute(IReadOnlyList<ResolvedStroke> strokes,BoundaryChains chains)
        {
            if(strokes==null)throw new ArgumentNullException(nameof(strokes));
            var list=new List<ResolvedStroke>();
            foreach(var s in strokes)if(s!=null && s.Count>=2)list.Add(s);
            // Ordem determinista: identidade da divisa, índice do traço e posição na cadeia.
            list.Sort((a,b)=>
            {
                int c=a.Boundary.Transition.CompareTo(b.Boundary.Transition);if(c!=0)return c;
                c=a.Boundary.Owner.CompareTo(b.Boundary.Owner);if(c!=0)return c;
                c=a.Boundary.Ordinal.CompareTo(b.Boundary.Ordinal);if(c!=0)return c;
                c=a.StrokeIndex.CompareTo(b.StrokeIndex);if(c!=0)return c;
                return StartCoordinate(a).CompareTo(StartCoordinate(b));
            });
            bool Linked(ResolvedStroke x,ResolvedStroke y)
            {
                if(!SamePhysicalGroup(x.Group,y.Group))return false;
                bool related=x.Boundary.Equals(y.Boundary);
                if(!related && chains!=null)
                {
                    foreach(var b in chains.Next(x.Boundary))if(b.Equals(y.Boundary)){related=true;break;}
                    if(!related)foreach(var b in chains.Previous(x.Boundary))if(b.Equals(y.Boundary)){related=true;break;}
                }
                return related && (End(x)-Start(y)).Length<=SeamTolerance;
            }
            var next=new Dictionary<ResolvedStroke,ResolvedStroke>();
            var previousCount=new Dictionary<ResolvedStroke,int>();
            var successors=new Dictionary<ResolvedStroke,List<ResolvedStroke>>();
            foreach(var x in list)
            {
                var found=new List<ResolvedStroke>();
                foreach(var y in list)if(!ReferenceEquals(x,y) && Linked(x,y))found.Add(y);
                successors[x]=found;
                foreach(var y in found)previousCount[y]=previousCount.TryGetValue(y,out int n)?n+1:1;
            }
            // Só encadeia quando a ligação é única nos dois sentidos.
            foreach(var x in list)
            {
                var found=successors[x];
                if(found.Count==1 && previousCount[found[0]]==1)next[x]=found[0];
            }
            var hasPrevious=new HashSet<ResolvedStroke>(next.Values);
            var phases=new Dictionary<ResolvedStroke,double[]>();
            var trechos=new List<Trecho>();
            void Walk(ResolvedStroke first,bool closed)
            {
                var parts=new List<ResolvedStroke>();
                var current=first;
                do{parts.Add(current);}while(next.TryGetValue(current,out current) && !ReferenceEquals(current,first) && !phases.ContainsKey(current));
                double seed=StartCoordinate(first),phase=seed;
                Point? last=null;
                foreach(var s in parts)
                {
                    var values=new double[s.Count];
                    bool reversed=Reversed(s);
                    for(int j=0;j<s.Count;j++)
                    {
                        int i=reversed?s.Count-1-j:j;
                        var c=Center(s,i);
                        if(last.HasValue)phase+=(c-last.Value).Length;
                        values[i]=phase;last=c;
                    }
                    phases[s]=values;
                }
                trechos.Add(new Trecho{Parts=parts.AsReadOnly(),Closed=closed,Seed=seed});
            }
            // Trechos abertos: começam onde não há antecessor (nascimento).
            foreach(var s in list)if(!hasPrevious.Contains(s) && !phases.ContainsKey(s))Walk(s,false);
            // O que sobra está em ciclos: cada anel começa no traço de menor coordenada inicial.
            while(true)
            {
                ResolvedStroke origin=null;
                foreach(var s in list)
                    if(!phases.ContainsKey(s) && (origin==null || StartCoordinate(s)<StartCoordinate(origin)))origin=s;
                if(origin==null)break;
                Walk(origin,true);
            }
            return new Result(phases,trechos);
        }
    }
}
