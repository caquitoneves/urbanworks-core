using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed partial class Sketchbook
    {
        private const uint TerritoryMagic=0x31535755; // UWS1
        private const uint NetworkSection=0x5754454E; // NETW
        private const uint TerrainSection=0x52524554; // TERR
        private const uint LotsSection=0x53544F4C;    // LOTS
        private const int TerritoryHeaderBytes=12+3*24;
        public const int MaxTerritoryFileBytes=256*1024*1024;

        public void WriteTerritory(string path)=>WriteTerritory(path,null);

        // The model checks interrupt each pre-publication step (ADR 0008 §11).
        internal void WriteTerritory(string path,Action<string,string> beforeStep)
        {
            byte[] data=SaveTerritory();
            string destination=Path.GetFullPath(path);
            string temporary=destination+"."+Guid.NewGuid().ToString("N")+".tmp";
            bool created=false;
            try
            {
                beforeStep?.Invoke("create",temporary);
                using(var file=new FileStream(temporary,FileMode.CreateNew,FileAccess.Write,FileShare.None))
                {
                    created=true;
                    beforeStep?.Invoke("write",temporary);
                    file.Write(data,0,data.Length);
                    beforeStep?.Invoke("flush",temporary);
                    file.Flush(true);
                }
                beforeStep?.Invoke("verify",temporary);
                OpenTerritory(ReadTerritoryFile(temporary),profiles,Layout.Rules,setbacks);
                beforeStep?.Invoke("replace",temporary);
                if(File.Exists(destination))File.Replace(temporary,destination,null);
                else File.Move(temporary,destination);
            }
            finally
            {
                if(created && File.Exists(temporary))File.Delete(temporary);
            }
        }

        public static byte[] ReadTerritoryFile(string path)
        {
            using var file=new FileStream(path,FileMode.Open,FileAccess.Read,FileShare.Read|FileShare.Delete);
            if(file.Length>MaxTerritoryFileBytes)throw new InvalidDataException("Arquivo muito grande.");
            using var reader=new BinaryReader(file);
            int length=(int)file.Length;
            var bytes=reader.ReadBytes(length);
            if(bytes.Length!=length || file.ReadByte()!=-1)
                throw new InvalidDataException("O arquivo mudou durante a leitura.");
            return bytes;
        }

        public byte[] SaveTerritory()
        {
            var net=Save();
            using var stream=new MemoryStream();
            using var writer=new BinaryWriter(stream);
            writer.Write(TerritoryMagic);
            writer.Write((ushort)1);
            writer.Write((ushort)0);
            writer.Write(3u);
            ulong terrainOffset=(ulong)TerritoryHeaderBytes+(ulong)net.Length;
            WriteSection(NetworkSection,1,TerritoryHeaderBytes,(ulong)net.Length);
            WriteSection(TerrainSection,1,terrainOffset,9);
            ulong lotsOffset=terrainOffset+9;
            WriteSection(LotsSection,3,lotsOffset,0);
            writer.Write(net);
            if(!(Terrain is FlatTerrain terrain) || Math.Abs(terrain.Height)>10000)
                throw new InvalidDataException("TERR: terreno fora do formato plano.");
            writer.Write((byte)1);
            writer.Write(terrain.Height+0.0);
            WriteLots(writer);
            long end=stream.Position;
            stream.Position=TerritoryHeaderBytes-8;
            writer.Write((ulong)end-lotsOffset);
            writer.Flush();
            stream.Position=end;
            using var sha=SHA256.Create();
            writer.Write(sha.ComputeHash(stream.GetBuffer(),0,(int)end));
            writer.Flush();
            return stream.ToArray();

            void WriteSection(uint id,uint version,ulong offset,ulong length)
            {
                writer.Write(id);writer.Write(version);writer.Write(offset);writer.Write(length);
            }
        }

        public static Sketchbook OpenTerritory(byte[] bytes,IReadOnlyDictionary<string,Band[]> catalog=null,
            CrosswalkProfile crossings=null,SetbackRules? setbackRules=null)
        {
            if(bytes==null || bytes.Length<4 || bytes.Length>MaxTerritoryFileBytes)
                throw new InvalidDataException("Tamanho de arquivo territorial inválido.");
            using var stream=new MemoryStream(bytes,false);
            using var reader=new BinaryReader(stream);
            if(reader.ReadUInt32()!=TerritoryMagic)return OpenNetworkPayload(bytes,catalog,crossings,setbackRules);
            if(bytes.Length<TerritoryHeaderBytes+56+9+12+ChecksumBytes)
                throw new InvalidDataException("UWS1 truncado.");
            int payloadEnd=bytes.Length-ChecksumBytes;
            using var sha=SHA256.Create();
            byte[] digest=sha.ComputeHash(bytes,0,payloadEnd);
            for(int i=0;i<digest.Length;i++)
                if(digest[i]!=bytes[payloadEnd+i])throw new InvalidDataException("Hash UWS1 divergente.");
            if(reader.ReadUInt16()!=1 || reader.ReadUInt16()!=0 || reader.ReadUInt32()!=3)
                throw new InvalidDataException("Cabeçalho ou versão UWS1 inválida.");

            ulong expected=TerritoryHeaderBytes;
            var net=ReadSection(NetworkSection,1,"NETW");
            var ground=ReadSection(TerrainSection,1,"TERR");
            var lots=ReadSection(LotsSection,3,"LOTS",compatibleVersion:2);
            if(expected!=(ulong)payloadEnd || net.Length<56 || net.Length>MaxFileBytes ||
                ground.Length!=9 || lots.Length<12)
                throw new InvalidDataException("Tamanho de seção UWS1 inválido.");

            var network=new byte[net.Length];
            Buffer.BlockCopy(bytes,net.Offset,network,0,network.Length);
            var city=OpenNetworkPayload(network,catalog,crossings,setbackRules);
            stream.Position=ground.Offset;
            if(reader.ReadByte()!=1)throw new InvalidDataException("TERR: tipo de terreno desconhecido.");
            double height=reader.ReadDouble();
            if(!CanonicalNumber(height) || Math.Abs(height)>10000)
                throw new InvalidDataException("TERR: altura fora do formato plano.");
            city.Terrain=height==0?FlatTerrain.Zero:new FlatTerrain(height);
            using var lotStream=new MemoryStream(bytes,lots.Offset,lots.Length,false);
            using var lotReader=new BinaryReader(lotStream);
            city.ReadLots(lotReader,lots.Version);
            return city;

            (int Offset,int Length,uint Version) ReadSection(uint id,uint version,string name,uint? compatibleVersion=null)
            {
                if(reader.ReadUInt32()!=id)
                    throw new InvalidDataException($"UWS1: esperada seção {name} na ordem canônica.");
                uint found=reader.ReadUInt32();
                if(found!=version && found!=compatibleVersion)
                    throw new InvalidDataException($"{name}: versão {found} não suportada; esperada versão {version}.");
                ulong offset=reader.ReadUInt64(), length=reader.ReadUInt64(), limit=(ulong)payloadEnd;
                if(offset!=expected || offset>limit || length>limit-offset)
                    throw new InvalidDataException($"{name}: deslocamento ou tamanho inválido.");
                expected=offset+length;
                return ((int)offset,(int)length,found);
            }
        }

        private static bool CanonicalNumber(double value)=>Point.IsFinite(value) &&
            BitConverter.DoubleToInt64Bits(value)!=long.MinValue;

        private void WriteLots(BinaryWriter writer)
        {
            if(Lots.NextLotId<1 || Lots.NextLotId==long.MaxValue || Lots.Count>1000000)
                throw new InvalidDataException("LOTS: contador ou quantidade de lotes inválida.");
            writer.Write(Lots.NextLotId);
            writer.Write((uint)Lots.Count);
            foreach(var lot in Lots.All)
            {
                var boundary=lot.Boundary;
                var frontages=Lots.Assessment(lot.Id).Frontages;
                if(lot.Id>=Lots.NextLotId || boundary.Count>4096 || frontages.Count>64*boundary.Count)
                    throw new InvalidDataException("LOTS: lote fora dos limites estruturais.");
                EnsureCapacity(16L+16L*boundary.Count);
                writer.Write(lot.Id);
                writer.Write((uint)boundary.Count);
                foreach(var point in boundary.Vertices){writer.Write(point.X);writer.Write(point.Z);}
                writer.Write((uint)frontages.Count);
                foreach(var frontage in frontages)
                {
                    EnsureCapacity(32L+25L*frontage.Lineage.Count);
                    var reference=frontage.Reference;
                    writer.Write((uint)reference.EdgeIndex);
                    writer.Write(reference.Start);writer.Write(reference.End);writer.Write(reference.RoadId);
                    writer.Write((uint)frontage.Lineage.Count);
                    foreach(var span in frontage.Lineage)
                    {
                        writer.Write(span.Start);writer.Write(span.End);writer.Write(span.RoadId);
                        writer.Write((byte)(span.Ambiguous?1:0));
                    }
                }
                var definition=lot.Definition;
                bool configured=definition.Lifecycle!=LotLifecycle.Unassigned;
                EnsureCapacity(configured?23:1);
                writer.Write((byte)definition.Lifecycle);
                if(configured)
                {
                    writer.Write((uint)definition.Type);
                    writer.Write((byte)definition.Use);
                    writer.Write(definition.MaxHeight);
                    writer.Write(definition.MaxCoverage);
                    writer.Write((byte)definition.Parking);
                }
            }

            void EnsureCapacity(long next)
            {
                if(writer.BaseStream.Position+next>MaxTerritoryFileBytes-ChecksumBytes)
                    throw new InvalidDataException("UWS1 excede o tamanho máximo.");
            }
        }

        private void ReadLots(BinaryReader reader,uint version)
        {
            long next=reader.ReadInt64();
            uint count=reader.ReadUInt32();
            if(next<1 || next==long.MaxValue || count>1000000)
                throw new InvalidDataException("LOTS: contador ou quantidade de lotes inválida.");
            RequireBytes(64L*count);
            long previousId=0;
            var records=new List<(Lot Lot,IReadOnlyList<AssessedFrontage> Frontages)>();
            for(uint i=0;i<count;i++)
            {
                RequireBytes(16);
                long id=reader.ReadInt64();
                uint vertexCount=reader.ReadUInt32();
                if(id<=previousId || id>=next || vertexCount<3 || vertexCount>4096)
                    throw new InvalidDataException("LOTS: ordem, identidade ou contorno de lote inválido.");
                previousId=id;
                RequireBytes(16L*vertexCount+4);
                var vertices=new Point[(int)vertexCount];
                for(int v=0;v<vertices.Length;v++)
                {
                    double x=reader.ReadDouble(),z=reader.ReadDouble();
                    if(!CanonicalNumber(x) || !CanonicalNumber(z))
                        throw new InvalidDataException($"LOTS: coordenada não canônica no lote {id}.");
                    vertices[v]=new Point(x,z);
                }
                if(!LotPolygon.TryCreate(vertices,out var boundary,out var fault,out _))
                    throw new InvalidDataException($"LOTS: contorno inválido no lote {id} ({fault}).");
                var canonical=boundary.Vertices;
                for(int v=0;v<vertices.Length;v++)
                    if(vertices[v].X!=canonical[v].X || vertices[v].Z!=canonical[v].Z)
                        throw new InvalidDataException($"LOTS: contorno fora da ordem canônica, lote {id}.");

                uint frontageCount=reader.ReadUInt32();
                if(frontageCount>vertexCount*64)throw new InvalidDataException("LOTS: frentes demais.");
                RequireBytes(57L*frontageCount);
                var frontages=new List<AssessedFrontage>((int)frontageCount);
                uint lastEdge=0;
                double lastEnd=0;
                int onEdge=0;
                for(uint j=0;j<frontageCount;j++)
                {
                    RequireBytes(32);
                    uint edge=reader.ReadUInt32();
                    double start=reader.ReadDouble(),end=reader.ReadDouble();
                    long road=ReadRoadId(id);
                    uint bindingCount=reader.ReadUInt32();
                    onEdge=edge==lastEdge?onEdge+1:1;
                    if(edge>=vertexCount || !CanonicalNumber(start) || !CanonicalNumber(end) ||
                        start<0 || end<=start || end>boundary.EdgeLength((int)edge) || bindingCount==0 ||
                        edge<lastEdge || edge==lastEdge && start<lastEnd || onEdge>64)
                        throw new InvalidDataException($"LOTS: frente fora da forma canônica, lote {id}.");
                    lastEdge=edge;lastEnd=end;
                    RequireBytes(25L*bindingCount);
                    var spans=new List<FrontageSupport>();
                    for(uint k=0;k<bindingCount;k++)
                    {
                        double a=reader.ReadDouble(),b=reader.ReadDouble();
                        long support=ReadRoadId(id);
                        byte kind=reader.ReadByte();
                        if(!CanonicalNumber(a) || !CanonicalNumber(b) || kind>1)
                            throw new InvalidDataException($"LOTS: vínculo fora da forma canônica, lote {id}.");
                        spans.Add(new FrontageSupport(a,b,support,ambiguous:kind==1));
                    }
                    if(!FrontageBindings.IsCanonical(spans,start,end))
                        throw new InvalidDataException($"LOTS: vínculo ou partição fora da forma canônica, lote {id}.");
                    frontages.Add(new AssessedFrontage(new LotFrontage((int)edge,start,end,road),
                        spans.AsReadOnly(),Array.Empty<FrontageSupport>()));
                }
                var definition=version==3?ReadDefinition(id):default;
                records.Add((new Lot(id,boundary,definition),frontages.AsReadOnly()));
            }
            if(reader.BaseStream.Position!=reader.BaseStream.Length)
                throw new InvalidDataException("LOTS: bytes excedentes.");

            var evaluator=new LotRevalidator(new LotNetworkGeometry(roads,Layout),setbacks);
            var conflicts=new List<string>();
            foreach(var record in records)
            {
                var assessment=evaluator.Evaluate(record.Lot,record.Frontages,preserveReferences:true);
                if(assessment.State==LotAssessmentState.Invalid)
                {
                    var p=assessment.IntrusionLocation.GetValueOrDefault();
                    conflicts.Add(string.Format(CultureInfo.InvariantCulture,
                        "lote {0}: invasão de {1:R} m² em ({2:R}, {3:R})",record.Lot.Id,assessment.IntrusionArea,p.X,p.Z));
                }
                else Lots.Restore(record.Lot,assessment);
            }
            if(conflicts.Count>0)throw new InvalidDataException("Território recusado: "+string.Join(" | ",conflicts));
            Lots.NextLotId=next;

            long ReadRoadId(long lotId)
            {
                long road=reader.ReadInt64();
                if(road<1 || road>=nextRoad)
                    throw new InvalidDataException($"LOTS: roadId {road} fora do espaço válido, lote {lotId}.");
                return road;
            }

            void RequireBytes(long length)
            {
                if(length>reader.BaseStream.Length-reader.BaseStream.Position)
                    throw new InvalidDataException("LOTS: contagem excede o tamanho da seção.");
            }

            LotDefinition ReadDefinition(long id)
            {
                RequireBytes(1);
                var state=(LotLifecycle)reader.ReadByte();
                if(state==LotLifecycle.Unassigned)return default;
                RequireBytes(22);
                var type=(LotType)reader.ReadUInt32();
                var use=(LotUse)reader.ReadByte();
                double height=reader.ReadDouble(),coverage=reader.ReadDouble();
                var parking=(LotParking)reader.ReadByte();
                if(!CanonicalNumber(height) || !CanonicalNumber(coverage) ||
                    !LotDefinition.TryCreate(type,state,height,coverage,parking,out var definition) || definition.Use!=use)
                    throw new InvalidDataException($"LOTS: invalid lot definition for lot {id}.");
                return definition;
            }
        }
    }
}
