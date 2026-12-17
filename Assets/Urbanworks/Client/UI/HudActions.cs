using System;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private Label radiusText;
        private bool RoadPicked=>selected.Kind==PickKind.Road;
        private bool ArcPicked=>selected.Kind==PickKind.Arc;
        private bool NodePicked=>selected.Kind==PickKind.Node || selected.Kind==PickKind.Junction;

        private void BuildActions()
        {
            var radius=Q("radius");
            Command(radius,"minus",L("Decrease radius","Reduzir raio"),()=>SetRingRadius(ringSpec.Radius-1));
            radiusText=Text(radius,"");
            Command(radius,"plus",L("Increase radius","Aumentar raio"),()=>SetRingRadius(ringSpec.Radius+1));
            var review=Q("ringActions");
            var restore=Command(review,"restore",L("Restore junction","Restaurar junção"),
                ()=>{restoreJunction=!restoreJunction;PreviewCircle();},()=>restoreJunction);
            refresh.Add(()=>Visible(restore,ringNode!=0 && book.Layout.CircleAt(ringNode)!=null && book.Degree(ringNode)>1));
            Command(review,"close",L("Cancel (Esc)","Cancelar (Esc)"),()=>EndCircle(false));
            Command(review,"check",L("Confirm (Enter)","Confirmar (Enter)"),()=>EndCircle(true),null,()=>proposal!=null);
            void Tool(string icon,string title,Action action,Func<bool> show,Func<bool> enabled=null)
            {
                var b=Command(actions,icon,title,action,null,enabled);
                if(icon=="remove")b.AddToClassList("danger");
                refresh.Add(()=>Visible(b,show()));
            }
            Tool("info",L("Details","Detalhes"),()=>showInfo=!showInfo,()=>!frozen && !selected.IsEmpty);
            Tool("remove",L("Bulldoze (Del)","Demolir (Del)"),DeleteSelection,()=>!frozen,
                ()=>RoadPicked || ArcPicked || groupArcs.Count>0);
            Tool("undo",L("Undo (Ctrl+Z)","Desfazer (Ctrl+Z)"),()=>UndoNetwork(false),()=>!frozen,()=>book.CanUndo);
            Tool("split",L("Split","Dividir"),()=>{
                if(!ArcPicked){SplitHere();return;}
                var split=book.SplitArc(selected.NodeId,selected.ArcId,selectedAt,out var reason);
                if(split!=null && book.Commit(split)){ClearSelection();Bake();}
                else actionNote=LocalMessage(reason);
            },()=>!frozen && (ArcPicked || RoadPicked));
            Tool("merge",L("Merge","Fundir"),MergeHere,()=>!frozen && NodePicked && book.Degree(selected.NodeId)==2);
            Tool("reverse",L("Reverse","Inverter"),ReverseHere,()=>!frozen && RoadPicked);
            Tool("straight",L("Straighten","Retificar"),Straighten,()=>!frozen && RoadPicked &&
                SelectedRoad() is PhysicalRoad road && !JunctionLayout.Straight(road.Path));
            Tool("layers",L("Apply selected profile","Aplicar perfil selecionado"),()=>ReviewRoad(false),
                ()=>!frozen && RoadPicked && book.Road(selected.RoadId)?.ProfileId!=profiles[profile].id);
            Tool("close",L("Cancel (Esc)","Cancelar (Esc)"),()=>{
                if(frozen)EndMove();else {ClearSelection();ClearGroup();}
            },()=>true);
            Tool("check",L("Confirm (Enter)","Confirmar (Enter)"),()=>{
                if(book.Commit(proposal))EndMove();
            },()=>frozen,()=>proposal!=null);
        }

        private string SelectionInfo()
        {
            if(ArcPicked)
            {
                var r=book.Layout.CircleAt(selected.NodeId);
                var arc=r.Graph.Arcs[selected.ArcId];
                return L("Arc #","Arco #")+arc.Id+"   ·   R "+Meters(r.Radius)+"   ·   "+Number(arc.Sweep*180/Math.PI)+"°";
            }
            if(selected.Kind==PickKind.PerimeterNode)
                return L("Perimeter node #","Nó do anel #")+selected.NodeId+"   ·   "+selected.Arms+L(" links"," ligações");
            var lines=Describe(out string title);
            return title+"\n"+string.Join("\n",lines);
        }

        private void SyncActions()
        {
            RefreshSelection();
            var pos=UnityEngine.InputSystem.Mouse.current?.position.ReadValue() ?? Vector2.zero;
            var pixel=new Vector2(pos.x,Screen.height-pos.y);
            Vector2 Panel(Vector2 p)=>RuntimePanelUtils.ScreenToPanel(hud.panel,p);
            bool selection=!drawing && !ringTool && !displaced && (!selected.IsEmpty || groupArcs.Count!=0);
            Fade(actions,selection || frozen);
            Fade(details,selection && showInfo && !selected.IsEmpty);
            if(selection || frozen)
            {
                var anchor=Panel(ScreenPoint(selected.IsEmpty?(groupReview || groupArcs.Count>0?Project(groupOrigin):targetNode):selected.Location));
                anchor.y=Mathf.Clamp(anchor.y,105,hud.layout.height-180);
                Position(actions,anchor);
                if(selection && showInfo && !selected.IsEmpty)
                {
                    details.text=SelectionInfo();
                    Position(details,anchor-Vector2.up*30,true,anchor.y+30);
                }
            }
            if(ringTool)radiusText.text=Meters(ringSpec.Radius);
            var warning=actionNote;
            if((drawing && clicks>0 || ringTool || displaced) && proposal==null && !string.IsNullOrEmpty(message))
                warning=LocalMessage(message);
            Fade(notice,!string.IsNullOrEmpty(warning) && !catalogOpen);
            notice.text=warning??"";
            bool help=!lotMode && (drawing || ringTool) && constructionHintActive && !constructionHintSeen &&
                !catalogOpen && !OverHud(pixel) && !orbitMode;
            hint.style.visibility=help?Visibility.Visible:Visibility.Hidden;
            Fade(hint,help);
            if(help)
            {
                hint.text=L("Click to build  ·  Right-click or Esc to finish","Clique para construir  ·  Botão direito ou Esc para sair");
                Position(hint,Panel(pixel)+Vector2.up*45);
            }
        }
    }
}
