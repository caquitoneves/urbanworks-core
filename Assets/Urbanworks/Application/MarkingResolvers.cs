using System.Collections.Generic;
using Urbanworks.Domain;

namespace Urbanworks.Application
{
    // Resultado de uma transição: uma lista por borda e por metade, com a mesma BoundaryRef.
    public sealed class MarkingTransition
    {
        public readonly IReadOnlyList<MarkingResult>[] SideA,SideB;
        public MarkingTransition(IReadOnlyList<MarkingResult>[] sideA,IReadOnlyList<MarkingResult>[] sideB){SideA=sideA;SideB=sideB;}
    }

    // Contrato que o cliente consome (M3.4; tipos separados no M3.5): listas de MarkingResult.
    // Cada elemento é um ResolvedMarking (semântico) ou um DrawnLegacy (compatibilidade do
    // esquema 1); o cliente trata os dois tipos em ramos distintos.
    public interface IMarkingResolver
    {
        IReadOnlyList<MarkingResult>[] ResolveRoadMarkings(PhysicalRoad road,Band[] bands);
        MarkingTransition ResolveTransitionMarkings(JunctionPatch patch,PhysicalRoad roadA,PhysicalRoad roadB,Band[] bandsA,Band[] bandsB);
    }

    // Seleção do resolvedor pelo manifesto do pacote (M3.4). Sem files.markings: adaptador do
    // esquema 1 (M2). Com files.markings: resolvedor semântico, só depois da validação completa
    // do pacote e da varredura de sobreposições. Erro de pacote nunca recai no esquema 1.
    public static class MarkingResolvers
    {
        public sealed class Selection
        {
            public MarkingPackLoader.Mode Mode {get;internal set;}
            public IMarkingResolver Resolver {get;internal set;}
        }

        public static Selection Load(string packsRoot,string packId,IReadOnlyDictionary<string,Band[]> profiles,DeclaredData declared=null)
        {
            var loaded=MarkingPackLoader.Load(packsRoot,packId,profiles);
            IMarkingResolver resolver=loaded.Mode==MarkingPackLoader.Mode.Semantic
                ?SemanticMarkingResolver.Create(loaded.Pack,profiles,declared)
                :(IMarkingResolver)new MarkingResolver(loaded.Legacy);
            return new Selection{Mode=loaded.Mode,Resolver=resolver};
        }
    }
}
