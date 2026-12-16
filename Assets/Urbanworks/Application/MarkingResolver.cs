using System;
using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Resultado de compatibilidade do esquema 1 (M3.5, opção A). Existe exclusivamente para o
    // adaptador legado: desenha o que uma entrada do markings.json determina, sem função
    // semântica. Não é um ResolvedMarking e não pode ser tratado como resultado semântico.
    // O único construtor exige uma entrada de regra do esquema 1 (RegionalRules.SchemaRule),
    // que só existe dentro de regras carregadas pelo MarkingCatalog.
    public sealed class DrawnLegacy : MarkingResult
    {
        public const int Schema=1;
        private readonly StrokeGroup group;
        public override StrokeGroup Group => group;

        internal DrawnLegacy(RegionalRules.SchemaRule rule,StrokeAnchor anchor,BoundaryRef target)
            :base(target,(rule??throw new ArgumentNullException(nameof(rule))).Reference)
        {
            group=rule.Group.WithAnchor(anchor);
        }
    }

    // Resolvedor de compatibilidade (M2 da especificação USA P0). Decide, no lugar do
    // cliente, se uma divisa recebe marcação, usando só o que o esquema 1 determina.
    // Produz apenas DrawnLegacy ou "sem resultado" (null): sem funções semânticas, o adaptador
    // não emite estados semânticos nem inventa funções.
    public sealed class MarkingResolver : IMarkingResolver
    {
        private readonly RegionalRules rules;

        public MarkingResolver(RegionalRules rules)=>this.rules=rules??throw new ArgumentNullException(nameof(rules));

        private DrawnLegacy Legacy(string profile,BoundaryFacts facts,BoundaryRef target)=>
            rules.TryMatch(profile,facts,out var rule,out var anchor)?new DrawnLegacy(rule,anchor,target):null;

        // Um resultado por divisa no referencial do eixo: índice k entre as bandas k−1 e k
        // (0 e n são as bordas externas). null onde o esquema 1 não pinta.
        public DrawnLegacy[] ResolveRoad(PhysicalRoad road,Band[] bands)
        {
            if(road==null)throw new ArgumentNullException(nameof(road));
            if(bands==null)throw new ArgumentNullException(nameof(bands));
            var result=new DrawnLegacy[bands.Length+1];
            for(int k=1;k<bands.Length;k++)
                result[k]=Legacy(road.ProfileId,BoundaryFacts.FromBands(bands[k-1],bands[k]),BoundaryRef.OnRoad(road,k,bands.Length));
            return result;
        }

        // Contrato comum do cliente (M3.4): listas de zero ou um resultado, sem mudar a resolução.
        private static IReadOnlyList<MarkingResult> List(DrawnLegacy r)=>r==null?Array.Empty<MarkingResult>():new MarkingResult[]{r};

        IReadOnlyList<MarkingResult>[] IMarkingResolver.ResolveRoadMarkings(PhysicalRoad road,Band[] bands)
        {
            var single=ResolveRoad(road,bands);
            var result=new IReadOnlyList<MarkingResult>[single.Length];
            for(int k=0;k<single.Length;k++)result[k]=List(single[k]);
            return result;
        }

        MarkingTransition IMarkingResolver.ResolveTransitionMarkings(JunctionPatch patch,PhysicalRoad roadA,PhysicalRoad roadB,Band[] bandsA,Band[] bandsB)
        {
            var single=ResolveTransition(patch,roadA,roadB,bandsA,bandsB);
            var a=new IReadOnlyList<MarkingResult>[single.SideA.Length];var b=new IReadOnlyList<MarkingResult>[single.SideB.Length];
            for(int k=0;k<a.Length;k++){a[k]=List(single.SideA[k]);b[k]=List(single.SideB[k]);}
            return new MarkingTransition(a,b);
        }

        // Resultado por borda de faixa da transição e por metade (A = lado da via RoadA).
        public sealed class TransitionMarkings
        {
            public readonly DrawnLegacy[] SideA,SideB;
            internal TransitionMarkings(int edges){SideA=new DrawnLegacy[edges];SideB=new DrawnLegacy[edges];}
        }

        // Nó da transição: a última linha da via A fica no nó (distância zero ao recorte).
        // Não usa "ponta comum às duas vias", ambígua quando elas compartilham as duas pontas.
        private static long NodeOf(JunctionPatch patch,PhysicalRoad roadA)
        {
            double station=double.NaN;
            foreach(var row in patch.Rows)if(row.RoadId==roadA.Id)station=row.Station;
            if(double.IsNaN(station))throw new ArgumentException("Transição sem linhas da via A.",nameof(patch));
            return station<roadA.Path.Length*.5?roadA.StartId:roadA.EndId;
        }

        public TransitionMarkings ResolveTransition(JunctionPatch patch,PhysicalRoad roadA,PhysicalRoad roadB,Band[] bandsA,Band[] bandsB)
        {
            if(patch==null || !patch.IsTransition)throw new ArgumentException("Não é uma transição.",nameof(patch));
            if(roadA==null || roadB==null || roadA.Id!=patch.RoadA || roadB.Id!=patch.RoadB)
                throw new ArgumentException("Vias incompatíveis com a transição.");
            long node=NodeOf(patch,roadA);
            int n=patch.Strips.Count;
            var result=new TransitionMarkings(n+1);
            for(int k=1;k<n;k++)
            {
                var l=patch.Strips[k-1];var r=patch.Strips[k];
                var target=BoundaryRef.OnTransition(node,k);
                DrawnLegacy Side(bool sideA)
                {
                    int x=sideA?l.BandA:l.BandB,y=sideA?r.BandA:r.BandB;
                    var bands=sideA?bandsA:bandsB;
                    var road=sideA?roadA:roadB;
                    if(x<0 || y<0 || bands==null)return null;
                    return Legacy(road.ProfileId,BoundaryFacts.FromBands(bands[x],bands[y],x>y),target);
                }
                var a=Side(true);var b=Side(false);
                // Um canteiro que nasce afunila pelas duas metades: o bordo ancorado de um lado
                // continua no outro, mantendo cada traço na sua pista até a ponta estreita.
                if(a==null && b!=null && b.Group.Anchor!=StrokeAnchor.Centered)a=b;
                if(b==null && a!=null && a.Group.Anchor!=StrokeAnchor.Centered)b=a;
                result.SideA[k]=a;result.SideB[k]=b;
            }
            return result;
        }
    }
}
