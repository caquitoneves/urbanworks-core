using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Contrato de resolução da sinalização (M2 da especificação USA P0, §4.2 e §4.5).
    // Neutro: não conhece pacote, cor legal nem norma. É derivado e nunca persistido.

    public enum MarkingState { Drawn, PendingData, Disabled, NotApplicable, Unsupported }

    // Identidade contextual de uma divisa, válida entre reconstruções da mesma topologia.
    // Numa via: ordinal 0…n no referencial canônico (olhando do nó de menor ID).
    // Numa transição: ordinal 0…m nas bordas dos Strips, no referencial RoadA → RoadB.
    public readonly struct BoundaryRef : IEquatable<BoundaryRef>
    {
        public readonly bool Transition;
        public readonly long Owner;   // RoadId numa via; NodeId numa transição.
        public readonly int Ordinal;

        private BoundaryRef(bool transition,long owner,int ordinal){Transition=transition;Owner=owner;Ordinal=ordinal;}

        // index: posição da divisa no referencial do eixo (0 = borda esquerda, bands = borda direita).
        public static BoundaryRef OnRoad(PhysicalRoad road,int index,int bands)
        {
            if(road==null)throw new ArgumentNullException(nameof(road));
            if(index<0 || index>bands)throw new ArgumentOutOfRangeException(nameof(index));
            return new BoundaryRef(false,road.Id,road.StartId<road.EndId?index:bands-index);
        }

        public static BoundaryRef OnTransition(long node,int index)
        {
            if(index<0)throw new ArgumentOutOfRangeException(nameof(index));
            return new BoundaryRef(true,node,index);
        }

        public bool Equals(BoundaryRef other)=>Transition==other.Transition && Owner==other.Owner && Ordinal==other.Ordinal;
        public override bool Equals(object obj)=>obj is BoundaryRef other && Equals(other);
        public override int GetHashCode()=>HashCode.Combine(Transition,Owner,Ordinal);
        public override string ToString()=>(Transition?"transição ":"via ")+Owner+"#"+Ordinal;
    }

    // Base comum de todo resultado que o cliente consome (M3.5). Só alvo, referência da regra
    // e traços a desenhar; o significado fica nos tipos concretos, que o cliente distingue:
    // ResolvedMarking (semântico, cinco estados) e o resultado de compatibilidade do esquema 1,
    // definido no adaptador legado da Application.
    public abstract class MarkingResult
    {
        public BoundaryRef Target {get;}
        public string RuleRef {get;}
        // Traços a desenhar, ou null quando o resultado não desenha.
        public abstract StrokeGroup Group {get;}
        protected MarkingResult(BoundaryRef target,string ruleRef){Target=target;RuleRef=ruleRef;}
    }

    // Resultado semântico para um alvo e uma função. As fábricas impõem os invariantes da §4.5;
    // não existe construção que os viole. Todo resultado semântico tem função, inclusive Drawn.
    public sealed class ResolvedMarking : MarkingResult
    {
        public string Role {get;}
        public MarkingState State {get;}
        private readonly StrokeGroup group;
        public override StrokeGroup Group => group;
        public IReadOnlyList<string> Missing {get;}
        public string Origin {get;}
        public string Capability {get;}

        private ResolvedMarking(BoundaryRef target,string role,MarkingState state,StrokeGroup group,
            IReadOnlyList<string> missing,string origin,string ruleRef,string capability):base(target,ruleRef)
        {
            Role=role;State=state;this.group=group;Missing=missing??Array.Empty<string>();
            Origin=origin;Capability=capability;
        }

        private static string Required(string value,string name)=>
            string.IsNullOrWhiteSpace(value)?throw new ArgumentException(name+" obrigatório.",name):value;

        // M3.5: função obrigatória. Desenho sem função só existe como resultado de compatibilidade
        // do esquema 1, que é outro tipo e não pode ser criado por aqui.
        public static ResolvedMarking Drawn(BoundaryRef target,StrokeGroup group,string ruleRef,string role,string origin=null)=>
            new ResolvedMarking(target,Required(role,nameof(role)),MarkingState.Drawn,group??throw new ArgumentNullException(nameof(group)),
                null,origin,Required(ruleRef,nameof(ruleRef)),null);

        public static ResolvedMarking PendingData(BoundaryRef target,IEnumerable<string> missing,string ruleRef,string role,string origin=null)
        {
            var items=new List<string>(missing??throw new ArgumentNullException(nameof(missing)));
            if(items.Count==0)throw new ArgumentException("PendingData exige ao menos um item ausente.",nameof(missing));
            foreach(var item in items)
                if(item==null || !(item.StartsWith("geometry:") || item.StartsWith("fact:") || item.StartsWith("declared:")))
                    throw new ArgumentException("Item ausente sem tipo geometry:, fact: ou declared:.",nameof(missing));
            return new ResolvedMarking(target,Required(role,nameof(role)),MarkingState.PendingData,null,
                items.AsReadOnly(),origin,Required(ruleRef,nameof(ruleRef)),null);
        }

        public static ResolvedMarking Disabled(BoundaryRef target,string role,string origin)=>
            new ResolvedMarking(target,Required(role,nameof(role)),MarkingState.Disabled,null,null,Required(origin,nameof(origin)),null,null);

        public static ResolvedMarking NotApplicable(BoundaryRef target,string role,string ruleRef,string origin=null)=>
            new ResolvedMarking(target,Required(role,nameof(role)),MarkingState.NotApplicable,null,null,origin,Required(ruleRef,nameof(ruleRef)),null);

        // engine: exige RuleRef; pack: proíbe RuleRef (não há regra).
        public static ResolvedMarking Unsupported(BoundaryRef target,string role,string capability,string ruleRef=null)
        {
            Required(capability,nameof(capability));
            bool engine=capability.StartsWith("engine:"),pack=capability.StartsWith("pack:");
            if(!engine && !pack)throw new ArgumentException("Capacidade sem prefixo engine: ou pack:.",nameof(capability));
            if(engine)Required(ruleRef,nameof(ruleRef));
            if(pack && ruleRef!=null)throw new ArgumentException("pack: não tem regra associada.",nameof(ruleRef));
            return new ResolvedMarking(target,Required(role,nameof(role)),MarkingState.Unsupported,null,null,null,ruleRef,capability);
        }
    }
}
