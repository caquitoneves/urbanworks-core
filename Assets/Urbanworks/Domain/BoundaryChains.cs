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
    //
    // M4.5e: as relações são guardadas por cadeia (Part). Toda ligação fica dentro de uma única
    // cadeia: a divisa de uma via só se liga a divisas da mesma travessia. Uma cadeia que não
    // mudou mantém a mesma Part entre gerações, e a mesma Part garante as mesmas relações.
    public sealed class BoundaryChains
    {
        internal sealed class Part
        {
            public readonly List<(BoundaryRef From,BoundaryRef To)> links=new List<(BoundaryRef,BoundaryRef)>();
            public readonly Dictionary<BoundaryRef,List<BoundaryRef>> next=new Dictionary<BoundaryRef,List<BoundaryRef>>();
            public readonly Dictionary<BoundaryRef,List<BoundaryRef>> previous=new Dictionary<BoundaryRef,List<BoundaryRef>>();
            public readonly Dictionary<long,bool> roadForward=new Dictionary<long,bool>();
            public readonly Dictionary<long,bool> transitionForward=new Dictionary<long,bool>();
            public readonly Dictionary<long,long> originRoad=new Dictionary<long,long>();
            public readonly HashSet<long> originTransition=new HashSet<long>();
            public readonly List<long> transitionNodes=new List<long>();

            public void Link(BoundaryRef from,BoundaryRef to)
            {
                links.Add((from,to));
                if(!next.TryGetValue(from,out var forward))next.Add(from,forward=new List<BoundaryRef>());
                if(!previous.TryGetValue(to,out var backward))previous.Add(to,backward=new List<BoundaryRef>());
                if(!forward.Contains(to))forward.Add(to);
                if(!backward.Contains(from))backward.Add(from);
            }
        }

        private readonly List<Part> parts=new List<Part>();
        private readonly Dictionary<long,Part> roadPart=new Dictionary<long,Part>();
        private readonly Dictionary<long,Part> nodePart=new Dictionary<long,Part>();
        private List<(BoundaryRef From,BoundaryRef To)> links;

        private Part PartOf(BoundaryRef reference)=>
            (reference.Transition?nodePart:roadPart).TryGetValue(reference.Owner,out var part)?part:null;

        internal bool Forward(BoundaryRef reference,bool fallback)=>
            ForwardEntry(PartOf(reference),reference,out bool value)?value:fallback;
        internal long Origin(BoundaryRef reference)
        {
            var part=PartOf(reference);
            if(part==null)return 0;
            return reference.Transition?(part.originTransition.Contains(reference.Owner)?reference.Owner:0):
                (part.originRoad.TryGetValue(reference.Owner,out long node)?node:0);
        }
        private static readonly BoundaryRef[] none=new BoundaryRef[0];

        // M4.5d: a divisa tem, nas duas cadeias, as mesmas relações que um traço resolvido carrega:
        // sentido canônico, origem topológica e divisas anteriores e seguintes, na mesma ordem.
        // A mesma Part nas duas gerações já garante isso (M4.5e).
        public bool SameRelations(BoundaryChains other,BoundaryRef boundary)
        {
            if(other==null)return false;
            if(ReferenceEquals(this,other))return true;
            var mine=PartOf(boundary);var theirs=other.PartOf(boundary);
            if(mine!=null && ReferenceEquals(mine,theirs))return true;
            bool a=ForwardEntry(mine,boundary,out bool x),b=ForwardEntry(theirs,boundary,out bool y);
            if(a!=b || x!=y || Origin(boundary)!=other.Origin(boundary))return false;
            return Same(Next(boundary),other.Next(boundary)) && Same(Previous(boundary),other.Previous(boundary));
        }

        private static bool ForwardEntry(Part part,BoundaryRef boundary,out bool value)
        {
            value=false;
            if(part==null)return false;
            return (boundary.Transition?part.transitionForward:part.roadForward).TryGetValue(boundary.Owner,out value);
        }

        private static bool Same(IReadOnlyList<BoundaryRef> x,IReadOnlyList<BoundaryRef> y)
        {
            if(x.Count!=y.Count)return false;
            for(int i=0;i<x.Count;i++)if(!x[i].Equals(y[i]))return false;
            return true;
        }

        // Ligações na ordem das cadeias (a mesma do cálculo do zero).
        public IReadOnlyList<(BoundaryRef From,BoundaryRef To)> Links
        {
            get
            {
                if(links!=null)return links;
                links=new List<(BoundaryRef,BoundaryRef)>();
                foreach(var part in parts)links.AddRange(part.links);
                return links;
            }
        }
        public IReadOnlyList<BoundaryRef> Next(BoundaryRef boundary)
        {
            var part=PartOf(boundary);
            return part!=null && part.next.TryGetValue(boundary,out var list)?list:(IReadOnlyList<BoundaryRef>)none;
        }
        public IReadOnlyList<BoundaryRef> Previous(BoundaryRef boundary)
        {
            var part=PartOf(boundary);
            return part!=null && part.previous.TryGetValue(boundary,out var list)?list:(IReadOnlyList<BoundaryRef>)none;
        }

        // A Part de cada cadeia é montada uma vez e guardada na própria cadeia (MarkingChains.Sequence).
        internal static BoundaryChains Build(JunctionLayout layout,IReadOnlyList<MarkingChains.Sequence> sequences)
        {
            var result=new BoundaryChains();
            if(layout==null)return result;
            foreach(var sequence in sequences)
            {
                var part=sequence.Part??=Assemble(layout,sequence.Roads,sequence.Ring);
                result.parts.Add(part);
                foreach(var (road,_) in sequence.Roads)result.roadPart[road.Id]=part;
                foreach(var node in part.transitionNodes)result.nodePart[node]=part;
            }
            return result;
        }

        private static Part Assemble(JunctionLayout layout,List<(PhysicalRoad road,bool forward)> roads,bool ring)
        {
            var result=new Part();
            int count=roads.Count;
            foreach(var (road,forward) in roads)result.roadForward.Add(road.Id,forward);
            if(ring)
            {
                var (outgoing,forward)=roads[0];
                long origin=forward?outgoing.StartId:outgoing.EndId;
                if(layout.ArmsAt(origin)[0].Patch?.IsTransition==true)
                {
                    result.originTransition.Add(origin);
                    if(!result.transitionNodes.Contains(origin))result.transitionNodes.Add(origin);
                }
                else result.originRoad.Add(outgoing.Id,origin);
            }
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
                    result.transitionForward.Add(node,fromIsA);
                    if(!result.transitionNodes.Contains(node))result.transitionNodes.Add(node);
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
