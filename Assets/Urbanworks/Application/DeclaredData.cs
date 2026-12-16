using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Identidade física de um fluxo: a via e o nó para onde ele vai (espec. §4.2).
    // Montada no contexto da rede (Application); não muda com a inversão do eixo.
    public readonly struct FlowKey : IEquatable<FlowKey>
    {
        public readonly long Road, Destination;
        public FlowKey(long road,long destination){Road=road;Destination=destination;}

        // flow: sentido lido num referencial; reverse: o referencial é o oposto do eixo da via.
        public static FlowKey Of(PhysicalRoad road,FlowSide flow,bool reverse=false)
        {
            if(road==null)throw new ArgumentNullException(nameof(road));
            if(flow==FlowSide.None)throw new ArgumentException("Banda sem fluxo não tem FlowKey.",nameof(flow));
            return new FlowKey(road.Id,(flow==FlowSide.Forward)!=reverse?road.EndId:road.StartId);
        }

        public bool Equals(FlowKey other)=>Road==other.Road && Destination==other.Destination;
        public override bool Equals(object obj)=>obj is FlowKey other && Equals(other);
        public override int GetHashCode()=>HashCode.Combine(Road,Destination);
        public override string ToString()=>Road+"→"+Destination;
    }

    // Dados que o produto não deduz (espec. §4.4; proposta do M3, §10). Só em memória,
    // fornecidos por cenários; nunca persistidos. Toda entrada exige origem.
    public sealed class DeclaredData
    {
        private static readonly Dictionary<string,string[]> allowed=new Dictionary<string,string[]>
        {
            {"passing",new[]{"permitted","prohibited"}},
            {"lane-operation",new[]{"addition","reduction","drop"}},
            {"stop-control",new[]{"stop","none"}},
        };
        private readonly Dictionary<(FlowKey,string),(string value,string origin)> flows=new Dictionary<(FlowKey,string),(string,string)>();
        private readonly Dictionary<(BoundaryRef,string),string> disabled=new Dictionary<(BoundaryRef,string),string>();

        private static string Origin(string origin)=>
            string.IsNullOrWhiteSpace(origin)?throw new ArgumentException("Dado declarado exige origem.",nameof(origin)):origin;

        public DeclaredData Declare(FlowKey flow,string name,string value,string origin)
        {
            if(name==null || !allowed.TryGetValue(name,out var values))throw new ArgumentException("Dado declarado desconhecido: "+name,nameof(name));
            if(Array.IndexOf(values,value)<0)throw new ArgumentException($"Valor inválido para {name}: {value}",nameof(value));
            flows[(flow,name)]=(value,Origin(origin));
            return this;
        }

        public DeclaredData Disable(BoundaryRef target,string role,string origin)
        {
            if(string.IsNullOrWhiteSpace(role))throw new ArgumentException("Função obrigatória.",nameof(role));
            disabled[(target,role)]=Origin(origin);
            return this;
        }

        public bool TryGet(FlowKey flow,string name,out string value,out string origin)
        {
            value=origin=null;
            if(!flows.TryGetValue((flow,name),out var entry))return false;
            value=entry.value;origin=entry.origin;return true;
        }

        public bool TryGetDisabled(BoundaryRef target,string role,out string origin)=>disabled.TryGetValue((target,role),out origin);
    }
}
