using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Cadeias de divisa (M4.1; proposta do M4, §3). Ligam cada divisa de uma via à divisa
    // correspondente da transição e da via seguinte, na mesma travessia e no mesmo sentido
    // canônico de MarkingChains. Dado derivado, nunca persistido, e sem consumidores no M4.1.
    //
    // A estrutura é um grafo dirigido no sentido canônico: numa transição em que uma banda
    // nasce, uma divisa da via pode se ligar a mais de uma divisa da transição (por exemplo,
    // a linha central que se abre nos dois bordos do canteiro). Cada ligação é entre
    // identidades estáveis (BoundaryRef), nunca entre posições de listas.
    public sealed class BoundaryChains
    {
        private readonly List<(BoundaryRef From,BoundaryRef To)> links=new List<(BoundaryRef,BoundaryRef)>();
        private readonly Dictionary<BoundaryRef,List<BoundaryRef>> next=new Dictionary<BoundaryRef,List<BoundaryRef>>();
        private readonly Dictionary<BoundaryRef,List<BoundaryRef>> previous=new Dictionary<BoundaryRef,List<BoundaryRef>>();
        private static readonly BoundaryRef[] none=new BoundaryRef[0];

        public IReadOnlyList<(BoundaryRef From,BoundaryRef To)> Links => links;
        public IReadOnlyList<BoundaryRef> Next(BoundaryRef boundary)=>next.TryGetValue(boundary,out var list)?list:(IReadOnlyList<BoundaryRef>)none;
        public IReadOnlyList<BoundaryRef> Previous(BoundaryRef boundary)=>previous.TryGetValue(boundary,out var list)?list:(IReadOnlyList<BoundaryRef>)none;

        private void Link(BoundaryRef from,BoundaryRef to)
        {
            links.Add((from,to));
            if(!next.TryGetValue(from,out var forward))next.Add(from,forward=new List<BoundaryRef>());
            if(!previous.TryGetValue(to,out var backward))previous.Add(to,backward=new List<BoundaryRef>());
            if(!forward.Contains(to))forward.Add(to);
            if(!backward.Contains(from))backward.Add(from);
        }

        internal static BoundaryChains Build(JunctionLayout layout,List<(List<(PhysicalRoad road,bool forward)> roads,bool ring)> sequences)
        {
            var result=new BoundaryChains();
            if(layout==null)return result;
            foreach(var (roads,ring) in sequences)
            {
                int count=roads.Count;
                for(int i=0;i<count;i++)
                {
                    if(i==count-1 && !ring)break;
                    var (from,fromForward)=roads[i];
                    var (to,toForward)=roads[(i+1)%count];
                    long node=fromForward?from.EndId:from.StartId;
                    var arms=layout.ArmsAt(node);
                    if(arms==null || arms.Count!=2)continue;
                    var patch=arms[0].Patch;
                    var bandsFrom=BandsOf(arms,from);var bandsTo=BandsOf(arms,to);
                    if(bandsFrom==null || bandsTo==null)continue;
                    if(patch==null)
                    {
                        // Nó em linha sem transição: o mesmo perfil continua. A divisa c no sentido da
                        // cadeia é a mesma nos dois lados.
                        if(bandsFrom.Length!=bandsTo.Length)continue;
                        int n=bandsFrom.Length;
                        for(int c=0;c<=n;c++)
                            result.Link(BoundaryRef.OnRoad(from,fromForward?c:n-c,n),BoundaryRef.OnRoad(to,toForward?c:n-c,n));
                    }
                    else if(patch.IsTransition)
                    {
                        bool fromIsA=from.Id==patch.RoadA;
                        var roadA=fromIsA?from:to;var roadB=fromIsA?to:from;
                        var bandsA=fromIsA?bandsFrom:bandsTo;var bandsB=fromIsA?bandsTo:bandsFrom;
                        // Leitura dos braços em direção ao nó (ProfileTransition.Oriented): o lado A é lido
                        // contra o eixo quando o nó é o início da via A; o lado B, quando o nó é o fim da via B.
                        bool reverseA=node==roadA.StartId,reverseB=node==roadB.EndId;
                        int m=patch.Strips.Count;
                        for(int t=0;t<=m;t++)
                        {
                            var onA=BoundaryRef.OnRoad(roadA,RoadBoundary(patch,t,true,reverseA,bandsA.Length),bandsA.Length);
                            var onB=BoundaryRef.OnRoad(roadB,RoadBoundary(patch,t,false,reverseB,bandsB.Length),bandsB.Length);
                            var middle=BoundaryRef.OnTransition(node,t);
                            if(fromIsA){result.Link(onA,middle);result.Link(middle,onB);}
                            else{result.Link(onB,middle);result.Link(middle,onA);}
                        }
                    }
                }
            }
            return result;
        }

        private static Band[] BandsOf(IReadOnlyList<JunctionLayout.Arm> arms,PhysicalRoad road)
        {
            foreach(var arm in arms)if(arm.Road.Id==road.Id)return arm.Bands;
            return null;
        }

        // Divisa da via que corresponde à borda t da transição num dos lados. Usa a banda válida
        // mais próxima à esquerda da borda (nos Strips daquele lado); uma banda que nasce ou some
        // tem largura zero na ponta da via, e as suas duas bordas caem na mesma divisa da via.
        private static int RoadBoundary(JunctionPatch patch,int t,bool sideA,bool reverse,int bands)
        {
            int left=-1;
            for(int j=t-1;j>=0 && left<0;j--)
            {
                int index=sideA?patch.Strips[j].BandA:patch.Strips[j].BandB;
                if(index>=0)left=index;
            }
            if(reverse)return left>=0?left:bands;
            return left>=0?left+1:0;
        }
    }
}
