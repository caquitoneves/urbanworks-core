using System;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Json;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    [DataContract]
    public sealed class MarkingCatalog
    {
        [DataMember(IsRequired=true)] private int schema { get; set; }
        [DataMember(IsRequired=true)] private Entry[] rules { get; set; }

        public static RegionalRules Load(string path)
        {
            try
            {
                using var input=File.OpenRead(path);
                var serializer=new DataContractJsonSerializer(typeof(MarkingCatalog));
                var catalog=(MarkingCatalog)serializer.ReadObject(input);
                if(catalog==null || catalog.schema!=1 || catalog.rules==null)
                    throw new InvalidDataException("Schema de sinalização inválido.");
                // Cada regra leva a referência da sua entrada no arquivo (RuleRef do M2).
                string name=Path.GetFileName(path);
                var rules=new RegionalRules.Rule[catalog.rules.Length];
                for(int i=0;i<rules.Length;i++)rules[i]=catalog.rules[i].ToRule(name+"#rules["+i+"]");
                return new RegionalRules(rules);
            }
            catch(Exception failure) when(failure is IOException || failure is SerializationException ||
                failure is System.Xml.XmlException || failure is InvalidDataException || failure is ArgumentException)
            {
                throw new InvalidDataException($"{path}: {failure.Message}",failure);
            }
        }

        [DataContract]
        private sealed class Entry
        {
            [DataMember(IsRequired=true)] public string band { get; private set; }
            [DataMember(IsRequired=true)] public string flow { get; private set; }
            [DataMember(IsRequired=true)] public string color { get; private set; }
            [DataMember(IsRequired=true)] public string source { get; private set; }
            [DataMember(IsRequired=true)] public string widthStatus { get; private set; }
            [DataMember(IsRequired=true)] public string ruleStatus { get; private set; }
            [DataMember(IsRequired=true)] public double widthIn { get; private set; }
            [DataMember] public string profile { get; private set; }
            [DataMember] public string patternStatus { get; private set; }
            [DataMember] public string doubleGapStatus { get; private set; }
            [DataMember] public double dashFt { get; private set; }
            [DataMember] public double gapFt { get; private set; }
            [DataMember] public double doubleGapIn { get; private set; }

            private static bool Status(string value) =>
                value is "standard" or "guidance" or "option" or "dev-default";
            private static bool Measure(double value) =>
                !double.IsNaN(value) && !double.IsInfinity(value) && value>=0;

            public RegionalRules.Rule ToRule(string reference)
            {
                if(string.IsNullOrWhiteSpace(band) || string.IsNullOrWhiteSpace(source) ||
                    !Status(widthStatus) || !Status(ruleStatus) ||
                    !Enum.TryParse<BoundaryFlow>(flow,out var relation) ||
                    relation is not (BoundaryFlow.Unspecified or BoundaryFlow.Same or BoundaryFlow.Opposed) ||
                    (relation==BoundaryFlow.Unspecified && (band!="Median" || profile!=null ||
                        color!="yellow" || dashFt!=0 || gapFt!=0 || doubleGapIn!=0)) ||
                    color is not ("white" or "yellow") ||
                    !Measure(widthIn) || widthIn<=0 || !Measure(doubleGapIn) ||
                    !Measure(dashFt) || !Measure(gapFt) ||
                    ((dashFt>0)!=(gapFt>0)) || (dashFt>0 && !Status(patternStatus)) ||
                    (doubleGapIn>0 && (dashFt>0 || !Status(doubleGapStatus))))
                    throw new InvalidDataException($"Regra de sinalização inválida ({profile ?? band}).");
                const double inch=.0254,foot=.3048;
                // Esquema 1 → primitivas universais: a cor vira token opaco e a linha
                // dupla vira dois traços paralelos com o intervalo declarado.
                string token="marking."+color;
                double width=widthIn*inch;
                var pattern=dashFt>0?StrokePattern.Dashed(dashFt*foot,gapFt*foot):StrokePattern.Continuous;
                var strokes=doubleGapIn>0
                    ? new[]{new StrokeSpec(-(width+doubleGapIn*inch)*.5,width,token,pattern),
                            new StrokeSpec((width+doubleGapIn*inch)*.5,width,token,pattern)}
                    : new[]{new StrokeSpec(0,width,token,pattern)};
                return new RegionalRules.Rule(profile,band,relation,new StrokeGroup(StrokeAnchor.Centered,strokes),reference);
            }
        }
    }
}
