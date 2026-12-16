using System;
using System.Collections.Generic;
using System.IO;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    public sealed class RegionalRules
    {
        internal readonly struct Rule
        {
            public readonly string Profile,Band;
            public readonly BoundaryFlow Flow;
            public readonly StrokeGroup Marking;
            public readonly string Reference;

            public Rule(string profile,string band,BoundaryFlow flow,StrokeGroup marking,string reference)
            { Profile=profile; Band=band; Flow=flow; Marking=marking; Reference=reference; }
        }

        // Entrada de regra do esquema 1. Só existe dentro de regras carregadas do markings.json
        // (não há construtor público); é a única origem possível de um DrawnLegacy.
        public sealed class SchemaRule
        {
            public StrokeGroup Group {get;}
            public string Reference {get;}
            internal SchemaRule(StrokeGroup group,string reference){Group=group;Reference=reference;}
        }

        private readonly Dictionary<(string profile,string band,BoundaryFlow flow),SchemaRule> dividers =
            new Dictionary<(string,string,BoundaryFlow),SchemaRule>();

        internal RegionalRules(IEnumerable<Rule> rules)
        {
            foreach(var rule in rules)
                if(!dividers.TryAdd((rule.Profile??"",rule.Band,rule.Flow),new SchemaRule(rule.Marking,rule.Reference)))
                    throw new InvalidDataException($"Divisa duplicada: {rule.Profile}/{rule.Band}/{rule.Flow}.");
        }

        // Traços da divisa, ou null quando o esquema 1 não pinta esta divisa.
        public StrokeGroup Resolve(string profile,BoundaryFacts facts)=>
            TryResolve(profile,facts,out var group,out _)?group:null;

        // Mesma seleção do esquema 1, com a referência da entrada que a determinou, a partir dos
        // fatos neutros (M3.5). O seletor "Median" do esquema 1 é interpretado aqui, no adaptador
        // legado: canteiro de um lado e, do outro, faixa cujo fluxo tem a divisa à esquerda; o traço
        // fica por dentro dessa faixa. O Domain não decide mais posicionamento.
        public bool TryResolve(string profile,BoundaryFacts facts,out StrokeGroup group,out string reference)
        {
            group=null;reference=null;
            if(!TryMatch(profile,facts,out var rule,out var anchor))return false;
            group=rule.Group.WithAnchor(anchor);reference=rule.Reference;
            return true;
        }

        // Entrada do esquema 1 que pinta esta divisa e a âncora em que ela é aplicada.
        public bool TryMatch(string profile,BoundaryFacts facts,out SchemaRule rule,out StrokeAnchor anchor)
        {
            if(facts==null)throw new ArgumentNullException(nameof(facts));
            rule=null;anchor=StrokeAnchor.Centered;
            var median=MedianAnchor(facts);
            if(median!=StrokeAnchor.Centered && dividers.TryGetValue(("", "Median", BoundaryFlow.Unspecified),out var edge))
            {
                rule=edge;anchor=median;
                return true;
            }
            if(!facts.Left.Present || !facts.Right.Present)return false;
            if(facts.Left.Kind!=facts.Right.Kind || facts.Relation==BoundaryFlow.Unspecified)return false;
            if(!dividers.TryGetValue((profile??"",facts.Left.Kind,facts.Relation),out rule) &&
                !dividers.TryGetValue(("",facts.Left.Kind,facts.Relation),out rule))return false;
            anchor=rule.Group.Anchor;
            return true;
        }

        private static StrokeAnchor MedianAnchor(BoundaryFacts f)
        {
            if(!f.Left.Present || !f.Right.Present)return StrokeAnchor.Centered;
            if(f.Left.Kind=="Median" && f.Right.Kind=="TravelLane" && f.Right.Edge==FlowEdge.Left)return StrokeAnchor.InsideRight;
            if(f.Right.Kind=="Median" && f.Left.Kind=="TravelLane" && f.Left.Edge==FlowEdge.Left)return StrokeAnchor.InsideLeft;
            return StrokeAnchor.Centered;
        }
    }
}
