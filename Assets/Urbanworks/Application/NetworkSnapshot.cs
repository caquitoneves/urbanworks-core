using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        private const int Magic=0x31525755; // UWR1, little endian
        private const int ArcMagic=0x34525755; // UWR4
        private const int FreeMagic=0x33525755; // UWR3
        private const int RingMagic=0x32525755; // UWR2
        public const int MaxFileBytes=64*1024*1024;
        private const int ChecksumBytes=32;

        // Apenas estado confirmado. Amostras, materiais e pilhas de edição
        // ficam fora do arquivo. Um leitor novo reconstrói o índice de pontas.
        public byte[] Save()
        {
            using var stream=new MemoryStream();
            using var w=new BinaryWriter(stream,Encoding.UTF8,true);
            bool arcs=false;
            foreach(var r in Layout.Rings.Values)if(r.Mask!=255)arcs=true;
            bool free=arcs || Layout.Isolated.Count>0;
            w.Write(arcs?ArcMagic:free?FreeMagic:Layout.Rings.Count==0?Magic:RingMagic);
            w.Write(nextRoad);w.Write(nextNode);w.Write(roads.Count);
            void WritePoint(Point p){w.Write(p.X);w.Write(p.Z);}
            foreach(var road in roads)
            {
                var path=road.Path;
                w.Write(road.Id);
                w.Write(road.ProfileId);
                w.Write(path.Width);
                WritePoint(path.Start);WritePoint(path.Control);WritePoint(path.End);
                w.Write(path.Grade.StartHeight);w.Write(path.Grade.EndHeight);
                w.Write(path.Grade.StartSlope);w.Write(path.Grade.EndSlope);
                w.Write(road.NodeIds.Count);
                foreach(long id in road.NodeIds)w.Write(id);
                if(stream.Length>MaxFileBytes-ChecksumBytes)throw new InvalidDataException("Rede muito grande.");
            }
            if(Layout.Rings.Count!=0)
            {
                w.Write(Layout.Rings.Count);
                foreach(long node in new SortedSet<long>(Layout.Rings.Keys))
                {
                    var ring=Layout.CircleAt(node);
                    w.Write(node);w.Write(ring.Radius);w.Write(ring.Lanes);w.Write(ring.LaneWidth);
                    if(free)WritePoint(ring.Center.Value);
                    if(arcs)w.Write(ring.Mask);
                }
                if(stream.Length>MaxFileBytes-ChecksumBytes)throw new InvalidDataException("Rede muito grande.");
            }
            w.Flush();
            using var sha=SHA256.Create();
            var checksum=sha.ComputeHash(stream.GetBuffer(),0,(int)stream.Length);
            w.Write(checksum);w.Flush();
            return stream.ToArray();
        }

        public static Sketchbook Open(byte[] bytes,IReadOnlyDictionary<string,Band[]> catalog=null,CrosswalkProfile crossings=null)
        {
            if(bytes==null || bytes.Length<24+ChecksumBytes || bytes.Length>MaxFileBytes)
                throw new InvalidDataException("Tamanho de arquivo inválido.");
            int size=bytes.Length-ChecksumBytes;
            using var sha=SHA256.Create();
            byte[] digest=sha.ComputeHash(bytes,0,size);
            for(int i=0;i<digest.Length;i++)
                if(bytes[size+i]!=digest[i])throw new InvalidDataException("Arquivo incompleto ou alterado.");
            using var stream=new MemoryStream(bytes,0,size,false);
            using var r=new BinaryReader(stream,new UTF8Encoding(false,true));
            int format=r.ReadInt32();
            if(format!=Magic && format!=RingMagic && format!=FreeMagic && format!=ArcMagic)throw new InvalidDataException("Versão de rede desconhecida.");
            var city=new Sketchbook(catalog,crossings) { nextRoad=r.ReadInt64(),nextNode=r.ReadInt64() };
            int count=r.ReadInt32();
            if(count<0 || count>size/100 || city.nextRoad<=0 || city.nextNode<=0 ||
                city.nextRoad==long.MaxValue || city.nextNode>long.MaxValue-8193)
                throw new InvalidDataException("Contadores inválidos.");
            var interior=new HashSet<long>();
            var positions=new Dictionary<(double,double,double),long>();
            Point ReadPoint()=>new Point(r.ReadDouble(),r.ReadDouble());
            for(int i=0;i<count;i++)
            {
                long roadId=r.ReadInt64();
                string profile=r.ReadString();
                double width=r.ReadDouble();
                Point a=ReadPoint(),control=ReadPoint(),b=ReadPoint();
                var grade=new VerticalProfile(r.ReadDouble(),r.ReadDouble(),r.ReadDouble(),r.ReadDouble());
                if(!Alignment.TryCreate(a,control,b,width,grade,out var path,out string reason))
                    throw new InvalidDataException(reason);
                int n=r.ReadInt32();
                if(n!=path.Spans.Count+1 || city.slots.ContainsKey(roadId) || roadId>=city.nextRoad)
                    throw new InvalidDataException("Identidade ou divisão incompatível.");
                long[] ids=new long[n];
                for(int k=0;k<n;k++)
                {
                    long id=ids[k]=r.ReadInt64();
                    if(id<=0 || id>=city.nextNode || interior.Contains(id))
                        throw new InvalidDataException("Nó inválido.");
                    if(k>0 && k<n-1)
                    {
                        if(city.ends.ContainsKey(id))throw new InvalidDataException("Passagem usada como ponta.");
                        interior.Add(id);
                    }
                }
                var road=new PhysicalRoad(roadId,profile,path,ids);
                void Validate(long id,Point p,double h)
                {
                    if(city.ends.TryGetValue(id,out var joint) &&
                        (joint.Point.X!=p.X || joint.Point.Z!=p.Z || joint.Height!=h))
                        throw new InvalidDataException("Posições incompatíveis para a mesma ponta.");
                    var key=(p.X,p.Z,h);
                    if(positions.TryGetValue(key,out long other) && other!=id ||
                        city.Overlap(id,road.Outward(id)))
                        throw new InvalidDataException("Ponta ou saída duplicada.");
                    positions[key]=id;
                }
                Validate(road.StartId,a,grade.StartHeight);
                Validate(road.EndId,b,grade.EndHeight);
                city.slots.Add(roadId,i);
                city.roads.Add(road);
                city.Link(road);
            }
            var rings=new Dictionary<long,Roundabout>();
            if(format==RingMagic || format==FreeMagic || format==ArcMagic)
            {
                if(size-stream.Position<4)throw new InvalidDataException("Rotatórias ausentes.");
                int n=r.ReadInt32();
                if(n<1 || size-stream.Position!=n*(format==ArcMagic?45L:format==FreeMagic?44L:28L))
                    throw new InvalidDataException("Contagem de rotatórias inválida.");
                for(int i=0;i<n;i++)
                {
                    long node=r.ReadInt64();
                    var ring=new Roundabout(r.ReadDouble(),r.ReadInt32(),r.ReadDouble());
                    if(node<=0 || node>=city.nextNode || interior.Contains(node))throw new InvalidDataException("ID de rotatória inválido.");
                    if(format==FreeMagic || format==ArcMagic)
                    {
                        var center=ReadPoint();
                        if(!center.Finite || (city.ends.TryGetValue(node,out var endpoint) && (endpoint.Point-center).Length>1e-7))
                            throw new InvalidDataException("Centro de rotatória inválido.");
                        ring=ring.Located(center);
                        if(format==ArcMagic)ring=ring.WithMask(r.ReadByte());
                    }
                    else if(!city.ends.ContainsKey(node))throw new InvalidDataException("Nó de rotatória ausente.");
                    if(!ring.Valid || !rings.TryAdd(node,ring))throw new InvalidDataException("Rotatória inválida ou duplicada.");
                }
            }
            if(stream.Position!=size)throw new InvalidDataException("Conteúdo inesperado.");
            if(!JunctionLayout.TryPlan(city.roads,out var layout,out string issue,city.profiles,null,crossings,rings))
                throw new InvalidDataException(issue);
            city.Layout=layout;
            return city;
        }
    }
}
