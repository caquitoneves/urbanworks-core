using System;
using System.Collections.Generic;
using System.IO;
using System.Text.RegularExpressions;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Carregador do formato de sinalização (M3.2; proposta do M3, §6, §13.2 e §13.3).
    // Sem files.markings no manifesto: modo legado, esquema 1 (markings.json) como no M2.
    // Com files.markings: modo semântico, e o pacote só carrega depois da validação
    // completa de todos os arquivos e dependências. Qualquer falha recusa o pacote com
    // InvalidDataException; nunca há carga parcial nem recaída silenciosa no esquema 1.
    public static class MarkingPackLoader
    {
        public enum Mode { Legacy, Semantic }

        public sealed class Result
        {
            public Mode Mode {get;internal set;}
            public RegionalRules Legacy {get;internal set;}   // só no modo legado
            public MarkingPack Pack {get;internal set;}       // só no modo semântico
        }

        private static readonly string[] Statuses={"standard","guidance","option","engineering-proposal","dev-default"};
        private static readonly string[] NormativeStatuses={"standard","guidance","option"};
        private static readonly string[] DeclaredKeys={"passing","lane-operation","stop-control"};
        private static readonly Regex SourceId=new Regex("^[A-Z]{2,}(\\.[A-Z0-9]+)+$");
        private const double Inch=.0254,Foot=.3048;

        public static Result Load(string packsRoot,string packId,IReadOnlyDictionary<string,Band[]> profiles)
        {
            if(profiles==null)throw new ArgumentNullException(nameof(profiles));
            string dir=Path.Combine(packsRoot,packId);
            string manifestPath=Path.Combine(dir,"pack.json");
            var manifest=Read(manifestPath);
            return Guard(manifestPath,()=>
            {
                if(Text(manifest.Require("id"))!=packId)throw manifest.Error("id diferente da pasta do pacote");
                var files=manifest.Require("files");
                var markings=files.Get("markings");
                if(markings==null)
                    return new Result{Mode=Mode.Legacy,Legacy=MarkingCatalog.Load(Path.Combine(dir,"markings.json"))};
                return new Result{Mode=Mode.Semantic,Pack=LoadSemantic(packsRoot,packId,dir,manifest,markings,profiles)};
            });
        }

        private static MarkingPack LoadSemantic(string root,string packId,string dir,JsonNode manifest,JsonNode markings,
            IReadOnlyDictionary<string,Band[]> profiles)
        {
            markings.Only("schemaVersion","appearances","rules","sources","roles");
            if(Number(markings.Require("schemaVersion"))!=1)throw markings.Error("schemaVersion de sinalização não suportado");
            var traffic=manifest.Get("traffic")??throw manifest.Error("traffic.keepsRight é obrigatório no modo semântico");
            traffic.Only("keepsRight");
            bool keepsRight=traffic.Require("keepsRight").AsBool;

            // Funções: das dependências (vocabulário comum) e, se houver, do próprio pacote.
            var roles=new Dictionary<string,RoleDefinition>();
            var dependencies=manifest.Get("dependencies");
            if(dependencies!=null)
                foreach(var item in dependencies.Items)LoadDependency(root,Text(item),roles);
            if(markings.Has("roles"))
                LoadRoles(Path.Combine(dir,Text(markings.Get("roles"))),packId,packId+".role.",roles);

            var sources=LoadSources(Path.Combine(dir,Text(markings.Require("sources"))));
            var (tokens,appearances)=LoadAppearances(Path.Combine(dir,Text(markings.Require("appearances"))),packId,sources);
            var (rules,configurations)=LoadRules(Path.Combine(dir,Text(markings.Require("rules"))),packId,roles,appearances,sources,profiles);
            CheckTraffic(Path.Combine(dir,"pack.json"),keepsRight,profiles);

            return new MarkingPack{Id=packId,TrafficKeepsRight=keepsRight,ColorTokens=tokens,Roles=roles,Appearances=appearances,
                Rules=rules,ProfileConfigurations=configurations,Sources=sources};
        }

        // Dependência: só vocabulário. O pacote comum não pode ter regras, aparências,
        // fontes, cores nem fatos regionais (ressalva 1 da §13.3).
        private static void LoadDependency(string root,string id,Dictionary<string,RoleDefinition> roles)
        {
            string dir=Path.Combine(root,id);
            string path=Path.Combine(dir,"pack.json");
            if(!File.Exists(path))throw new InvalidDataException($"{path}: dependência ausente: {id}");
            var manifest=Read(path);
            Guard(path,()=>
            {
                if(Text(manifest.Require("id"))!=id)throw manifest.Error("id diferente da pasta do pacote");
                if(manifest.Has("dependencies"))throw manifest.Error("dependência não pode declarar dependências");
                if(manifest.Has("traffic"))throw manifest.Error("pacote comum não pode declarar fatos regionais");
                var files=manifest.Require("files").Only("markings");
                var markings=files.Require("markings").Only("schemaVersion","roles");
                if(Number(markings.Require("schemaVersion"))!=1)throw markings.Error("schemaVersion de sinalização não suportado");
                LoadRoles(Path.Combine(dir,Text(markings.Require("roles"))),id,"role.",roles);
                return 0;
            });
        }

        private static void LoadRoles(string path,string pack,string prefix,Dictionary<string,RoleDefinition> roles)
        {
            var doc=Read(path);
            Guard(path,()=>
            {
                doc.Only("schemaVersion","roles");
                if(Number(doc.Require("schemaVersion"))!=1)throw doc.Error("schemaVersion não suportado");
                foreach(var node in doc.Require("roles").Items)
                {
                    node.Only("id","geometry","description","candidacy");
                    string id=Text(node.Require("id"));
                    if(!id.StartsWith(prefix,StringComparison.Ordinal) || id.Length==prefix.Length)
                        throw node.Error($"função fora do namespace {prefix}: {id}");
                    if(roles.ContainsKey(id))throw node.Error($"função duplicada: {id}");
                    var geometry=Text(node.Require("geometry")) switch
                    {
                        "longitudinal"=>RoleGeometry.Longitudinal,
                        "transverse"=>RoleGeometry.Transverse,
                        _=>throw node.Error("geometria inválida")
                    };
                    MarkingPredicate candidacy=null;
                    if(geometry==RoleGeometry.Longitudinal)candidacy=Predicate(node.Require("candidacy"),false);
                    else if(node.Has("candidacy"))throw node.Error("função transversal sem candidatura de divisa (M6)");
                    roles.Add(id,new RoleDefinition{Id=id,Pack=pack,Geometry=geometry,Candidacy=candidacy,
                        Description=node.Has("description")?Text(node.Get("description")):null});
                }
                return 0;
            });
        }

        private static Dictionary<string,SourceDefinition> LoadSources(string path)
        {
            var doc=Read(path);
            return Guard(path,()=>
            {
                doc.Only("schemaVersion","sources");
                if(Number(doc.Require("schemaVersion"))!=1)throw doc.Error("schemaVersion não suportado");
                var result=new Dictionary<string,SourceDefinition>();var aliases=new HashSet<string>();
                foreach(var node in doc.Require("sources").Items)
                {
                    node.Only("id","title","publisher","edition","url","aliases");
                    string id=Text(node.Require("id"));
                    if(!SourceId.IsMatch(id))throw node.Error($"ID de fonte fora do padrão da matriz: {id}");
                    if(result.ContainsKey(id))throw node.Error($"fonte duplicada: {id}");
                    var list=new List<string>();
                    if(node.Has("aliases"))
                        foreach(var a in node.Get("aliases").Items)
                        {
                            string alias=Text(a);
                            if(!aliases.Add(alias))throw a.Error($"apelido repetido: {alias}");
                            list.Add(alias);
                        }
                    result.Add(id,new SourceDefinition{Id=id,Title=Text(node.Require("title")),Publisher=Text(node.Require("publisher")),
                        Edition=Text(node.Require("edition")),Url=Text(node.Require("url")),Aliases=list.AsReadOnly()});
                }
                if(result.Count==0)throw doc.Error("nenhuma fonte declarada");
                return result;
            });
        }

        private static (IReadOnlyList<string>,Dictionary<string,AppearanceDefinition>) LoadAppearances(string path,string pack,
            Dictionary<string,SourceDefinition> sources)
        {
            var doc=Read(path);
            return Guard(path,()=>
            {
                doc.Only("schemaVersion","colorTokens","appearances");
                if(Number(doc.Require("schemaVersion"))!=1)throw doc.Error("schemaVersion não suportado");
                var tokens=new List<string>();
                foreach(var t in doc.Require("colorTokens").Items)
                {
                    string token=Text(t);
                    if(!token.StartsWith("marking.",StringComparison.Ordinal) || token.Length==8)throw t.Error($"token de cor fora do padrão marking.<cor>: {token}");
                    if(tokens.Contains(token))throw t.Error($"token repetido: {token}");
                    tokens.Add(token);
                }
                var result=new Dictionary<string,AppearanceDefinition>();
                foreach(var node in doc.Require("appearances").Items)
                {
                    node.Only("id","strokes","statuses","source");
                    string id=Text(node.Require("id"));
                    if(!id.StartsWith(pack+".marking.",StringComparison.Ordinal))throw node.Error($"aparência fora do namespace {pack}.marking.: {id}");
                    if(result.ContainsKey(id))throw node.Error($"aparência duplicada: {id}");
                    var strokes=new List<StrokeSpec>();bool dashed=false;
                    foreach(var s in node.Require("strokes").Items)
                    {
                        s.Only("offsetIn","widthIn","color","pattern","governs");
                        double offset=Number(s.Require("offsetIn")),width=Number(s.Require("widthIn"));
                        if(width<=0)throw s.Error("largura precisa ser positiva");
                        string color=Text(s.Require("color"));
                        if(!tokens.Contains(color))throw s.Error($"token de cor não declarado: {color}");
                        var p=s.Require("pattern");
                        StrokePattern pattern;
                        switch(Text(p.Require("kind")))
                        {
                            case "continuous":p.Only("kind");pattern=StrokePattern.Continuous;break;
                            case "dashed":
                                p.Only("kind","segmentFt","gapFt");
                                double seg=Number(p.Require("segmentFt")),gap=Number(p.Require("gapFt"));
                                if(seg<=0 || gap<=0)throw p.Error("traço e vão precisam ser positivos");
                                pattern=StrokePattern.Dashed(seg*Foot,gap*Foot);dashed=true;break;
                            default:throw p.Error("padrão inválido");
                        }
                        var governs=Text(s.Require("governs")) switch
                        {
                            "both"=>StrokeSide.Both,"left"=>StrokeSide.Left,"right"=>StrokeSide.Right,
                            _=>throw s.Error("governs inválido")
                        };
                        strokes.Add(new StrokeSpec(offset*Inch,width*Inch,color,pattern,governs));
                    }
                    if(strokes.Count==0)throw node.Error("aparência sem traços");
                    // Estado normativo de cada valor: largura sempre; padrão se tracejado; intervalo se composto.
                    var statuses=new Dictionary<string,string>();
                    foreach(var m in node.Require("statuses").Members)
                    {
                        if(m.Key!="width" && m.Key!="pattern" && m.Key!="gap")throw m.Value.Error($"valor sem estado previsto: {m.Key}");
                        string status=Text(m.Value);
                        if(Array.IndexOf(Statuses,status)<0)throw m.Value.Error($"estado inválido: {status}");
                        statuses.Add(m.Key,status);
                    }
                    if(!statuses.ContainsKey("width"))throw node.Error("estado da largura ausente");
                    if(dashed!=statuses.ContainsKey("pattern"))throw node.Error(dashed?"estado do padrão tracejado ausente":"estado de padrão sem tracejado");
                    if((strokes.Count>1)!=statuses.ContainsKey("gap"))throw node.Error(strokes.Count>1?"estado do intervalo ausente":"estado de intervalo sem traços compostos");
                    result.Add(id,new AppearanceDefinition{Id=id,Group=new StrokeGroup(StrokeAnchor.Centered,strokes),
                        Statuses=statuses,Source=Reference(node.Require("source"),sources)});
                }
                return ((IReadOnlyList<string>)tokens.AsReadOnly(),result);
            });
        }

        private static (IReadOnlyList<ApplicationRule>,IReadOnlyList<ProfileConfiguration>) LoadRules(string path,string pack,
            Dictionary<string,RoleDefinition> roles,Dictionary<string,AppearanceDefinition> appearances,
            Dictionary<string,SourceDefinition> sources,IReadOnlyDictionary<string,Band[]> profiles)
        {
            var doc=Read(path);
            return Guard(path,()=>
            {
                doc.Only("schemaVersion","rules","profileConfigurations");
                if(Number(doc.Require("schemaVersion"))!=1)throw doc.Error("schemaVersion não suportado");
                var ids=new HashSet<string>();
                var rules=new List<ApplicationRule>();var signatures=new HashSet<string>();
                string prefix=pack+".rule.";
                RoleDefinition Role(JsonNode node)
                {
                    string id=Text(node.Require("role"));
                    if(!roles.TryGetValue(id,out var role))throw node.Error($"função inexistente: {id}");
                    if(role.Geometry!=RoleGeometry.Longitudinal)throw node.Error($"função transversal sem regras de divisa antes do M6: {id}");
                    return role;
                }
                string Id(JsonNode node)
                {
                    string id=Text(node.Require("id"));
                    if(!id.StartsWith(prefix,StringComparison.Ordinal) || id.Length==prefix.Length)throw node.Error($"regra fora do namespace {prefix}: {id}");
                    if(!ids.Add(id))throw node.Error($"regra duplicada: {id}");
                    return id;
                }
                RulePlacement Placement(JsonNode node,RoleDefinition role)
                {
                    var placement=Text(node.Require("placement")) switch
                    {
                        "centered"=>RulePlacement.Centered,"inside-self"=>RulePlacement.InsideSelf,"inside-other"=>RulePlacement.InsideOther,
                        _=>throw node.Error("placement inválido")
                    };
                    if(placement!=RulePlacement.Centered && role.Candidacy.Kind!=MarkingPredicate.PredicateKind.Side)
                        throw node.Error("placement relativo a um lado exige função com candidatura por lado");
                    return placement;
                }
                foreach(var node in doc.Require("rules").Items)
                {
                    node.Only("id","role","when","requires","outcome","placement","priority","source","status","verification");
                    string id=Id(node);var role=Role(node);
                    bool sideRole=role.Candidacy.Kind==MarkingPredicate.PredicateKind.Side;
                    var when=Predicate(node.Require("when"),sideRole);
                    if(HasSide(when))throw node.Error("side só é permitido na candidatura da função, não no contexto da regra");
                    var requires=new List<string>();
                    foreach(var r in node.Require("requires").Items)
                    {
                        string item=Text(r);
                        bool fact=item.StartsWith("fact:",StringComparison.Ordinal) && Contains(BoundaryFacts.NotRepresented,item.Substring(5));
                        bool declared=item.StartsWith("declared:",StringComparison.Ordinal) && Array.IndexOf(DeclaredKeys,item.Substring(9))>=0;
                        if(!fact && !declared)throw r.Error($"requisito desconhecido: {item}");
                        requires.Add(item);
                    }
                    string status=Text(node.Require("status"));
                    if(Array.IndexOf(Statuses,status)<0)throw node.Error($"estado inválido: {status}");
                    var verification=Text(node.Require("verification")) switch
                    {
                        "verified"=>RuleVerification.Verified,"unverified"=>RuleVerification.Unverified,
                        _=>throw node.Error("verification inválido")
                    };
                    var outcome=node.Require("outcome");
                    string appearance=null;RulePlacement placement=RulePlacement.Centered;
                    if(outcome.Has("apply"))
                    {
                        outcome.Only("apply");
                        appearance=Text(outcome.Get("apply"));
                        if(!appearances.ContainsKey(appearance))throw outcome.Error($"aparência inexistente: {appearance}");
                        placement=Placement(node,role);
                    }
                    else
                    {
                        outcome.Only("notApplicable");
                        if(!outcome.Require("notApplicable").AsBool)throw outcome.Error("notApplicable precisa ser true");
                        if(node.Has("placement"))throw node.Error("regra de não aplicação não tem placement");
                        // NotApplicable só a partir de regra validada e verificada (espec. §4.5).
                        if(Array.IndexOf(NormativeStatuses,status)<0 || verification!=RuleVerification.Verified)
                            throw node.Error("não aplicação exige estado standard, guidance ou option e verificação verified");
                    }
                    double priority=Number(node.Require("priority"));
                    if(priority<0 || priority!=Math.Floor(priority))throw node.Error("prioridade precisa ser inteira e não negativa");
                    if(!signatures.Add(role.Id+"#"+priority+"#"+when.Signature()))
                        throw node.Error($"regra empatada com outra da mesma função, prioridade e contexto: {id}");
                    rules.Add(new ApplicationRule{Id=id,Role=role.Id,When=when,Requires=requires.AsReadOnly(),Appearance=appearance,
                        Placement=placement,Priority=(int)priority,Source=Reference(node.Require("source"),sources),Status=status,Verification=verification});
                }
                var configurations=new List<ProfileConfiguration>();var configured=new HashSet<string>();
                var list=doc.Get("profileConfigurations");
                if(list!=null)
                    foreach(var node in list.Items)
                    {
                        node.Only("id","role","profile","outcome","placement","source","verification","note");
                        string id=Id(node);var role=Role(node);
                        string profile=Text(node.Require("profile"));
                        if(!profiles.ContainsKey(profile))throw node.Error($"perfil inexistente: {profile}");
                        if(!configured.Add(role.Id+"#"+profile))throw node.Error($"configuração repetida para {role.Id} em {profile}");
                        var outcome=node.Require("outcome").Only("apply");
                        string appearance=Text(outcome.Require("apply"));
                        if(!appearances.ContainsKey(appearance))throw outcome.Error($"aparência inexistente: {appearance}");
                        // Ressalva 5: configuração de perfil é sempre identificada como não verificada.
                        if(Text(node.Require("verification"))!="unverified")throw node.Error("configuração de perfil precisa ser unverified");
                        configurations.Add(new ProfileConfiguration{Id=id,Role=role.Id,Profile=profile,Appearance=appearance,
                            Placement=Placement(node,role),Source=Reference(node.Require("source"),sources),
                            Note=node.Has("note")?Text(node.Get("note")):null});
                    }
                return ((IReadOnlyList<ApplicationRule>)rules.AsReadOnly(),(IReadOnlyList<ProfileConfiguration>)configurations.AsReadOnly());
            });
        }

        // traffic.keepsRight é a fonte única da regra de circulação: os perfis precisam ser coerentes com ela.
        private static void CheckTraffic(string path,bool keepsRight,IReadOnlyDictionary<string,Band[]> profiles)
        {
            foreach(var entry in profiles)
            {
                int lastBackward=-1,firstForward=int.MaxValue,lastForward=-1,firstBackward=int.MaxValue;
                for(int i=0;i<entry.Value.Length;i++)
                {
                    var band=entry.Value[i];
                    if(band.kind!="TravelLane")continue;
                    if(band.direction=="Forward"){firstForward=Math.Min(firstForward,i);lastForward=i;}
                    if(band.direction=="Backward"){firstBackward=Math.Min(firstBackward,i);lastBackward=i;}
                }
                if(lastForward<0 || lastBackward<0)continue;
                bool ok=keepsRight?lastBackward<firstForward:lastForward<firstBackward;
                if(!ok)throw new InvalidDataException($"{path}: perfil {entry.Key} incoerente com traffic.keepsRight={keepsRight.ToString().ToLowerInvariant()}");
            }
        }

        // Linguagem fechada de predicados. Fora de "side": fatos da divisa; dentro: self./other.
        private static readonly string[] BoundaryFactsNames={"relation","outer","left.present","right.present","left.kind","right.kind",
            "left.flow","right.flow","left.edge","right.edge"};
        private static readonly string[] SideFactsNames={"relation","outer","self.present","other.present","self.kind","other.kind",
            "self.flow","other.flow","self.edge","other.edge"};

        private static MarkingPredicate Predicate(JsonNode node,bool insideSide)
        {
            var members=node.Members;
            if(members.Count==0)throw node.Error("predicado vazio");
            if(node.Has("fact"))
            {
                if(node.Has("eq")==node.Has("in"))throw node.Error("fato exige exatamente um de eq ou in");
                node.Only("fact","eq","in");
                string fact=Text(node.Get("fact"));
                if(Array.IndexOf(insideSide?SideFactsNames:BoundaryFactsNames,fact)<0)
                    throw node.Error(Contains(BoundaryFacts.NotRepresented,fact)
                        ?$"fato não representado não pode ser usado em predicado: {fact}"
                        :$"fato desconhecido neste contexto: {fact}");
                var values=new List<string>();
                if(node.Has("eq"))values.Add(Value(node.Get("eq"),fact));
                else foreach(var v in node.Get("in").Items)values.Add(Value(v,fact));
                if(values.Count==0)throw node.Error("lista in vazia");
                return new MarkingPredicate(MarkingPredicate.PredicateKind.Fact,null,fact,values.AsReadOnly(),insideSide);
            }
            if(members.Count!=1)throw node.Error("predicado precisa de exatamente um operador");
            var op=members[0];
            switch(op.Key)
            {
                case "all":case "any":
                    var children=new List<MarkingPredicate>();
                    foreach(var c in op.Value.Items)children.Add(Predicate(c,insideSide));
                    if(op.Key=="any" && children.Count==0)throw node.Error("any vazio");
                    return new MarkingPredicate(op.Key=="all"?MarkingPredicate.PredicateKind.All:MarkingPredicate.PredicateKind.Any,
                        children.AsReadOnly(),null,null,insideSide);
                case "not":
                    return new MarkingPredicate(MarkingPredicate.PredicateKind.Not,new[]{Predicate(op.Value,insideSide)},null,null,insideSide);
                case "side":
                    if(insideSide)throw node.Error("side não pode ser aninhado");
                    return new MarkingPredicate(MarkingPredicate.PredicateKind.Side,new[]{Predicate(op.Value,true)},null,null,false);
                default:throw node.Error($"operador desconhecido: {op.Key}");
            }
        }

        private static bool HasSide(MarkingPredicate p)
        {
            if(p.Kind==MarkingPredicate.PredicateKind.Side)return true;
            foreach(var c in p.Children)if(HasSide(c))return true;
            return false;
        }

        private static string Value(JsonNode node,string fact)
        {
            string field=fact.Substring(fact.IndexOf('.')+1);
            if(fact=="outer" || field=="present")return node.AsBool?"true":"false";
            string value=Text(node);
            string[] allowed=fact=="relation"?new[]{"same","opposed","unspecified"}
                :field=="flow"?new[]{"none","forward","backward"}
                :field=="edge"?new[]{"none","left","right"}:null;
            if(allowed!=null && Array.IndexOf(allowed,value)<0)throw node.Error($"valor inválido para {fact}: {value}");
            if(allowed==null && value.Length==0)throw node.Error("tipo de banda vazio");
            return value;
        }

        private static SourceReference Reference(JsonNode node,Dictionary<string,SourceDefinition> sources)
        {
            node.Only("id","sections");
            string id=Text(node.Require("id"));
            if(!sources.ContainsKey(id))throw node.Error($"fonte inexistente (use o ID oficial, não apelido): {id}");
            var sections=new List<string>();
            foreach(var s in node.Require("sections").Items)sections.Add(Text(s));
            if(sections.Count==0)throw node.Error("referência sem seção");
            return new SourceReference{SourceId=id,Sections=sections.AsReadOnly()};
        }

        private static bool Contains(IReadOnlyList<string> list,string value){foreach(var x in list)if(x==value)return true;return false;}
        private static string Text(JsonNode node){var t=node.AsString;if(string.IsNullOrWhiteSpace(t))throw node.Error("texto vazio");return t;}
        private static double Number(JsonNode node)=>node.AsNumber;

        private static JsonNode Read(string path)
        {
            if(!File.Exists(path))throw new InvalidDataException($"{path}: arquivo ausente");
            try{return JsonNode.Parse(File.ReadAllText(path),path);}
            catch(InvalidOperationException e){throw new InvalidDataException($"{path}: {e.Message}",e);}
            catch(IOException e){throw new InvalidDataException($"{path}: {e.Message}",e);}
        }

        private static T Guard<T>(string path,Func<T> body)
        {
            try{return body();}
            catch(InvalidDataException){throw;}
            catch(Exception e) when(e is InvalidOperationException || e is ArgumentException)
            {throw new InvalidDataException($"{path}: {e.Message}",e);}
        }
    }
}
