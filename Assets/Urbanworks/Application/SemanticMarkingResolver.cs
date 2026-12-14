using System;
using System.Collections.Generic;
using System.IO;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Resolvedor semântico (M3.3; proposta do M3, §5–§8; espec. USA P0 §4.5).
    // Para cada divisa: funções candidatas pelos fatos neutros, regras do pacote e os cinco
    // estados, em ordem fixa. Convive com o adaptador do M2; o cliente só passa a usá-lo no M3.4.
    public sealed class SemanticMarkingResolver : IMarkingResolver
    {
        // Capacidades de traço que o motor executa (lista fechada; espec. §4.5).
        private static readonly HashSet<StrokePatternKind> SupportedPatterns=new HashSet<StrokePatternKind>{StrokePatternKind.Continuous,StrokePatternKind.Dashed};

        private readonly MarkingPack pack;
        private readonly DeclaredData declared;
        private readonly List<RoleDefinition> roles=new List<RoleDefinition>();

        private SemanticMarkingResolver(MarkingPack pack,DeclaredData declared)
        {
            this.pack=pack;this.declared=declared??new DeclaredData();
            foreach(var role in pack.Roles.Values)if(role.Candidacy!=null)roles.Add(role);
            roles.Sort((a,b)=>string.CompareOrdinal(a.Id,b.Id));
        }

        // Só cria o resolvedor depois de provar, em todas as divisas do catálogo e nas duas
        // leituras, que nenhuma divisa tem regras aplicáveis empatadas nem candidatura ambígua.
        public static SemanticMarkingResolver Create(MarkingPack pack,IReadOnlyDictionary<string,Band[]> profiles,DeclaredData declared=null)
        {
            if(pack==null)throw new ArgumentNullException(nameof(pack));
            if(profiles==null)throw new ArgumentNullException(nameof(profiles));
            var resolver=new SemanticMarkingResolver(pack,declared);
            var names=new List<string>(profiles.Keys);names.Sort(string.CompareOrdinal);
            foreach(var name in names)
            {
                var bands=profiles[name];int n=bands.Length;
                var mirrored=new Band[n];for(int i=0;i<n;i++)mirrored[i]=bands[n-1-i];
                for(int k=0;k<=n;k++)
                    foreach(var facts in new[]{BoundaryFacts.FromSection(bands,k),BoundaryFacts.FromSection(mirrored,n-k,true)})
                        foreach(var (role,self) in resolver.Candidates(facts,$"{name}#{k}"))
                            resolver.Matching(role,self,facts,name,$"{name}#{k}");
            }
            return resolver;
        }

        // Uma lista de resultados por divisa no referencial do eixo (0…n): um por função candidata.
        public IReadOnlyList<ResolvedMarking>[] ResolveRoad(PhysicalRoad road,Band[] bands)
        {
            if(road==null)throw new ArgumentNullException(nameof(road));
            if(bands==null)throw new ArgumentNullException(nameof(bands));
            var result=new IReadOnlyList<ResolvedMarking>[bands.Length+1];
            for(int k=0;k<=bands.Length;k++)
                result[k]=Resolve(BoundaryFacts.FromSection(bands,k),BoundaryRef.OnRoad(road,k,bands.Length),road,false,road.ProfileId);
            return result;
        }

        // Resolução independente por metade, com a mesma BoundaryRef nas duas metades.
        public SemanticTransition ResolveTransition(JunctionPatch patch,PhysicalRoad roadA,PhysicalRoad roadB,Band[] bandsA,Band[] bandsB)
        {
            if(patch==null || !patch.IsTransition)throw new ArgumentException("Não é uma transição.",nameof(patch));
            if(roadA==null || roadB==null || roadA.Id!=patch.RoadA || roadB.Id!=patch.RoadB)
                throw new ArgumentException("Vias incompatíveis com a transição.");
            long node=NodeOf(patch,roadA);
            int m=patch.Strips.Count;
            var a=new IReadOnlyList<ResolvedMarking>[m+1];var b=new IReadOnlyList<ResolvedMarking>[m+1];
            var none=Array.Empty<ResolvedMarking>();
            for(int k=0;k<=m;k++)
            {
                var target=BoundaryRef.OnTransition(node,k);
                IReadOnlyList<ResolvedMarking> Side(bool sideA,out bool present)
                {
                    present=false;
                    if(k==0 || k==m)return none; // bordas externas da transição: fora do escopo do M3 (sem par de bandas)
                    var l=patch.Strips[k-1];var r=patch.Strips[k];
                    int x=sideA?l.BandA:l.BandB,y=sideA?r.BandA:r.BandB;
                    var bands=sideA?bandsA:bandsB;var road=sideA?roadA:roadB;
                    if(x<0 || y<0 || bands==null)return none; // banda ainda inexistente nesta metade
                    present=true;
                    return Resolve(BoundaryFacts.FromBands(bands[x],bands[y],x>y),target,road,x>y,road.ProfileId);
                }
                a[k]=Side(true,out bool hasA);b[k]=Side(false,out bool hasB);
                // Continuidade geométrica (T1, com a ressalva da §13.1): onde a banda ainda não existe
                // numa metade, o traço ancorado que o pacote resolveu na outra metade continua, com a
                // mesma função, aparência e RuleRef. O motor não decide aplicação, cor nem função.
                if(!hasA && hasB)a[k]=Anchored(b[k]);
                if(!hasB && hasA)b[k]=Anchored(a[k]);
            }
            return new SemanticTransition(a,b);
        }

        // Resultado tipado da transição: só ResolvedMarking (nunca resultado legado).
        public sealed class SemanticTransition
        {
            public readonly IReadOnlyList<ResolvedMarking>[] SideA,SideB;
            internal SemanticTransition(IReadOnlyList<ResolvedMarking>[] a,IReadOnlyList<ResolvedMarking>[] b){SideA=a;SideB=b;}
        }

        private static IReadOnlyList<MarkingResult>[] Widen(IReadOnlyList<ResolvedMarking>[] lists)
        {
            var result=new IReadOnlyList<MarkingResult>[lists.Length];
            for(int k=0;k<lists.Length;k++)result[k]=lists[k];
            return result;
        }
        IReadOnlyList<MarkingResult>[] IMarkingResolver.ResolveRoadMarkings(PhysicalRoad road,Band[] bands)=>Widen(ResolveRoad(road,bands));
        MarkingTransition IMarkingResolver.ResolveTransitionMarkings(JunctionPatch patch,PhysicalRoad roadA,PhysicalRoad roadB,Band[] bandsA,Band[] bandsB)
        {
            var t=ResolveTransition(patch,roadA,roadB,bandsA,bandsB);
            return new MarkingTransition(Widen(t.SideA),Widen(t.SideB));
        }

        private static IReadOnlyList<ResolvedMarking> Anchored(IReadOnlyList<ResolvedMarking> other)
        {
            var list=new List<ResolvedMarking>();
            foreach(var r in other)if(r.State==MarkingState.Drawn && r.Group.Anchor!=StrokeAnchor.Centered)list.Add(r);
            return list.AsReadOnly();
        }

        // Mesmo critério do M2: a última linha da via A fica no nó.
        private static long NodeOf(JunctionPatch patch,PhysicalRoad roadA)
        {
            double station=double.NaN;
            foreach(var row in patch.Rows)if(row.RoadId==roadA.Id)station=row.Station;
            if(double.IsNaN(station))throw new ArgumentException("Transição sem linhas da via A.",nameof(patch));
            return station<roadA.Path.Length*.5?roadA.StartId:roadA.EndId;
        }

        // Proveniência de um RuleRef: regra regional ou configuração explícita de perfil, com a
        // verificação. A configuração de perfil é sempre não verificada e sem estado normativo.
        public sealed class RuleProvenance
        {
            public string RuleRef {get;internal set;}
            public bool ProfileConfiguration {get;internal set;}
            public string Status {get;internal set;}          // null na configuração de perfil
            public RuleVerification Verification {get;internal set;}
            public SourceReference Source {get;internal set;}
        }

        public RuleProvenance Provenance(string ruleRef)
        {
            foreach(var rule in pack.Rules)
                if(rule.Id==ruleRef)return new RuleProvenance{RuleRef=ruleRef,Status=rule.Status,Verification=rule.Verification,Source=rule.Source};
            foreach(var configuration in pack.ProfileConfigurations)
                if(configuration.Id==ruleRef)return new RuleProvenance{RuleRef=ruleRef,ProfileConfiguration=true,
                    Verification=RuleVerification.Unverified,Source=configuration.Source};
            return null;
        }

        // ---- Núcleo: candidatura e máquina de estados (ordem fixa da espec. §4.5) ----

        private enum Bound { None, Left, Right }

        private IReadOnlyList<ResolvedMarking> Resolve(BoundaryFacts facts,BoundaryRef target,PhysicalRoad road,bool reverse,string profile)
        {
            var results=new List<ResolvedMarking>();
            foreach(var (role,self) in Candidates(facts,target.ToString()))
                results.Add(ResolveCandidate(role,self,facts,target,road,reverse,profile));
            return results.AsReadOnly();
        }

        // Funções sem critério de candidatura (transversais, M6) nunca são avaliadas aqui:
        // ausência de candidatura não gera diagnóstico.
        private List<(RoleDefinition role,Bound self)> Candidates(BoundaryFacts facts,string where)
        {
            var list=new List<(RoleDefinition,Bound)>();
            foreach(var role in roles)
            {
                if(role.Candidacy.Kind==MarkingPredicate.PredicateKind.Side)
                {
                    bool left=Evaluate(role.Candidacy.Children[0],facts,Bound.Left);
                    bool right=Evaluate(role.Candidacy.Children[0],facts,Bound.Right);
                    if(left && right)throw new InvalidDataException($"Candidatura ambígua de {role.Id} nos dois lados da divisa {where}.");
                    if(left)list.Add((role,Bound.Left));
                    if(right)list.Add((role,Bound.Right));
                }
                else if(Evaluate(role.Candidacy,facts,Bound.None))list.Add((role,Bound.None));
            }
            return list;
        }

        private ResolvedMarking ResolveCandidate(RoleDefinition role,Bound self,BoundaryFacts facts,BoundaryRef target,
            PhysicalRoad road,bool reverse,string profile)
        {
            // 1. Desativação declarada.
            if(declared.TryGetDisabled(target,role.Id,out var disabledOrigin))
                return ResolvedMarking.Disabled(target,role.Id,disabledOrigin);
            // Configuração explícita de perfil (arterial): separada das regras regionais, prevalece no seu perfil.
            foreach(var configuration in pack.ProfileConfigurations)
                if(configuration.Role==role.Id && configuration.Profile==profile)
                    // Origem explícita: é uma escolha de cenário, não uma regra regional (§13.3, ressalva 5).
                    return Apply(target,role,self,configuration.Appearance,configuration.Placement,configuration.Id,"profile-configuration:"+configuration.Id);
            // 2. Ausência de regra para a função neste contexto.
            var rule=Matching(role,self,facts,profile,target.ToString());
            if(rule==null)return ResolvedMarking.Unsupported(target,role.Id,"pack:"+role.Id);
            // 3. Capacidade ausente independente dos dados.
            if(!rule.NotApplicable && Unsupported(rule.Appearance,out var capability))
                return ResolvedMarking.Unsupported(target,role.Id,capability,rule.Id);
            // 4 e 5. Requisitos: fatos não representados (sempre desconhecidos) e dados declarados.
            var missing=new List<string>();var origins=new List<string>();
            foreach(var item in rule.Requires)
            {
                if(item.StartsWith("fact:",StringComparison.Ordinal))
                {
                    if(!BoundaryFacts.Unrepresented<string>(item.Substring(5)).HasValue)missing.Add(item);
                    continue;
                }
                string name=item.Substring(9);
                var flows=new List<FlowSide>();
                if(self==Bound.Left || self==Bound.None)flows.Add(facts.Left.Flow);
                if(self==Bound.Right || self==Bound.None)flows.Add(facts.Right.Flow);
                bool any=false;
                foreach(var flow in flows)
                {
                    if(flow==FlowSide.None)continue;
                    any=true;
                    var key=FlowKey.Of(road,flow,reverse);
                    if(declared.TryGet(key,name,out _,out var origin)){if(!origins.Contains(origin))origins.Add(origin);}
                    else missing.Add($"declared:{name}@{key}");
                }
                if(!any)missing.Add("geometry:flow"); // fato calculável que não existe nesta divisa
            }
            string originText=origins.Count>0?string.Join(";",origins):null;
            if(missing.Count>0)return ResolvedMarking.PendingData(target,missing,rule.Id,role.Id,originText);
            // 6. Não aplicação: só de regra normativa e verificada (o carregador já garante; reforço aqui).
            if(rule.NotApplicable)
            {
                if(rule.Verification!=RuleVerification.Verified)
                    throw new InvalidDataException($"Regra não verificada não pode concluir não aplicação: {rule.Id}");
                return ResolvedMarking.NotApplicable(target,role.Id,rule.Id,originText);
            }
            // 7 e 8. Capacidade para o resultado obtido e desenho.
            return Apply(target,role,self,rule.Appearance,rule.Placement,rule.Id,originText);
        }

        private ResolvedMarking Apply(BoundaryRef target,RoleDefinition role,Bound self,string appearanceId,RulePlacement placement,string ruleRef,string origin)
        {
            if(Unsupported(appearanceId,out var capability))return ResolvedMarking.Unsupported(target,role.Id,capability,ruleRef);
            var group=pack.Appearances[appearanceId].Group;
            var anchor=StrokeAnchor.Centered;
            if(placement==RulePlacement.InsideSelf)anchor=self==Bound.Left?StrokeAnchor.InsideLeft:StrokeAnchor.InsideRight;
            if(placement==RulePlacement.InsideOther)anchor=self==Bound.Left?StrokeAnchor.InsideRight:StrokeAnchor.InsideLeft;
            return ResolvedMarking.Drawn(target,group.WithAnchor(anchor),ruleRef,role.Id,origin);
        }

        private bool Unsupported(string appearanceId,out string capability)
        {
            capability=null;
            foreach(var stroke in pack.Appearances[appearanceId].Group.Strokes)
                if(!SupportedPatterns.Contains(stroke.Pattern.Kind)){capability="engine:pattern."+stroke.Pattern.Kind.ToString().ToLowerInvariant();return true;}
            return false;
        }

        // Regras efetivamente aplicáveis a esta divisa: a de maior prioridade vence; empate entre
        // regras aplicáveis na maior prioridade é erro do pacote (nunca escolha arbitrária).
        private ApplicationRule Matching(RoleDefinition role,Bound self,BoundaryFacts facts,string profile,string where)
        {
            ApplicationRule best=null;ApplicationRule tie=null;
            foreach(var rule in pack.Rules)
            {
                if(rule.Role!=role.Id || !Evaluate(rule.When,facts,self))continue;
                if(best==null || rule.Priority>best.Priority){best=rule;tie=null;}
                else if(rule.Priority==best.Priority)tie=rule;
            }
            if(tie!=null)throw new InvalidDataException($"Regras sobrepostas para {role.Id} na divisa {where}: {best.Id} e {tie.Id} (prioridade {best.Priority}).");
            return best;
        }

        // Linguagem fechada de predicados sobre fatos derivados e calculáveis (nunca desconhecidos).
        private static bool Evaluate(MarkingPredicate p,BoundaryFacts facts,Bound self)
        {
            switch(p.Kind)
            {
                case MarkingPredicate.PredicateKind.All:foreach(var c in p.Children)if(!Evaluate(c,facts,self))return false;return true;
                case MarkingPredicate.PredicateKind.Any:foreach(var c in p.Children)if(Evaluate(c,facts,self))return true;return false;
                case MarkingPredicate.PredicateKind.Not:return !Evaluate(p.Children[0],facts,self);
                case MarkingPredicate.PredicateKind.Side:throw new InvalidOperationException("side só no nível da candidatura");
                default:
                    string value=FactValue(p.Fact,facts,self);
                    foreach(var v in p.Values)if(v==value)return true;
                    return false;
            }
        }

        private static string FactValue(string fact,BoundaryFacts facts,Bound self)
        {
            if(fact=="relation")return facts.Relation==BoundaryFlow.Same?"same":facts.Relation==BoundaryFlow.Opposed?"opposed":"unspecified";
            if(fact=="outer")return facts.OuterEdge?"true":"false";
            int dot=fact.IndexOf('.');
            string sideName=fact.Substring(0,dot),field=fact.Substring(dot+1);
            BandSide side;
            switch(sideName)
            {
                case "left":side=facts.Left;break;
                case "right":side=facts.Right;break;
                case "self":side=self==Bound.Left?facts.Left:facts.Right;break;
                case "other":side=self==Bound.Left?facts.Right:facts.Left;break;
                default:throw new InvalidOperationException("fato desconhecido: "+fact);
            }
            switch(field)
            {
                case "present":return side.Present?"true":"false";
                case "kind":return side.Present?side.Kind:"";
                case "flow":return !side.Present || side.Flow==FlowSide.None?"none":side.Flow==FlowSide.Forward?"forward":"backward";
                case "edge":return !side.Present || side.Edge==FlowEdge.None?"none":side.Edge==FlowEdge.Left?"left":"right";
                default:throw new InvalidOperationException("fato desconhecido: "+fact);
            }
        }
    }
}
