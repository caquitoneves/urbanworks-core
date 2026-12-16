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
        // Uma cadeia na ordem e no sentido canônicos (M4.1), com os nós que percorre e a lista de
        // braços de cada um no layout em que foi montada (M4.5e).
        internal sealed class Sequence
        {
            public List<(PhysicalRoad road,bool forward)> Roads;
            public bool Ring;
            public long MinId;
            public double[] Offsets;
            public long[] Nodes;
            public IReadOnlyList<JunctionLayout.Arm>[] Arms;
            public BoundaryChains.Part Part;

            // O layout só conserva a lista de braços de um nó que não mudou (mesmas vias, mesmos
            // recortes e a mesma peça). Todos os nós iguais: a montagem do zero chegaria à mesma
            // cadeia, com a mesma origem, o mesmo sentido e as mesmas relações.
            public bool Valid(JunctionLayout layout)
            {
                for(int i=0;i<Nodes.Length;i++)
                    if(!ReferenceEquals(layout.ArmsAt(Nodes[i]),Arms[i]))return false;
                return true;
            }
        }

        private readonly Dictionary<long,(double offset,bool forward)> map=new Dictionary<long,(double,bool)>();
        private readonly List<Sequence> sequences=new List<Sequence>();
        private JunctionLayout layout;
        private BoundaryChains boundaries;

        // Cadeias de divisa (M4.1): derivadas sob demanda, sem custo para quem não as usa.
        public BoundaryChains Boundaries => boundaries ??= BoundaryChains.Build(layout,sequences);

        public int Count {get;private set;}
        // M4.5e: cadeias herdadas da geração anterior e cadeias montadas nesta.
        public int ReusedSequences {get;private set;}
        public int BuiltSequences {get;private set;}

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

        public static MarkingChains Build(JunctionLayout layout)=>Build(layout,null);

        // previous: geração anterior. As cadeias cujos nós mantêm a mesma lista de braços são
        // herdadas inteiras (com as relações de divisa já montadas); as demais são montadas do zero.
        public static MarkingChains Build(JunctionLayout layout,MarkingChains previous)
        {
            var result=new MarkingChains{layout=layout};
            var done=new HashSet<long>();
            if(previous!=null)
                foreach(var sequence in previous.sequences)
                {
                    if(!sequence.Valid(layout))continue;
                    result.sequences.Add(sequence);
                    foreach(var (road,_) in sequence.Roads)done.Add(road.Id);
                    result.ReusedSequences++;
                }
            var roads=new SortedDictionary<long,PhysicalRoad>();
            foreach(var arms in layout.Groups)
                foreach(var arm in arms)if(!done.Contains(arm.Road.Id))roads[arm.Road.Id]=arm.Road;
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
                        var previousRoad=Other(at,first);
                        if(previousRoad==null || members.Contains(previousRoad.Id))break;
                        bool forward=previousRoad.EndId==at;
                        chain.Insert(0,(previousRoad,forward));members.Add(previousRoad.Id);
                        at=forward?previousRoad.StartId:previousRoad.EndId;first=previousRoad;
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
                var sequence=new Sequence{Roads=chain,Ring=ring,MinId=long.MaxValue,Offsets=new double[chain.Count]};
                var nodes=new List<long>();
                double offset=0;
                for(int i=0;i<chain.Count;i++)
                {
                    var road=chain[i].road;
                    sequence.Offsets[i]=offset;
                    offset+=road.Path.Length;
                    done.Add(road.Id);
                    if(road.Id<sequence.MinId)sequence.MinId=road.Id;
                    if(!nodes.Contains(road.StartId))nodes.Add(road.StartId);
                    if(!nodes.Contains(road.EndId))nodes.Add(road.EndId);
                }
                sequence.Nodes=nodes.ToArray();
                sequence.Arms=new IReadOnlyList<JunctionLayout.Arm>[sequence.Nodes.Length];
                for(int i=0;i<sequence.Nodes.Length;i++)sequence.Arms[i]=layout.ArmsAt(sequence.Nodes[i]);
                result.sequences.Add(sequence);
                result.BuiltSequences++;
            }
            // Ordem do cálculo do zero: cadeias pela menor via.
            if(result.ReusedSequences>0)result.sequences.Sort((a,b)=>a.MinId.CompareTo(b.MinId));
            foreach(var sequence in result.sequences)
                for(int i=0;i<sequence.Roads.Count;i++)
                    result.map[sequence.Roads[i].road.Id]=(sequence.Offsets[i],sequence.Roads[i].forward);
            result.Count=result.sequences.Count;
            return result;
        }
    }
}
