using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private UIDocument document;
        private PanelSettings settings;
        private VisualElement hud,dock,actions;
        private Label hint,notice,popup,details;
        private bool guides=true,showInfo;
        private int consumedFrame=-1;
        private readonly Dictionary<string,VectorImage> vectors=new Dictionary<string,VectorImage>();
        private readonly List<Action> refresh=new List<Action>();
        private VisualElement Q(string key)=>hud.Q(key);
        private static void Visible(VisualElement e,bool visible)
        {
            var display=visible?DisplayStyle.Flex:DisplayStyle.None;
            if(e.style.display.keyword==StyleKeyword.Null || e.style.display.value!=display)e.style.display=display;
        }

        // Hidden panels keep their layout during fades but release the map immediately.
        private static void Fade(VisualElement element,bool show)
        {
            if(element.ClassListContains("shown")==show && element.ClassListContains("motion"))return;
            element.AddToClassList("motion");
            element.EnableInClassList("shown",show);
            SetPicking(element,show);
        }

        private static void SetPicking(VisualElement e,bool enabled)
        {
            if(!enabled && e.pickingMode==PickingMode.Position)
            {
                e.AddToClassList("resume-picking");
                e.pickingMode=PickingMode.Ignore;
            }
            else if(enabled && e.ClassListContains("resume-picking"))
            {
                e.RemoveFromClassList("resume-picking");
                e.pickingMode=PickingMode.Position;
            }
            for(int i=0;i<e.childCount;i++)SetPicking(e[i],enabled);
        }

        private void MountHud()
        {
            var host=new GameObject("Urbanworks HUD");
            host.transform.SetParent(transform,false);
            host.SetActive(false);
            settings=ScriptableObject.CreateInstance<PanelSettings>();
            settings.themeStyleSheet=Resources.Load<ThemeStyleSheet>("Urbanworks/UrbanworksTheme");
            settings.scaleMode=PanelScaleMode.ConstantPixelSize;
            document=host.AddComponent<UIDocument>();
            document.panelSettings=settings;
            document.visualTreeAsset=Resources.Load<VisualTreeAsset>("Urbanworks/UrbanworksHud");
            host.AddComponent<HudCompanion>().Owner=this;
            host.SetActive(true);
            BindHud();
        }

        // Liga o HUD à árvore atual do documento. Idempotente: no editor, o live reload
        // do UI Toolkit (por exemplo, no Undo do editor) recria a árvore a partir do UXML,
        // e esta ligação monta os comandos de novo a partir do estado do SketchView.
        internal void BindHud()
        {
            var root=document?document.rootVisualElement:null;
            var next=root?.Q("hud");
            if(next==null || next==hud)return;
            popupSource=null;
            root.pickingMode=PickingMode.Ignore;
            root.style.flexGrow=1;
            hud=next;
            // Figtree Regular em FontAsset SDF (contorno animável e Bold verdadeiro). Sem ele,
            // o TTF estático Regular; nunca o variável, que abre no peso padrão (Light 300).
            var sdf=Resources.Load<UnityEngine.TextCore.Text.FontAsset>("UrbanHud/Figtree-Regular SDF");
            if(sdf)hud.style.unityFontDefinition=FontDefinition.FromSDFFont(sdf);
            else
            {
                var font=Resources.Load<Font>("UrbanHud/Figtree-Regular")??Resources.Load<Font>("UrbanHud/Figtree");
                if(font)hud.style.unityFontDefinition=FontDefinition.FromFont(font);
            }
            dock=Q("dock");actions=Q("actions");
            hint=hud.Q<Label>("hint");notice=hud.Q<Label>("notice");
            popup=hud.Q<Label>("RoadHoverPopup");
            popup.RegisterCallback<GeometryChangedEvent>(_=>{if(popupSource?.panel!=null && popup.resolvedStyle.display!=DisplayStyle.None)AlignPopup();});
            details=hud.Q<Label>("details");
            Fade(popup,false);
            hud.RegisterCallback<PointerDownEvent>(e=>consumedFrame=Time.frameCount,TrickleDown.TrickleDown);
            hud.RegisterCallback<PointerUpEvent>(e=>consumedFrame=Time.frameCount,TrickleDown.TrickleDown);
            BuildHud();
            BindDrawerSize();
            SyncHud();
        }

        private bool OverHud(Vector2 pixel)
        {
            if(hud?.panel==null)return false;
            if(consumedFrame==Time.frameCount)return true;
            var hit=hud.panel.Pick(RuntimePanelUtils.ScreenToPanel(hud.panel,pixel));
            return hit!=null && hud.Contains(hit);
        }

        private VectorImage Vector(string key)
        {
            if(!vectors.TryGetValue(key,out var asset))
            {
                vectors[key]=asset=Resources.Load<VectorImage>("Urbanworks/"+key);
                if(!asset)Debug.LogError("Missing HUD vector "+key);
            }
            return asset;
        }

        private static Label Text(VisualElement parent,string value)
        {
            var label=new Label(value){pickingMode=PickingMode.Ignore};
            parent.Add(label);
            return label;
        }

        private VisualElement Command(VisualElement parent,string icon,string title,Action action,
            Func<bool> on=null,Func<bool> available=null,bool reveal=false)
        {
            var button=new VisualElement{name=icon??title};
            button.AddToClassList("row");button.AddToClassList("command");
            parent.Add(button);
            if(icon!=null)
            {
                var glyph=new VisualElement{pickingMode=PickingMode.Ignore};
                glyph.AddToClassList("glyph");
                glyph.style.backgroundImage=Background.FromVectorImage(Vector("Icons/"+icon));
                button.Add(glyph);
            }
            else if(title!=null)Text(button,title);
            bool hover=false;
            VisualElement slot=null;
            Label label=null;
            if(reveal)
            {
                slot=new VisualElement{pickingMode=PickingMode.Ignore};
                slot.AddToClassList("reveal");button.Add(slot);
                label=Text(slot,title);
            }
            void Refresh()
            {
                bool activeNow=on?.Invoke()??false;
                button.EnableInClassList("on",activeNow);
                button.EnableInClassList("off",available!=null && !available());
                if(!reveal)return;
                bool expanded=activeNow || hover;
                slot.style.width=expanded?Mathf.Ceil(label.MeasureTextSize(title,0,VisualElement.MeasureMode.Undefined,
                    0,VisualElement.MeasureMode.Undefined).x)+(activeNow?24:16):0;
                slot.style.opacity=expanded?1:0;
            }
            if(on!=null || available!=null || reveal)refresh.Add(Refresh);
            button.RegisterCallback<PointerEnterEvent>(_=>{
                hover=true;
                if(reveal)Refresh();
                else if(icon!=null && title!=null)ShowPopup(button,title);
            });
            button.RegisterCallback<PointerLeaveEvent>(_=>{hover=false;if(reveal)Refresh();else Fade(popup,false);});
            button.RegisterCallback<PointerDownEvent>(e=>{
                if(e.button==0 && (available==null || available()))button.AddToClassList("pressed");
            });
            button.RegisterCallback<PointerUpEvent>(_=>button.RemoveFromClassList("pressed"));
            button.RegisterCallback<PointerCancelEvent>(_=>button.RemoveFromClassList("pressed"));
            button.RegisterCallback<PointerLeaveEvent>(_=>button.RemoveFromClassList("pressed"));
            button.RegisterCallback<ClickEvent>(e=>{
                if(e.button!=0 || (available!=null && !available()))return;
                Fade(popup,false);
                action?.Invoke();
                e.StopPropagation();
            });
            return button;
        }

        private void ShowPopup(VisualElement source,string text)
        {
            popupSource=source;
            popup.text=text;Fade(popup,true);
            AlignPopup();
        }

        private VisualElement popupSource;
        private void AlignPopup()
        {
            var r=popupSource.worldBound;
            Position(popup,new Vector2(r.center.x,r.yMin),true,r.yMax);
        }

        private void Position(VisualElement element,Vector2 anchor,bool center=false,float below=0)
        {
            float w=element.layout.width,h=element.layout.height;
            if(float.IsNaN(w) || w<=0 || float.IsNaN(h) || h<=0)
            {
                element.schedule.Execute(()=>{if(element.resolvedStyle.display!=DisplayStyle.None)
                    Position(element,anchor,center,below);});
                return;
            }
            float x=center?anchor.x-w*.5f:anchor.x+16;
            float y=center?anchor.y-h-9:anchor.y-h*.5f;
            if(center && y<8)y=below+9;
            element.style.left=Mathf.Clamp(x,8,Mathf.Max(8,hud.layout.width-w-8));
            element.style.top=Mathf.Clamp(y,8,Mathf.Max(8,hud.layout.height-h-8));
        }

        private void BuildHud()
        {
            refresh.Clear();
            foreach(var key in new[]{"categories","modes","aids","radius","ringActions","actions","recent","tabs","cards"})Q(key).Clear();
            var top=Q("topbar");
            while(top.childCount>1)top.RemoveAt(1);
            foreach(Category c in new[]{Category.Infrastructure,Category.Government,Category.Operations,Category.Analytics})
            {
                Command(top,c==Category.Government?"governance":c.ToString().ToLowerInvariant(),CategoryName(c),
                    ()=>{if(!frozen)SwitchCategory(c);},()=>category==c,null,true);
            }
            Fade(actions,false);Fade(hint,false);Fade(details,false);Fade(notice,false);
            BuildOrbs();
            var categories=Q("categories");
            Command(categories,"roads",L("Roads","Vias"),()=>{if(drawing || ringTool)StopDrawing();else BeginRoadMode(curve);},()=>!multi && !lotMode);
            void Future(string icon,string title)=>Command(categories,icon,title+L(" · Coming soon"," · Em breve"),null,null,()=>false);
            Command(categories,"lots",L("Lots","Lotes"),()=>{if(lotMode)LeaveLots();else BeginLots();},()=>lotMode);
            Future("transit",L("Transit","Transporte"));
            Future("utilities",L("Utilities","Serviços"));Future("parks",L("Parks / Nature","Parques / Natureza"));
            Command(categories,"multi",L("Multi-select","Seleção múltipla"),()=>{
                bool enable=!multi;LeaveLots();StopDrawing();ClearGroup();ClearSelection();multi=enable;
            },()=>multi);
            Command(categories,"undo",L("Undo (Ctrl+Z)","Desfazer (Ctrl+Z)"),()=>UndoNetwork(false),null,()=>book.CanUndo);
            Command(categories,"redo",L("Redo (Ctrl+Y)","Refazer (Ctrl+Y)"),()=>UndoNetwork(true),null,()=>book.CanRedo);
            Command(Q("modes"),"straight",L("Straight","Reta"),()=>{if(drawing && !curve)StopDrawing();else BeginRoadMode(false);},()=>drawing && !curve);
            Command(Q("modes"),"curve",L("Curve","Curva"),()=>{if(drawing && curve)StopDrawing();else BeginRoadMode(true);},()=>drawing && curve);
            Command(Q("modes"),"ring",L("Roundabout","Rotatória"),()=>{if(ringTool)StopDrawing();else BeginCircle();},()=>ringTool);
            Command(Q("aids"),"guides",L("Alignment guides","Guias de alinhamento"),()=>{guides=!guides;ClearGuideState();ResetInteraction();},()=>guides);
            Command(Q("aids"),"snap",L("Snap","Encaixe"),()=>{magnet=!magnet;ResetInteraction();ClearGuideState();},()=>magnet);
            BuildCatalog();
            BuildActions();
            BuildLotHud();
            actions.RemoveFromClassList("motion");
            dock.RemoveFromClassList("motion");
            Q("drawer").RemoveFromClassList("motion");

        }

        private void StopDrawing()
        {
            drawing=ringTool=orbitMode=catalogOpen=hideDraft=constructionHintActive=false;
            ringDrag=0;ResetDraft();
        }

        private void SyncHud()
        {
            // Garantia caso a árvore seja trocada sem reativar o companheiro.
            if(document && document.rootVisualElement?.Q("hud") is VisualElement live && live!=hud)BindHud();
            if(hud?.panel==null)return;
            float scale=Mathf.Max(.1f,Mathf.Min(1f,Screen.width/930f,Screen.height/630f));
            if(settings.scale!=scale)settings.scale=scale;
            bool infra=category==Category.Infrastructure;
            bool open=category!=Category.None && !frozen;
            if(dock.ClassListContains("open")!=open || !dock.ClassListContains("motion"))
            {
                dock.AddToClassList("motion");
                dock.EnableInClassList("open",open);
                SetPicking(dock,open);
                Q("drawer").RemoveFromClassList("motion");
            }
            dock.SetEnabled(!frozen && CanSwitch);
            Fade(Q("drawer"),open && infra && catalogOpen && !multi);
            // Preserve the last layout until the dock has slid off screen.
            if(open)
            {
                Visible(Q("categories"),infra);
                Visible(Q("tools"),infra && !multi && !lotMode);
                Visible(Q("radius"),ringTool);
                Visible(Q("ringActions"),ringTool && ringPlaced && ringLocked && !catalogOpen);
            }
            var context=hud.Q<Label>("context");
            if(open)Visible(context,!infra);
            if(open && !infra)context.text=category==Category.Analytics?
                book.Count+L(" roads  /  "," vias  /  ")+book.Layout.Rings.Count+L(" roundabouts"," rotatórias"):
                CategoryName(category)+L(" · Coming soon"," · Em breve");
            foreach(var fn in refresh)fn();
            SyncCatalog();
            SyncActions();
            SyncLotHud();
            if(popup.ClassListContains("shown") && (popupSource?.panel==null ||
                popupSource.pickingMode==PickingMode.Ignore || popupSource.resolvedStyle.display==DisplayStyle.None))
                Fade(popup,false);

        }
    }
}
