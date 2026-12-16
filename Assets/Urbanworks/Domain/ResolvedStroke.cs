using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Um traço resolvido (M4.2; proposta do M4, §3). Geometria pronta para desenhar de um único
    // traço de um grupo: bordas por amostra, alturas, especificação (largura, token de cor, padrão)
    // e coordenada longitudinal. No M4.2 a coordenada ainda é a do eixo da cadeia (MarkingChains);
    // o arco próprio do traço é do M4.3. Derivado, nunca persistido; sem aparência nem regra.
    public sealed class ResolvedStroke
    {
        public BoundaryRef Boundary {get;}
        public int StrokeIndex {get;}
        public StrokeSpec Spec {get;}
        // Grupo de origem (aparência + âncora). Só identidade geométrica para o encadeamento de
        // trechos (M4.3): mudança de grupo encerra o trecho.
        public StrokeGroup Group {get;}
        public IReadOnlyList<Point> Left {get;}
        public IReadOnlyList<Point> Right {get;}
        public IReadOnlyList<double> Heights {get;}
        public IReadOnlyList<double> Coordinates {get;}
        // Amostra sem direção transversal definida (seção degenerada): não é desenhada.
        public IReadOnlyList<bool> Degenerate {get;}
        // Divisas ligadas pelas cadeias de divisa (M4.1). Relação geométrica entre divisas; não
        // garante que o mesmo traço continue (grupo diferente ou traço ausente encerram o trecho).
        public IReadOnlyList<BoundaryRef> Linked {get;}

        internal ResolvedStroke(BoundaryRef boundary,int index,StrokeGroup group,List<Point> left,List<Point> right,
            List<double> heights,List<double> coordinates,List<bool> degenerate,IReadOnlyList<BoundaryRef> linked)
        {
            Boundary=boundary;StrokeIndex=index;Group=group;Spec=group.Strokes[index];
            Left=left.AsReadOnly();Right=right.AsReadOnly();Heights=heights.AsReadOnly();
            Coordinates=coordinates.AsReadOnly();Degenerate=degenerate.AsReadOnly();Linked=linked;
        }

        internal double[] RefinedIntervals {get;set;}
        // M4.5a: os intervalos vieram da geração anterior (mesma chave exata), sem nova integração.
        internal bool ArcReused {get;set;}
        // M4.5d: entrada da memória de arcos, para a peça reaproveitada inteira.
        internal StrokeArcWork.Key ArcKey {get;set;}
        internal object ArcEntry {get;set;}
        internal int TopologicalSample {get;set;}=-1;
        public int Count => Left.Count;
    }

    // Construção dos traços a partir das amostras existentes (FillSections, TransitionRow) e do
    // StrokeGroup.Extent do M1. Reproduz exatamente a geometria que o cliente montava antes.
    public static class StrokeBuilder
    {
        private static IReadOnlyList<BoundaryRef> Links(BoundaryChains chains,BoundaryRef boundary)
        {
            if(chains==null)return Array.Empty<BoundaryRef>();
            var list=new List<BoundaryRef>(chains.Previous(boundary));
            foreach(var b in chains.Next(boundary))if(!list.Contains(b))list.Add(b);
            return list.AsReadOnly();
        }

        // Traços do grupo na divisa k de uma via, nas amostras first…last de FillSections.
        // coordinate: coordenada longitudinal de uma estaca do eixo (a da cadeia, no M4.2).
        public static IReadOnlyList<ResolvedStroke> OnRoad(Alignment path,RoadSection section,int k,StrokeGroup group,BoundaryRef boundary,
            IReadOnlyList<(Point left,Point right,double distance)> rows,int first,int last,Func<double,double> coordinate,BoundaryChains chains=null,
            Action<ResolvedStroke,int,long,double> sampleDiagnostic=null,StrokeArcWork arcWork=null)
        {
            long roadId=boundary.Transition?0:boundary.Owner;
            if(path==null)throw new ArgumentNullException(nameof(path));
            if(group==null)throw new ArgumentNullException(nameof(group));
            var slice=section.Scan();
            Band prior=null,band=null;double x=0;
            while(slice.MoveNext())
            {
                if(slice.Index==k){band=slice.Element;x=slice.From/section.Width;break;}
                prior=slice.Element;
            }
            if(prior==null || band==null)throw new ArgumentOutOfRangeException(nameof(k),"Divisa sem bandas vizinhas.");
            var links=Links(chains,boundary);
            var strokes=new List<ResolvedStroke>();
            for(int index=0;index<group.Strokes.Count;index++)
            {
                var extent=group.Extent(index,prior.width,band.width);
                double from=x+extent.From/section.Width,to=x+extent.To/section.Width;
                var left=new List<Point>();var right=new List<Point>();var heights=new List<double>();
                var coordinates=new List<double>();var degenerate=new List<bool>();
                for(int i=first;i<=last;i++)
                {
                    var origin=rows[i].left;
                    var across=rows[i].right-origin;
                    left.Add(origin+across*from);right.Add(origin+across*to);
                    heights.Add(path.HeightAt(rows[i].distance));
                    coordinates.Add(coordinate(rows[i].distance));
                    degenerate.Add(false);
                }
                var stroke=new ResolvedStroke(boundary,index,group,left,right,heights,coordinates,degenerate,links);
                if((chains?.Origin(boundary)??0)!=0)
                {
                    bool forward=chains.Forward(boundary,true);
                    double station=forward?rows[first].distance:rows[last].distance;
                    if(Math.Abs(station-(forward?0:path.Length))<1e-9)
                        stroke.TopologicalSample=forward?0:stroke.Count-1;
                }
                if(arcWork!=null)
                {
                    double fraction=(from+to)*.5;
                    Point Evaluate(double station)
                    {
                        var row=JunctionLayout.Section(path,station);
                        return row.left+(row.right-row.left)*fraction;
                    }
                    stroke.RefinedIntervals=arcWork.Prepare(new StrokeArcWork.Key(path,k,index,fraction,null),
                        stroke.Count,i=>rows[first+i].distance,Evaluate,out bool reused);
                    stroke.ArcReused=reused;
                    stroke.ArcKey=arcWork.lastKey;stroke.ArcEntry=arcWork.lastEntry;
                }
                if(sampleDiagnostic!=null)
                    for(int i=first;i<=last;i++)sampleDiagnostic(stroke,i-first,roadId,rows[i].distance);
                strokes.Add(stroke);
            }
            return strokes;
        }

        // Traços da borda k de uma transição, a partir dos grupos já resolvidos em cada metade
        // (keyA, keyB; null onde a metade não desenha). O traço é cortado onde o grupo muda;
        // a linha que só existe do lado B começa no nó, onde a do lado A termina.
        public static IReadOnlyList<ResolvedStroke> OnTransition(JunctionPatch patch,int k,StrokeGroup keyA,StrokeGroup keyB,BoundaryRef boundary,
            Func<JunctionPatch.TransitionRow,double> coordinate,BoundaryChains chains=null,
            Action<ResolvedStroke,int,long,double> sampleDiagnostic=null,StrokeArcWork arcWork=null)
        {
            if(patch==null || !patch.IsTransition)throw new ArgumentException("Não é uma transição.",nameof(patch));
            var list=patch.Rows;
            int node=-1;
            for(int i=0;i<list.Count;i++)if(list[i].RoadId==patch.RoadA)node=i;
            var links=Links(chains,boundary);
            var strokes=new List<ResolvedStroke>();
            int start=-1;StrokeGroup current=null;
            for(int i=0;i<=list.Count;i++)
            {
                var key=i<list.Count?(list[i].RoadId==patch.RoadA?keyA:keyB):null;
                if(start>=0 && StrokeGroup.Same(key,current))continue;
                if(start>=0)
                {
                    for(int index=0;index<current.Strokes.Count;index++)
                    {
                        var stroke=Run(patch,k,start,i-1,current,index,boundary,coordinate,links,sampleDiagnostic,arcWork,node);
                        if(stroke!=null)strokes.Add(stroke);
                    }
                    start=-1;
                }
                if(key!=null){start=i==node+1 && node>=0?node:i;current=key;}
            }
            return strokes;
        }

        private static ResolvedStroke Run(JunctionPatch patch,int k,int from,int to,StrokeGroup key,int index,BoundaryRef boundary,
            Func<JunctionPatch.TransitionRow,double> coordinate,IReadOnlyList<BoundaryRef> links,Action<ResolvedStroke,int,long,double> sampleDiagnostic,StrokeArcWork arcWork,int node)
        {
            if(to-from<1)return null;
            var left=new List<Point>();var right=new List<Point>();var heights=new List<double>();
            var coordinates=new List<double>();var degenerate=new List<bool>();
            for(int i=from;i<=to;i++)
            {
                var row=patch.Rows[i];var e=row.Edges;
                var across=e[e.Length-1]-e[0];
                double length=across.Length;
                heights.Add(row.Height);coordinates.Add(coordinate(row));
                if(length<1e-9){left.Add(e[k]);right.Add(e[k]);degenerate.Add(true);continue;}
                var u=across*(1/length);
                var extent=key.Extent(index,(e[k]-e[k-1]).Length,(e[k+1]-e[k]).Length);
                left.Add(e[k]+u*extent.From);right.Add(e[k]+u*extent.To);degenerate.Add(false);
            }
            var stroke=new ResolvedStroke(boundary,index,key,left,right,heights,coordinates,degenerate,links);
            if(node>=from && node<=to)stroke.TopologicalSample=node-from;
            if(arcWork!=null)
            {
                stroke.RefinedIntervals=arcWork.Prepare(new StrokeArcWork.Key(patch,k,index,0,key),
                    stroke.Count,i=>patch.SignedStation(patch.Rows[from+i]),
                    station=>patch.StrokeCenterAt(k,key,index,station),out bool reused);
                stroke.ArcReused=reused;
                stroke.ArcKey=arcWork.lastKey;stroke.ArcEntry=arcWork.lastEntry;
            }
            if(sampleDiagnostic!=null)
                for(int i=from;i<=to;i++)sampleDiagnostic(stroke,i-from,patch.Rows[i].RoadId,patch.Rows[i].Station);
            return stroke;
        }
    }
}
