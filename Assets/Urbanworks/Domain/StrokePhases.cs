using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Arco individual e fase dos traços (M4.3; proposta do M4, §4.2–§4.4, decisão C1).
    // Ainda sem consumidor no renderizador. Derivado, nunca persistido; sem regra nem aparência.
    //
    // Run: maximal sequence of ResolvedStroke where the same stroke continues without a break.
    // A seam requires successive boundaries, coincident ends and the same physical specs in
    // the canonical direction. An ambiguous match ends the run.
    public static class StrokePhases
    {
        public const double SeamTolerance=1e-6;

        public sealed class PhaseSlice
        {
            internal PhaseSlice(ResolvedStroke stroke,int from,int to,long origin)
            { Stroke=stroke;From=from;To=to;OriginNode=origin; }

            public ResolvedStroke Stroke {get;}
            public int From {get;}
            public int To {get;}
            public long OriginNode {get;}
            public int Count=>Math.Abs(To-From)+1;
            public int Sample(int traversalIndex)=>From+(To>From?traversalIndex:-traversalIndex);
            internal double[] Values;
            // Run this slice belongs to in the current generation (M4.5d).
            internal Run Owner;
            public double PhaseAt(int sample)=>Values[sample-Math.Min(From,To)];
            // M4.5c: fases idênticas. O mesmo vetor compartilhado entre gerações dispensa a comparação
            // por amostra; vetores distintos são comparados valor a valor.
            public bool SamePhases(PhaseSlice other)
            {
                if(other==null || other.Values.Length!=Values.Length)return false;
                if(ReferenceEquals(Values,other.Values))return true;
                for(int i=0;i<Values.Length;i++)if(Values[i]!=other.Values[i])return false;
                return true;
            }
        }

        public sealed class Run
        {
            public IReadOnlyList<ResolvedStroke> Parts {get;internal set;}
            public IReadOnlyList<PhaseSlice> Slices {get;internal set;}
            public bool Closed {get;internal set;}
            public double Seed {get;internal set;}
            // Parte que ordena o trecho: a cabeça do trecho aberto ou a menor parte do anel.
            internal PhaseSlice Key;
        }

        public sealed class Result
        {
            internal readonly Dictionary<ResolvedStroke,List<PhaseSlice>> slices;
            // Partes por divisa e cadeias usadas: a próxima geração localiza por elas a região afetada.
            internal readonly Dictionary<BoundaryRef,List<PhaseSlice>> byBoundary;
            internal readonly BoundaryChains chains;
            internal readonly List<Run> runs;
            internal Result(Dictionary<ResolvedStroke,List<PhaseSlice>> slices,List<Run> runs,
                Dictionary<BoundaryRef,List<PhaseSlice>> byBoundary,BoundaryChains chains)
            {this.slices=slices;this.runs=runs;Runs=runs.AsReadOnly();this.byBoundary=byBoundary;this.chains=chains;}
            public IReadOnlyList<Run> Runs {get;}
            // M4.5d: trechos herdados inteiros da geração anterior, sem novo encadeamento; divisas da
            // região afetada; recálculo completo quando a região não pôde ser isolada.
            public int InheritedRuns {get;internal set;}
            public int AffectedBoundaries {get;internal set;}
            public bool FullRecompute {get;internal set;}
            // As partes do traço são as mesmas da geração anterior (objetos e fases herdados).
            public bool SameSlices(Result previous,ResolvedStroke stroke)=>previous!=null &&
                previous.slices.TryGetValue(stroke,out var a) && slices.TryGetValue(stroke,out var b) && ReferenceEquals(a,b);
            // M4.5a: trechos cujas fases foram reaproveitadas da geração anterior ou recalculadas,
            // e partes recalculadas só porque a fase de entrada mudou (arco próprio reaproveitado).
            public int ReusedRuns {get;internal set;}
            public int RecomputedRuns {get;internal set;}
            public int ReusedSlices {get;internal set;}
            public int RecomputedSlices {get;internal set;}
            public int DownstreamSlices {get;internal set;}
            // M4.5b: pares de partes examinados pela condição de emenda.
            public long CandidatePairs {get;internal set;}
            public IReadOnlyList<PhaseSlice> SlicesOf(ResolvedStroke stroke)=>slices[stroke].AsReadOnly();
            public IReadOnlyList<double> Of(ResolvedStroke stroke)
            {
                var list=slices[stroke];
                if(list.Count!=1)throw new InvalidOperationException("A emenda interior exige fases por intervalo.");
                return list[0].Values;
            }
            public bool Has(ResolvedStroke stroke)=>slices.ContainsKey(stroke);
        }

        private static Point Center(ResolvedStroke s,int i)=>(s.Left[i]+s.Right[i])*.5;
        private static double StartCoordinate(PhaseSlice part)=>part.Stroke.Coordinates[part.From];

        private static StrokeSpec InChainFrame(StrokeSpec spec,bool reverse)
        {
            if(!reverse)return spec;
            var side=spec.Governs==StrokeSide.Left?StrokeSide.Right:
                spec.Governs==StrokeSide.Right?StrokeSide.Left:StrokeSide.Both;
            return new StrokeSpec(-spec.Offset,spec.Width,spec.ColorToken,spec.Pattern,side);
        }

        private static bool SamePhysicalStroke(ResolvedStroke a,ResolvedStroke b,bool reverseA,bool reverseB)
        {
            var anchorA=reverseA?Mirror(a.Group.Anchor):a.Group.Anchor;
            var anchorB=reverseB?Mirror(b.Group.Anchor):b.Group.Anchor;
            if(anchorA!=anchorB || a.Group.Strokes.Count!=b.Group.Strokes.Count ||
                !InChainFrame(a.Spec,reverseA).Equals(InChainFrame(b.Spec,reverseB)))return false;
            var matched=new bool[b.Group.Strokes.Count];
            foreach(var left in a.Group.Strokes)
            {
                bool found=false;
                for(int i=0;i<matched.Length;i++)
                {
                    if(matched[i] || !InChainFrame(left,reverseA).Equals(InChainFrame(b.Group.Strokes[i],reverseB)))continue;
                    matched[i]=true;found=true;break;
                }
                if(!found)return false;
            }
            return true;
        }

        private static StrokeAnchor Mirror(StrokeAnchor anchor)=>
            anchor==StrokeAnchor.InsideLeft?StrokeAnchor.InsideRight:anchor==StrokeAnchor.InsideRight?StrokeAnchor.InsideLeft:StrokeAnchor.Centered;

        private sealed class Identity:IEqualityComparer<double[]>
        {
            public static readonly Identity Instance=new Identity();
            public bool Equals(double[] x,double[] y)=>ReferenceEquals(x,y);
            public int GetHashCode(double[] obj)=>System.Runtime.CompilerServices.RuntimeHelpers.GetHashCode(obj);
        }

        // A fase de um trecho é função exclusiva da semente, da sequência de partes (intervalos de
        // arco, sentido e corte) e das cordas nas emendas, dadas pelas pontas centrais das partes.
        // Coincidindo tudo isso exatamente, os valores da geração anterior são os mesmos.
        private static bool SamePhaseInputs(Run old,List<PhaseSlice> parts,bool closed,double seed)
        {
            if(old.Closed!=closed || !old.Seed.Equals(seed) || old.Slices.Count!=parts.Count)return false;
            for(int i=0;i<parts.Count;i++)
            {
                var a=old.Slices[i];var b=parts[i];
                if(!ReferenceEquals(a.Stroke.RefinedIntervals,b.Stroke.RefinedIntervals) || a.From!=b.From || a.To!=b.To)return false;
                var p=Center(a.Stroke,a.From);var q=Center(b.Stroke,b.From);
                if(!p.X.Equals(q.X) || !p.Z.Equals(q.Z))return false;
                p=Center(a.Stroke,a.To);q=Center(b.Stroke,b.To);
                if(!p.X.Equals(q.X) || !p.Z.Equals(q.Z))return false;
            }
            return true;
        }

        private static int Order(PhaseSlice a,PhaseSlice b)
        {
            var x=a.Stroke.Boundary;var y=b.Stroke.Boundary;
            int c=x.Transition.CompareTo(y.Transition);if(c!=0)return c;
            c=x.Owner.CompareTo(y.Owner);if(c!=0)return c;
            c=x.Ordinal.CompareTo(y.Ordinal);if(c!=0)return c;
            c=a.Stroke.StrokeIndex.CompareTo(b.Stroke.StrokeIndex);if(c!=0)return c;
            return StartCoordinate(a).CompareTo(StartCoordinate(b));
        }

        // Ordem canônica dos trechos: abertos pela cabeça, depois anéis pela menor parte. É a ordem
        // em que o percurso do zero os encontra.
        private static int RunOrder(Run a,Run b)
        {
            int c=a.Closed.CompareTo(b.Closed);
            return c!=0?c:Order(a.Key,b.Key);
        }

        // Partes de um traço: inteiro ou cortado na amostra topológica da origem do anel.
        private static List<PhaseSlice> Cut(ResolvedStroke stroke,BoundaryChains chains)
        {
            bool fallback=stroke.Coordinates[0]<=stroke.Coordinates[stroke.Count-1];
            bool forward=chains?.Forward(stroke.Boundary,fallback)??fallback;
            int from=forward?0:stroke.Count-1,to=forward?stroke.Count-1:0;
            long origin=chains?.Origin(stroke.Boundary)??0;
            int cut=origin!=0?stroke.TopologicalSample:-1;
            var parts=new List<PhaseSlice>(2);
            if(cut>0 && cut<stroke.Count-1)
            {
                parts.Add(new PhaseSlice(stroke,from,cut,0));
                parts.Add(new PhaseSlice(stroke,cut,to,origin));
            }
            else parts.Add(new PhaseSlice(stroke,from,to,cut==from?origin:0));
            return parts;
        }

        private static bool Linked(PhaseSlice a,PhaseSlice b,BoundaryChains chains)
        {
            var x=a.Stroke;var y=b.Stroke;
            if((Center(x,a.To)-Center(y,b.From)).Length>SeamTolerance ||
                Math.Abs(x.Heights[a.To]-y.Heights[b.From])>SeamTolerance)return false;
            bool related=x.Boundary.Equals(y.Boundary);
            if(!related && chains!=null)
                foreach(var boundary in chains.Next(x.Boundary))
                    if(boundary.Equals(y.Boundary)){related=true;break;}
            return related && SamePhysicalStroke(x,y,a.From>a.To,b.From>b.To);
        }

        private static void Index(Dictionary<BoundaryRef,List<PhaseSlice>> index,PhaseSlice part)
        {
            if(!index.TryGetValue(part.Stroke.Boundary,out var bucket))index.Add(part.Stroke.Boundary,bucket=new List<PhaseSlice>());
            bucket.Add(part);
        }

        // Estado de um cálculo: as partes a encadear (pool, em ordem canônica), as ligações
        // aceitas e os trechos produzidos.
        private sealed class Work
        {
            public readonly List<PhaseSlice> Pool=new List<PhaseSlice>();
            public readonly Dictionary<PhaseSlice,PhaseSlice> Next=new Dictionary<PhaseSlice,PhaseSlice>();
            public readonly List<Run> Runs=new List<Run>();
            public long Pairs;
            public int Reused,Recomputed,ReusedSlices,RecomputedSlices,Downstream;
        }

        // Liga as partes do pool. bucket(divisa) entrega todas as partes vigentes naquela divisa,
        // do pool ou herdadas; foreign(parte) diz se a parte é herdada. Uma ligação que tocaria
        // uma parte herdada torna o isolamento inválido (devolve falso).
        private static bool Link(Work work,BoundaryChains chains,Func<BoundaryRef,List<PhaseSlice>> bucket,Func<PhaseSlice,bool> foreign)
        {
            var previousCount=new Dictionary<PhaseSlice,int>();
            var successorCount=new Dictionary<PhaseSlice,int>();
            // M4.5b: Linked só aceita a mesma divisa ou uma divisa seguinte na cadeia. O índice por
            // divisa entrega exatamente esses candidatos, cada um uma vez; a condição de emenda,
            // a contagem de sucessores e antecessores e a rejeição de ambiguidades não mudam.
            var visited=new List<BoundaryRef>(4);
            foreach(var x in work.Pool)
            {
                visited.Clear();
                visited.Add(x.Stroke.Boundary);
                if(chains!=null)
                    foreach(var boundary in chains.Next(x.Stroke.Boundary))
                        if(!visited.Contains(boundary))visited.Add(boundary);
                foreach(var boundary in visited)
                {
                    var list=bucket(boundary);
                    if(list==null)continue;
                    foreach(var y in list)
                    {
                        if(ReferenceEquals(x,y))continue;
                        work.Pairs++;
                        if(!Linked(x,y,chains))continue;
                        if(foreign!=null && foreign(y))return false;
                        work.Next[x]=y;
                        successorCount[x]=successorCount.TryGetValue(x,out int m)?m+1:1;
                        previousCount[y]=previousCount.TryGetValue(y,out int n)?n+1:1;
                    }
                }
            }
            // Antecessores herdados de partes do pool: também cruzariam a fronteira da região.
            if(foreign!=null)
                foreach(var y in work.Pool)
                {
                    visited.Clear();
                    visited.Add(y.Stroke.Boundary);
                    if(chains!=null)
                        foreach(var boundary in chains.Previous(y.Stroke.Boundary))
                            if(!visited.Contains(boundary))visited.Add(boundary);
                    foreach(var boundary in visited)
                    {
                        var list=bucket(boundary);
                        if(list==null)continue;
                        foreach(var x in list)
                        {
                            if(!foreign(x))continue;
                            work.Pairs++;
                            if(Linked(x,y,chains))return false;
                        }
                    }
                }
            foreach(var x in work.Pool)
                if(work.Next.TryGetValue(x,out var y) && (successorCount[x]!=1 || previousCount[y]!=1))work.Next.Remove(x);
            return true;
        }

        // Percorre o pool em trechos e calcula a fase (C1). earlier: trechos anteriores que podem
        // ter as mesmas entradas exatas (M4.5a).
        private static void Walk(Work work,bool chordsForComparison,Dictionary<double[],List<Run>> earlier)
        {
            var hasPrevious=new HashSet<PhaseSlice>(work.Next.Values);
            var seen=new HashSet<PhaseSlice>();
            void TraceRun(PhaseSlice first,PhaseSlice key,bool closed)
            {
                var parts=new List<PhaseSlice>();
                var originals=new List<ResolvedStroke>();
                var current=first;
                for(;current!=null && seen.Add(current);work.Next.TryGetValue(current,out current))
                {parts.Add(current);originals.Add(current.Stroke);}
                if(closed && !ReferenceEquals(current,first))
                    throw new InvalidOperationException("Ciclo de fase incompleto.");
                double seed=closed?0:StartCoordinate(first),phase=seed;
                var run=new Run{Parts=originals.AsReadOnly(),Slices=parts.AsReadOnly(),Closed=closed,Seed=seed,Key=key};
                foreach(var part in parts)part.Owner=run;
                work.Runs.Add(run);
                if(earlier!=null && earlier.TryGetValue(first.Stroke.RefinedIntervals,out var candidates))
                    foreach(var old in candidates)
                    {
                        if(!SamePhaseInputs(old,parts,closed,seed))continue;
                        for(int i=0;i<parts.Count;i++)parts[i].Values=old.Slices[i].Values;
                        work.Reused++;work.ReusedSlices+=parts.Count;
                        return;
                    }
                work.Recomputed++;work.RecomputedSlices+=parts.Count;
                foreach(var part in parts)if(part.Stroke.ArcReused)work.Downstream++;
                Point? last=null;
                foreach(var part in parts)
                {
                    var stroke=part.Stroke;
                    int lower=Math.Min(part.From,part.To);
                    part.Values=new double[part.Count];
                    int previous=part.From;
                    for(int j=0;j<part.Count;j++)
                    {
                        int i=part.Sample(j);
                        var point=Center(stroke,i);
                        if(last.HasValue)
                            phase+=j==0 || chordsForComparison?(point-last.Value).Length:
                                stroke.RefinedIntervals[Math.Min(i,previous)];
                        part.Values[i-lower]=phase;
                        last=point;previous=i;
                    }
                }
            }
            foreach(var part in work.Pool)if(!hasPrevious.Contains(part) && !seen.Contains(part))TraceRun(part,part,false);
            foreach(var part in work.Pool)
            {
                if(seen.Contains(part))continue;
                PhaseSlice current=part,origin=null;
                do
                {
                    if(current.OriginNode!=0)
                    {
                        if(origin!=null)throw new InvalidOperationException("Ciclo com mais de uma origem topológica.");
                        origin=current;
                    }
                    current=work.Next[current];
                }while(!ReferenceEquals(current,part));
                if(origin==null)throw new InvalidOperationException("Ciclo sem origem topológica resolvida.");
                TraceRun(origin,part,true);
            }
        }

        private static Dictionary<double[],List<Run>> Earlier(IEnumerable<Run> runs)
        {
            var earlier=new Dictionary<double[],List<Run>>(Identity.Instance);
            foreach(var old in runs)
            {
                var head=old.Slices[0].Stroke.RefinedIntervals;
                if(head==null)continue;
                if(!earlier.TryGetValue(head,out var bucket))earlier.Add(head,bucket=new List<Run>(1));
                bucket.Add(old);
            }
            return earlier;
        }

        public static Result Compute(IReadOnlyList<ResolvedStroke> strokes,BoundaryChains chains,
            bool chordsForComparison=false,Result previous=null)
        {
            if(strokes==null)throw new ArgumentNullException(nameof(strokes));
            foreach(var stroke in strokes)
                if(stroke!=null && stroke.Count>=2 && !chordsForComparison && stroke.RefinedIntervals==null)
                    throw new ArgumentException("Prepare o arco adaptativo antes de calcular as fases.",nameof(strokes));
            if(previous!=null && !chordsForComparison && previous.byBoundary!=null)
            {
                var incremental=Incremental(strokes,chains,previous);
                if(incremental!=null)return incremental;
            }
            var result=Full(strokes,chains,chordsForComparison,previous);
            result.FullRecompute=previous!=null;
            return result;
        }

        // Cálculo do zero sobre todos os traços (com reaproveitamento por trecho idêntico, M4.5a).
        private static Result Full(IReadOnlyList<ResolvedStroke> strokes,BoundaryChains chains,bool chordsForComparison,Result previous)
        {
            var work=new Work();
            var slices=new Dictionary<ResolvedStroke,List<PhaseSlice>>();
            foreach(var stroke in strokes)
            {
                if(stroke==null || stroke.Count<2)continue;
                var parts=Cut(stroke,chains);
                slices.Add(stroke,parts);work.Pool.AddRange(parts);
            }
            work.Pool.Sort(Order);
            var index=new Dictionary<BoundaryRef,List<PhaseSlice>>();
            foreach(var part in work.Pool)Index(index,part);
            Link(work,chains,b=>index.TryGetValue(b,out var list)?list:null,null);
            Walk(work,chordsForComparison,previous!=null && !chordsForComparison?Earlier(previous.runs):null);
            work.Runs.Sort(RunOrder);
            return new Result(slices,work.Runs,index,chains){ReusedRuns=work.Reused,RecomputedRuns=work.Recomputed,
                ReusedSlices=work.ReusedSlices,RecomputedSlices=work.RecomputedSlices,DownstreamSlices=work.Downstream,CandidatePairs=work.Pairs};
        }

        // M4.5d: recálculo só na região afetada. Um traço é estável quando é o mesmo objeto da
        // geração anterior (a peça foi reaproveitada inteira, com as mesmas relações de cadeia nas
        // suas divisas). As divisas com traço novo ou removido formam o conjunto alterado; a ligação
        // de uma parte depende da sua divisa, das seguintes, das anteriores e das vizinhas destas,
        // então a região afetada é esse entorno de duas ligações. Trechos fora da região são
        // herdados inteiros (partes, fases e posição); os demais são encadeados de novo contando
        // também as partes herdadas vizinhas. Se alguma ligação cruzar a fronteira, devolve nulo e o
        // cálculo é feito do zero.
        private static Result Incremental(IReadOnlyList<ResolvedStroke> strokes,BoundaryChains chains,Result previous)
        {
            var current=new HashSet<ResolvedStroke>();
            var changed=new HashSet<BoundaryRef>();
            var fresh=new List<ResolvedStroke>();
            foreach(var stroke in strokes)
            {
                if(stroke==null || stroke.Count<2 || !current.Add(stroke))continue;
                if(!previous.slices.ContainsKey(stroke)){fresh.Add(stroke);changed.Add(stroke.Boundary);}
            }
            foreach(var stroke in previous.slices.Keys)if(!current.Contains(stroke))changed.Add(stroke.Boundary);
            if(changed.Count==0)
                return new Result(previous.slices,previous.runs,previous.byBoundary,chains)
                    {InheritedRuns=previous.runs.Count};
            var affected=new HashSet<BoundaryRef>();
            void Around(BoundaryChains c,BoundaryRef d)
            {
                affected.Add(d);
                if(c==null)return;
                foreach(var n in c.Next(d)){affected.Add(n);foreach(var m in c.Previous(n))affected.Add(m);}
                foreach(var p in c.Previous(d)){affected.Add(p);foreach(var m in c.Next(p))affected.Add(m);}
            }
            foreach(var d in changed){Around(chains,d);Around(previous.chains,d);}
            var tainted=new HashSet<Run>();
            foreach(var b in affected)
                if(previous.byBoundary.TryGetValue(b,out var list))
                    foreach(var part in list)tainted.Add(part.Owner);
            var work=new Work();
            var slices=new Dictionary<ResolvedStroke,List<PhaseSlice>>(previous.slices);
            foreach(var stroke in previous.slices.Keys)if(!current.Contains(stroke))slices.Remove(stroke);
            var redo=new HashSet<ResolvedStroke>(fresh);
            foreach(var run in tainted)foreach(var part in run.Slices)if(current.Contains(part.Stroke))redo.Add(part.Stroke);
            var touched=new HashSet<BoundaryRef>(changed);
            foreach(var run in tainted)foreach(var part in run.Slices)touched.Add(part.Stroke.Boundary);
            foreach(var stroke in redo)
            {
                var parts=Cut(stroke,chains);
                slices[stroke]=parts;work.Pool.AddRange(parts);touched.Add(stroke.Boundary);
            }
            work.Pool.Sort(Order);
            var pooled=new Dictionary<BoundaryRef,List<PhaseSlice>>();
            foreach(var part in work.Pool)Index(pooled,part);
            // Partes vigentes numa divisa: as do pool e as herdadas (trechos fora da região).
            var merged=new Dictionary<BoundaryRef,List<PhaseSlice>>();
            List<PhaseSlice> Bucket(BoundaryRef b)
            {
                if(merged.TryGetValue(b,out var list))return list;
                list=null;
                if(previous.byBoundary.TryGetValue(b,out var old))
                    foreach(var part in old)
                        if(!tainted.Contains(part.Owner) && current.Contains(part.Stroke))(list??=new List<PhaseSlice>()).Add(part);
                if(pooled.TryGetValue(b,out var mine)){list??=new List<PhaseSlice>();list.AddRange(mine);}
                merged.Add(b,list);
                return list;
            }
            bool inPool(PhaseSlice part)=>part.Owner==null || tainted.Contains(part.Owner);
            if(!Link(work,chains,Bucket,part=>!inPool(part)))return null;
            var candidates=new List<Run>();
            foreach(var run in tainted)candidates.Add(run);
            Walk(work,false,Earlier(candidates));
            // Índice por divisa: compartilhado onde nada mudou; refeito nas divisas tocadas.
            var index=new Dictionary<BoundaryRef,List<PhaseSlice>>(previous.byBoundary);
            foreach(var b in touched)
            {
                var list=Bucket(b);
                if(list==null || list.Count==0)index.Remove(b);
                else index[b]=list;
            }
            // Trechos: herdados na ordem anterior e novos em ordem canônica, intercalados.
            work.Runs.Sort(RunOrder);
            var runs=new List<Run>(previous.runs.Count-tainted.Count+work.Runs.Count);
            int k=0,inherited=0;
            foreach(var old in previous.runs)
            {
                if(tainted.Contains(old))continue;
                while(k<work.Runs.Count && RunOrder(work.Runs[k],old)<0)runs.Add(work.Runs[k++]);
                runs.Add(old);inherited++;
            }
            while(k<work.Runs.Count)runs.Add(work.Runs[k++]);
            return new Result(slices,runs,index,chains){ReusedRuns=work.Reused,RecomputedRuns=work.Recomputed,
                ReusedSlices=work.ReusedSlices,RecomputedSlices=work.RecomputedSlices,DownstreamSlices=work.Downstream,
                CandidatePairs=work.Pairs,InheritedRuns=inherited,AffectedBoundaries=affected.Count};
        }
    }
}
