using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool portuguese, catalogOpen;
        private enum Category { None,Infrastructure,Government,Operations,Analytics }
        private Category category;
        private bool CanSwitch=>!groupDown && draggedNode==0 && shapingRoad==0 && ringDrag==0 && cameraButton<0;

        private void SwitchCategory(Category next)
        {
            if(!CanSwitch)return;
            category=category==next?Category.None:next;
            LeaveLots();
            drawing=ringTool=hideDraft=orbitMode=catalogOpen=false;
            ClearGroup();ClearSelection();ResetDraft();
        }

        private string CategoryName(Category c)=>c switch
        {
            Category.Infrastructure=>L("Infrastructure","Infraestrutura"),
            Category.Government=>L("Governance","Governo"),
            Category.Operations=>L("Operations","Operações"),
            Category.Analytics=>L("Analytics","Análises"),
            _=>""
        };

        private readonly List<int> shortcuts=new List<int>();
        private string L(string en,string pt)=>portuguese?pt:en;
        private static string Number(double value)=>Math.Round(value,MidpointRounding.AwayFromZero).ToString("0",CultureInfo.InvariantCulture);
        private string ProfileWidth(double value)=>value.ToString("0.#",CultureInfo.InvariantCulture).Replace('.',portuguese?',':'.');

        private void PrepareHud()
        {
            LoadLanguage();

            shortcuts.Add(profile);
            int avenue=Array.FindIndex(profiles,x=>x.id=="avenida-canteiro");
            if(avenue>=0 && avenue!=profile)shortcuts.Add(avenue);
        }

        private string NameOf(Profile p)
        {
            if(!portuguese)return p.name;
            switch(p.id)
            {
                case "alley":return "Viela";
                case "suburban-street":return "Rua suburbana";
                case "local-mao-dupla":return "Rua local";
                case "tree-lined-local":return "Rua arborizada";
                case "shared-street":return "Rua compartilhada";
                case "bike-collector":return "Coletora com ciclovia";
                case "main-street":return "Rua comercial";
                case "one-way-collector":return "Coletora de mão única";
                case "four-lane-arterial":return "Arterial de 4 faixas";
                case "five-lane-stroad":return "5 faixas com conversão central";
                case "avenida-canteiro":return "Avenida com canteiro";
                case "transit-avenue":return "Avenida com corredor";
                case "grand-boulevard":return "Grande bulevar";
                case "one-way-arterial":return "Arterial de mão única";
                case "urban-expressway":return "Via expressa";
                case "two-lane-highway":return "Rodovia de duas faixas";
                case "interstate-freeway":return "Rodovia interestadual";
                default:return p.name;
            }
        }

        private string LocalMessage(string value)
        {
            if(portuguese)return value;
            switch(value)
            {
                case "Aumente o raio ou reduza a largura da pista circular.":return "Increase the radius or narrow the ring.";
                case "Rotatória disponível apenas em vias no plano de referência.":return "Roundabouts require level roads at ground height.";
                case "Escolha uma via sem barreira central.":return "Choose a road without a central barrier.";
                case "Acesso curto. Reduza o raio ou afaste a próxima junção.":return "Short approach. Reduce radius or move the next junction farther away.";
                case "Acesso incompatível. Aumente o raio ou suavize a curva de chegada.":return "Increase the radius or ease the approach curve.";
                case "Acessos próximos demais. Aumente o raio ou separe as entradas.":return "Approaches too close. Increase radius or spread them apart.";
                case "Suavize a curva de acesso.":return "Ease the approach curve.";
                case "Transição invertida. Altere o raio ou o ângulo dos braços.":return "Inverted transition. Change the radius or approach angles.";
                case "Aponte a via para fora da rotatória.":return "Point the road away from the roundabout.";
                case "A rotatória invade outra superfície. Reduza o raio ou afaste as vias.":return "Overlap. Reduce the radius or move the roads apart.";
                case "O acesso criaria outro cruzamento. Reposicione a entrada.":return "This approach would create another crossing. Move the entrance.";
                case "Escolha um nó ou pelo menos três pontas livres.":return "Choose a junction or at least three distinct free ends.";
                case "Remova os acessos antes do último arco.":return "Remove approaches before the last arc.";
                case "Ponta indisponível":return "Choose a new endpoint position";
                case "O movimento criaria outro cruzamento":return "Moving this node would create another crossing";
                case "Espaço insuficiente entre esquinas":return "Not enough room between junctions";
                case "Desnível sem estrutura validada":return "Grade separation requires a validated structure";
                case "Pontas incompatíveis":return "Incompatible endpoints";
                case "As vias se sobrepõem. Afaste os eixos.":return "Roads overlap. Move the centerlines apart.";
                case "Sentidos incompatíveis para transição em linha":return "Incompatible traffic directions for this transition";
                case "Espaço insuficiente para transição de perfil":return "Extend the roads to fit the transition";
                case "Transição inválida. Suavize a curva.":return "Invalid transition. Ease the bend.";
                case "A transição invade outra superfície. Afaste as vias.":return "Transition overlaps another surface. Move the roads apart.";
                case "Contorno inválido. Afaste a curva ou abra o ângulo.":return "Invalid junction. Move the bend away or widen the angle.";
                case "Elemento de perfil inválido":return "Invalid cross-section element";
                case "Largura incompatível com o perfil":return "Road width does not match the cross-section";
                case "Perfil ausente":return "Missing road profile";
                case "Saída já ocupada":return "This direction is already occupied";
                case "A curva criaria outro cruzamento":return "This curve would create another crossing";
                case "Via indisponível":return "Road unavailable";
                case "Escolha um ponto sobre a via":return "Pick a point on the road";
                case "Divida a mais de 1 m das pontas":return "Split more than 1 m from the ends";
                case "Ponto muito próximo de uma junção. Divida mais longe da esquina.":return "Too close to a junction. Split farther from the corner.";
                case "Nó indisponível":return "Node unavailable";
                case "Ponta livre: não há o que fundir":return "Dead end: nothing to merge";
                case "O nó tem ramificação. A fusão eliminaria uma conexão.":return "This node branches. Merging would remove a connection.";
                case "Perfis diferentes. A fusão exige o mesmo perfil.":return "Different cross-sections. Merging requires the same profile.";
                case "Perfil assimétrico ao espelhamento. A inversão mudaria as faixas e o sentido de tráfego.":return "The cross-section is not mirror-symmetric. Reversing it would change lane placement and traffic direction.";
                case "Sentidos de traçado opostos.":return "Opposite drawing directions.";
                case "As vias formam um anel; a fusão eliminaria o nó de fechamento.":return "The roads form a loop; merging would remove the closing node.";
                case "Há um ângulo no nó. A fusão alteraria o traçado.":return "There is an angle at this node. Merging would change the alignment.";
                case "Os trechos não formam uma única curva.":
                case "Os trechos não formam uma única curva. A fusão alteraria o traçado.":return "These pieces are not one single curve. Merging would change the alignment.";
                case "Via fechada sobre si mesma":return "Closed road";
                case "A fusão requer uma junção":return "Merging requires a junction";
                case "Coordenadas ou largura inválidas":return "Invalid coordinates or width";
                case "Afaste os pontos ou reposicione a alça":return "Move the points apart or adjust the handle";
                case "A borda interna se dobra. Abra a curva":return "Inner edge folds. Widen the curve";
                case "Extensão excede a precisão desta prévia":return "Preview precision exceeded";
                case "Traçado fora da extensão deste laboratório":return "Outside the study area";
                case "Escolha um perfil sem barreira central.":
                return "Choose a profile without a central barrier.";
                case "Acesso em abertura da rotatória.":return "The connection lies in a gap.";
                default:return string.IsNullOrEmpty(value)?"":value.StartsWith("O corte isolaria")?"This cut would isolate an approach.":"Check the selected geometry.";
            }
        }

        private void Choose(int index)
        {
            if(index!=profile) ResetDraft();
            profile=index;
            shortcuts.Remove(index);
            shortcuts.Insert(0,index);
            if(shortcuts.Count>2)shortcuts.RemoveAt(2);
            catalogOpen=false;
        }

    }
}
