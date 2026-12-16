using System;
using System.Collections.Generic;

namespace Urbanworks.Domain
{
    // Fatos neutros de uma divisa (M3.1 da proposta do M3; espec. USA P0 §4.3).
    // Só descreve a geometria e a composição da seção: não conhece funções de
    // sinalização, regras, cores, ancoragem nem pacotes. Derivado, nunca persistido.

    // Relação entre os fluxos das duas bandas vizinhas.
    public enum BoundaryFlow { Unspecified, Same, Opposed }

    // Sentido de uma banda no referencial em que a divisa é lida.
    public enum FlowSide { None, Forward, Backward }

    // De que lado do fluxo da banda a divisa fica, olhando no sentido desse fluxo.
    // É físico: não muda quando o referencial é invertido.
    public enum FlowEdge { None, Left, Right }

    public enum FactState { Unknown, Known, Declared }

    // Fato de três estados. Desconhecido nunca vale zero, falso nem vazio:
    // ler Value de um fato desconhecido é erro.
    public readonly struct Fact<T>
    {
        public readonly FactState State;
        private readonly T value;
        public readonly string Origin;
        private Fact(FactState state,T value,string origin){State=state;this.value=value;Origin=origin;}

        public static Fact<T> Unknown => default;
        public static Fact<T> Known(T value)=>new Fact<T>(FactState.Known,value,null);
        public static Fact<T> Declared(T value,string origin)=>
            new Fact<T>(FactState.Declared,value,string.IsNullOrWhiteSpace(origin)?throw new ArgumentException("Fato declarado exige origem.",nameof(origin)):origin);

        public bool HasValue => State!=FactState.Unknown;
        public T Value => HasValue?value:throw new InvalidOperationException("Fato desconhecido não tem valor.");
    }

    // Uma das bandas vizinhas da divisa. Present=false na borda externa da seção.
    public readonly struct BandSide
    {
        public readonly bool Present;
        public readonly string Kind;
        public readonly double Width;
        public readonly FlowSide Flow;
        public readonly FlowEdge Edge;

        internal BandSide(Band band,bool reverse,bool boundaryOnRightOfBand)
        {
            Present=true;Kind=band.kind;Width=band.width;
            Flow=band.direction=="Forward"?(reverse?FlowSide.Backward:FlowSide.Forward)
                :band.direction=="Backward"?(reverse?FlowSide.Forward:FlowSide.Backward):FlowSide.None;
            // Quem anda no sentido do referencial tem a direita do referencial à direita;
            // quem anda no sentido oposto a tem à esquerda.
            Edge=Flow==FlowSide.None?FlowEdge.None
                :(Flow==FlowSide.Forward)==boundaryOnRightOfBand?FlowEdge.Right:FlowEdge.Left;
        }
    }

    public sealed class BoundaryFacts
    {
        // Informações que o produto ainda não representa (espec. §4.3, terceira categoria).
        // Consultá-las devolve sempre Unknown; dados declarados entram só na Application.
        public static readonly IReadOnlyList<string> NotRepresented=Array.AsReadOnly(new[]{
            "functional-class","volume","design-speed","passing","lane-route","lane-operation","stop-control"});

        // Derivados diretamente das bandas.
        public BandSide Left {get;}
        public BandSide Right {get;}
        // Calculados.
        public BoundaryFlow Relation {get;}
        public bool OuterEdge => !Left.Present || !Right.Present;
        // Conhecidos só quando a seção inteira é lida (FromSection).
        public Fact<int> ForwardLanes {get;}
        public Fact<int> BackwardLanes {get;}

        private BoundaryFacts(BandSide left,BandSide right,Fact<int> forwardLanes,Fact<int> backwardLanes)
        {
            Left=left;Right=right;ForwardLanes=forwardLanes;BackwardLanes=backwardLanes;
            // Mesmos fluxos com direção nos dois lados: mesmo sentido ou opostos.
            Relation=left.Present && right.Present && left.Flow!=FlowSide.None && right.Flow!=FlowSide.None
                ?(left.Flow==right.Flow?BoundaryFlow.Same:BoundaryFlow.Opposed):BoundaryFlow.Unspecified;
        }

        private static readonly HashSet<string> unrepresented=new HashSet<string>(NotRepresented);

        // Um fato da lista acima é sempre desconhecido; um nome fora da lista é erro.
        public static Fact<T> Unrepresented<T>(string name)
        {
            if(name==null || !unrepresented.Contains(name))
                throw new ArgumentException("Fato desconhecido para o produto: "+name,nameof(name));
            return Fact<T>.Unknown;
        }

        // Divisa entre duas bandas lidas no referencial; reverse inverte as direções lidas
        // (por exemplo, a metade de uma transição lida contra o eixo da via).
        public static BoundaryFacts FromBands(Band left,Band right,bool reverse=false)
        {
            if(left==null || right==null)throw new ArgumentNullException(left==null?nameof(left):nameof(right));
            return new BoundaryFacts(new BandSide(left,reverse,true),new BandSide(right,reverse,false),Fact<int>.Unknown,Fact<int>.Unknown);
        }

        // Divisa k de uma seção (0 e bands.Length são as bordas externas), com as faixas
        // de circulação por sentido contadas na seção inteira.
        public static BoundaryFacts FromSection(Band[] bands,int k,bool reverse=false)
        {
            if(bands==null)throw new ArgumentNullException(nameof(bands));
            if(k<0 || k>bands.Length)throw new ArgumentOutOfRangeException(nameof(k));
            int forward=0,backward=0;
            foreach(var band in bands)
            {
                if(band.kind!="TravelLane")continue;
                var side=new BandSide(band,reverse,true);
                if(side.Flow==FlowSide.Forward)forward++;
                else if(side.Flow==FlowSide.Backward)backward++;
            }
            var left=k>0?new BandSide(bands[k-1],reverse,true):default;
            var right=k<bands.Length?new BandSide(bands[k],reverse,false):default;
            return new BoundaryFacts(left,right,Fact<int>.Known(forward),Fact<int>.Known(backward));
        }
    }
}
