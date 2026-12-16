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
        // Origem de cada amostra no eixo: via e estaca (M4.3, para a referência de convergência).
        public IReadOnlyList<long> Roads {get;}
        public IReadOnlyList<double> Stations {get;}
        // Amostra sem direção transversal definida (seção degenerada): não é desenhada.
        public IReadOnlyList<bool> Degenerate {get;}
        // Divisas ligadas pelas cadeias de divisa (M4.1). Relação geométrica entre divisas; não
        // garante que o mesmo traço continue (grupo diferente ou traço ausente encerram o trecho).
        public IReadOnlyList<BoundaryRef> Linked {get;}

        internal ResolvedStroke(BoundaryRef boundary,int index,StrokeGroup group,List<Point> left,List<Point> right,
            List<double> heights,List<double> coordinates,List<bool> degenerate,IReadOnlyList<BoundaryRef> linked,
            List<long> roads,List<double> stations)
        {
            Roads=roads.AsReadOnly();Stations=stations.AsReadOnly();
            Boundary=boundary;StrokeIndex=index;Group=group;Spec=group.Strokes[index];
            Left=left.AsReadOnly();Right=right.AsReadOnly();Heights=heights.AsReadOnly();
            Coordinates=coordinates.AsReadOnly();Degenerate=degenerate.AsReadOnly();Linked=linked;
        }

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
            IReadOnlyList<(Point left,Point right,double distance)> rows,int first,int last,Func<double,double> coordinate,BoundaryChains chains=null)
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
                var roads=new List<long>();var stations=new List<double>();
                for(int i=first;i<=last;i++)
                {
                    roads.Add(roadId);stations.Add(rows[i].distance);
                    var origin=rows[i].left;
                    var across=rows[i].right-origin;
                    left.Add(origin+across*from);right.Add(origin+across*to);
                    heights.Add(path.HeightAt(rows[i].distance));
                    coordinates.Add(coordinate(rows[i].distance));
                    degenerate.Add(false);
                }
                strokes.Add(new ResolvedStroke(boundary,index,group,left,right,heights,coordinates,degenerate,links,roads,stations));
            }
            return strokes;
        }

        // Traços da borda k de uma transição, a partir dos grupos já resolvidos em cada metade
        // (keyA, keyB; null onde a metade não desenha). O traço é cortado onde o grupo muda;
        // a linha que só existe do lado B começa no nó, onde a do lado A termina.
        public static IReadOnlyList<ResolvedStroke> OnTransition(JunctionPatch patch,int k,StrokeGroup keyA,StrokeGroup keyB,BoundaryRef boundary,
            Func<JunctionPatch.TransitionRow,double> coordinate,BoundaryChains chains=null)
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
                        var stroke=Run(patch,k,start,i-1,current,index,boundary,coordinate,links);
                        if(stroke!=null)strokes.Add(stroke);
                    }
                    start=-1;
                }
                if(key!=null){start=i==node+1 && node>=0?node:i;current=key;}
            }
            return strokes;
        }

        private static ResolvedStroke Run(JunctionPatch patch,int k,int from,int to,StrokeGroup key,int index,BoundaryRef boundary,
            Func<JunctionPatch.TransitionRow,double> coordinate,IReadOnlyList<BoundaryRef> links)
        {
            if(to-from<1)return null;
            var left=new List<Point>();var right=new List<Point>();var heights=new List<double>();
            var coordinates=new List<double>();var degenerate=new List<bool>();
            var roads=new List<long>();var stations=new List<double>();
            for(int i=from;i<=to;i++)
            {
                var row=patch.Rows[i];var e=row.Edges;
                roads.Add(row.RoadId);stations.Add(row.Station);
                var across=e[e.Length-1]-e[0];
                double length=across.Length;
                heights.Add(row.Height);coordinates.Add(coordinate(row));
                if(length<1e-9){left.Add(e[k]);right.Add(e[k]);degenerate.Add(true);continue;}
                var u=across*(1/length);
                var extent=key.Extent(index,(e[k]-e[k-1]).Length,(e[k+1]-e[k]).Length);
                left.Add(e[k]+u*extent.From);right.Add(e[k]+u*extent.To);degenerate.Add(false);
            }
            return new ResolvedStroke(boundary,index,key,left,right,heights,coordinates,degenerate,links,roads,stations);
        }
    }
}
