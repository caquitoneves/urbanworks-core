using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Coordenada longitudinal contínua para a sinalização (U04.3a). Uma cadeia atravessa
    // nós em linha (continuidade direta) e transições de perfil, e para em junções,
    // esquinas em L, rotatórias e pontas livres. A origem é a ponta da cadeia com o menor
    // ID de nó, de modo que a fase do tracejado não reinicia em divisões ou transições e
    // não depende do sentido em que cada via foi desenhada. Dado derivado, nunca persistido.
    public sealed class MarkingChains
    {
        private readonly Dictionary<long,(double offset,bool forward)> map=new Dictionary<long,(double,bool)>();
        // Cadeias na ordem e no sentido canônicos (M4.1), guardadas para as cadeias de divisa.
        private readonly List<(List<(PhysicalRoad road,bool forward)> roads,bool ring)> sequences=new List<(List<(PhysicalRoad,bool)>,bool)>();
        private JunctionLayout layout;
        private BoundaryChains boundaries;

        // Cadeias de divisa (M4.1): derivadas sob demanda, sem custo para quem não as usa.
        public BoundaryChains Boundaries => boundaries ??= BoundaryChains.Build(layout,sequences);

        public int Count {get;private set;}

        public double Coordinate(PhysicalRoad road,double station)
        {
            if(!map.TryGetValue(road.Id,out var c))return station;
            return c.offset+(c.forward?station:road.Path.Length-station);
        }

        // Assinatura usada pelo cliente para saber quando uma malha precisa ser refeita.
        public (double offset,bool forward) Phase(long road)=>map.TryGetValue(road,out var c)?c:(0,true);

        private static bool Continues(JunctionLayout layout,long node)
        {
            var arms=layout.ArmsAt(node);
            if(arms==null || arms.Count!=2)return false;
            var patch=arms[0].Patch;
            return patch==null || patch.IsTransition;
        }

        public static MarkingChains Build(JunctionLayout layout)
        {
            var roads=new SortedDictionary<long,PhysicalRoad>();
            foreach(var arms in layout.Groups)
                foreach(var arm in arms)roads[arm.Road.Id]=arm.Road;
            var result=new MarkingChains{layout=layout};
            var done=new HashSet<long>();
            foreach(var seed in roads.Values)
            {
                if(done.Contains(seed.Id))continue;
                var chain=new List<(PhysicalRoad road,bool forward)>{(seed,true)};
                var members=new HashSet<long>{seed.Id};
                bool ring=false;
                PhysicalRoad Other(long node,PhysicalRoad current)
                {
                    foreach(var arm in layout.ArmsAt(node))if(arm.Road.Id!=current.Id)return arm.Road;
                    return null;
                }
                // Para a frente a partir do fim da semente.
                long at=seed.EndId;var last=seed;
                while(Continues(layout,at))
                {
                    var next=Other(at,last);
                    if(next==null)break;
                    if(members.Contains(next.Id)){ring=true;break;}
                    bool forward=next.StartId==at;
                    chain.Add((next,forward));members.Add(next.Id);
                    at=forward?next.EndId:next.StartId;last=next;
                }
                if(!ring)
                {
                    at=seed.StartId;var first=seed;
                    while(Continues(layout,at))
                    {
                        var previous=Other(at,first);
                        if(previous==null || members.Contains(previous.Id))break;
                        bool forward=previous.EndId==at;
                        chain.Insert(0,(previous,forward));members.Add(previous.Id);
                        at=forward?previous.StartId:previous.EndId;first=previous;
                    }
                }
                long Head(int i)=>chain[i].forward?chain[i].road.StartId:chain[i].road.EndId;
                long Tail(int i)=>chain[i].forward?chain[i].road.EndId:chain[i].road.StartId;
                if(ring)
                {
                    // Anel: começa no nó de menor ID.
                    int best=0;
                    for(int i=1;i<chain.Count;i++)if(Head(i)<Head(best))best=i;
                    var rotated=new List<(PhysicalRoad,bool)>();
                    for(int i=0;i<chain.Count;i++)rotated.Add(chain[(best+i)%chain.Count]);
                    chain=rotated;
                    // Sentido canônico (M4.1, proposta do M4 §4.4): a partir da origem, seguir pela via
                    // cuja outra ponta tem o menor ID de nó; empate (duas vias entre os mesmos nós):
                    // a via de menor ID. Independe da orientação de qualquer via.
                    int final=chain.Count-1;
                    long ahead=Tail(0),behind=Head(final); // outra ponta da via que sai e da via que chega à origem
                    bool flip=behind<ahead || (behind==ahead && chain[final].road.Id<chain[0].road.Id);
                    if(flip)
                    {
                        chain.Reverse();
                        for(int i=0;i<chain.Count;i++)chain[i]=(chain[i].road,!chain[i].forward);
                    }
                }
                else if(Tail(chain.Count-1)<Head(0))
                {
                    chain.Reverse();
                    for(int i=0;i<chain.Count;i++)chain[i]=(chain[i].road,!chain[i].forward);
                }
                result.sequences.Add((chain,ring));
                double offset=0;
                foreach(var (road,forward) in chain)
                {
                    result.map[road.Id]=(offset,forward);
                    offset+=road.Path.Length;
                    done.Add(road.Id);
                }
                result.Count++;
            }
            return result;
        }
    }
}
