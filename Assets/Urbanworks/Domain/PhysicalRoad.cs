using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Um eixo tem uma identidade durável e intervalos derivados. Os nós internos
    // de passagem pertencem ao eixo até que uma operação de junção os promova.
    public sealed class PhysicalRoad
    {
        public long Id { get; }
        public string ProfileId { get; }
        public Alignment Path { get; }
        public long StartId => NodeIds[0];
        public long EndId => NodeIds[NodeIds.Count-1];
        public IReadOnlyList<long> NodeIds { get; }

        public PhysicalRoad(long id,string profileId,Alignment path,IReadOnlyList<long> nodes)
        {
            if(id<=0 || string.IsNullOrWhiteSpace(profileId) || path==null ||
                nodes==null || nodes.Count!=path.Spans.Count+1)
                throw new ArgumentException("Eixo incompatível com os nós.");
            var ids=new long[nodes.Count];
            var seen=new HashSet<long>();
            for(int i=0;i<nodes.Count;i++)
            {
                if(nodes[i]<=0 || !seen.Add(nodes[i]))throw new ArgumentException("Identidade de nó inválida.");
                ids[i]=nodes[i];
            }
            Id=id; ProfileId=profileId; Path=path; NodeIds=Array.AsReadOnly(ids);
        }

        public Point Position(int index) => index==0 ? Path.Start :
            index==NodeIds.Count-1 ? Path.End : Path.At(Path.Spans[index].From);

        public double Elevation(int index) =>
            Path.HeightAt(Path.Length*((double)index/Path.Spans.Count));

        public Point Outward(long node)
        {
            if(node==StartId)return Path.TangentAt(0);
            if(node==EndId)return Path.TangentAt(1)*-1;
            throw new ArgumentException("O nó não é extremo desta via.");
        }

        public bool MoveEndpoint(long node,Point target,out Alignment path,out string error)
        {
            var a=Path.Start;
            var b=Path.End;
            if(node==StartId)a=target;
            else if(node==EndId)b=target;
            else throw new ArgumentException("O nó não é extremo desta via.");
            // Reta continua reta. Numa curva, preservar a tangente da ponta oposta.
            bool straight=(Path.Control-(Path.Start+Path.End)*.5).Length<1e-8;
            var control=straight?(a+b)*.5:Path.Control;
            return Alignment.TryCreate(a,control,b,Path.Width,Path.Grade,out path,out error);
        }
    }
}
