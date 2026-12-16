using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Modelo do pacote semântico de sinalização (M3.2). Só dados já validados pelo
    // MarkingPackLoader; a avaliação (candidatura, regras, estados) é do M3.3.

    public enum RoleGeometry { Longitudinal, Transverse }
    public enum RulePlacement { Centered, InsideSelf, InsideOther }
    public enum RuleVerification { Verified, Unverified }

    // Predicado da linguagem fechada sobre BoundaryFacts (proposta do M3, §5 e §13.3).
    public sealed class MarkingPredicate
    {
        public enum PredicateKind { All, Any, Not, Side, Fact }
        public PredicateKind Kind {get;}
        public IReadOnlyList<MarkingPredicate> Children {get;}
        public string Fact {get;}
        public IReadOnlyList<string> Values {get;}
        public bool UsesSide {get;}

        internal MarkingPredicate(PredicateKind kind,IReadOnlyList<MarkingPredicate> children,string fact,IReadOnlyList<string> values,bool usesSide)
        {Kind=kind;Children=children??new MarkingPredicate[0];Fact=fact;Values=values??new string[0];UsesSide=usesSide;}

        // Igualdade estrutural, usada para recusar regras empatadas.
        internal string Signature()
        {
            switch(Kind)
            {
                case PredicateKind.Fact:return "("+Fact+"="+string.Join("|",Values)+")";
                default:
                    var parts=new List<string>();foreach(var c in Children)parts.Add(c.Signature());
                    return Kind+"["+string.Join(",",parts)+"]";
            }
        }
    }

    public sealed class SourceDefinition
    {
        public string Id {get;internal set;}
        public string Title {get;internal set;}
        public string Publisher {get;internal set;}
        public string Edition {get;internal set;}
        public string Url {get;internal set;}
        // Apelidos documentais (F1–F9, T1–T3). Nunca são identidade de fonte.
        public IReadOnlyList<string> Aliases {get;internal set;}
    }

    public sealed class SourceReference
    {
        public string SourceId {get;internal set;}
        public IReadOnlyList<string> Sections {get;internal set;}
    }

    public sealed class RoleDefinition
    {
        public string Id {get;internal set;}
        public string Pack {get;internal set;}
        public RoleGeometry Geometry {get;internal set;}
        public string Description {get;internal set;}
        // Só fatos derivados ou calculáveis. Nulo nas funções transversais (M6).
        public MarkingPredicate Candidacy {get;internal set;}
    }

    public sealed class AppearanceDefinition
    {
        public string Id {get;internal set;}
        public StrokeGroup Group {get;internal set;}
        public IReadOnlyDictionary<string,string> Statuses {get;internal set;}
        public SourceReference Source {get;internal set;}
    }

    public sealed class ApplicationRule
    {
        public string Id {get;internal set;}
        public string Role {get;internal set;}
        public MarkingPredicate When {get;internal set;}
        public IReadOnlyList<string> Requires {get;internal set;}
        // Aparência a aplicar, ou null quando a regra conclui "não se aplica".
        public string Appearance {get;internal set;}
        public bool NotApplicable => Appearance==null;
        public RulePlacement Placement {get;internal set;}
        public int Priority {get;internal set;}
        public SourceReference Source {get;internal set;}
        public string Status {get;internal set;}
        public RuleVerification Verification {get;internal set;}
    }

    // Configuração explícita vinculada a um perfil (arterial, catálogo §2.5). Separada das
    // regras regionais e sempre não verificada (ressalva 5 da §13.3).
    public sealed class ProfileConfiguration
    {
        public string Id {get;internal set;}
        public string Role {get;internal set;}
        public string Profile {get;internal set;}
        public string Appearance {get;internal set;}
        public RulePlacement Placement {get;internal set;}
        public SourceReference Source {get;internal set;}
        public string Note {get;internal set;}
    }

    public sealed class MarkingPack
    {
        public string Id {get;internal set;}
        public bool TrafficKeepsRight {get;internal set;}
        public IReadOnlyList<string> ColorTokens {get;internal set;}
        public IReadOnlyDictionary<string,RoleDefinition> Roles {get;internal set;}
        public IReadOnlyDictionary<string,AppearanceDefinition> Appearances {get;internal set;}
        public IReadOnlyList<ApplicationRule> Rules {get;internal set;}
        public IReadOnlyList<ProfileConfiguration> ProfileConfigurations {get;internal set;}
        public IReadOnlyDictionary<string,SourceDefinition> Sources {get;internal set;}
    }
}
