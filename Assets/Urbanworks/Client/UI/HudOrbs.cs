using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;

namespace Urbanworks.Client
{
    // Hub superior: orbs de câmera (esquerda), tempo e configurações (direita). Cada orb
    // é um círculo recolhido; câmera e tempo se expandem em painel no próprio canto, e o
    // de configurações abre um menu abaixo. O estado (aberto, fixo, prazos, velocidade)
    // mora no SketchView. Os elementos raiz vêm do UXML e sobrevivem a BuildHud: os
    // eventos deles são registrados uma única vez por elemento (ver Wire).
    public sealed partial class SketchView
    {
        private sealed class Orb
        {
            public VisualElement Root,Glyph,Content;
            public bool Open,Pinned,Hover,HoverOpens=true;
            public float OpenAt=-1,CloseAt=-1,HoldUntil=-1;
            public float Width;
            public Func<string> Tooltip;
        }

        private const float OpenDelay=.15f,LeaveGrace=.4f,ActionHold=1.2f,IntroSeconds=4f;
        private readonly Orb cameraOrb=new Orb(),timeOrb=new Orb(),settingsOrb=new Orb{HoverOpens=false};
        private readonly SimulationClock clock=new SimulationClock(DateTime.Today.AddHours(8));
        private int resumeSpeed=1;
        private bool introShown;
        private Label clockTime,clockDate,speedGlyph;
        private VisualElement speedIcon;
        private string clockShown,glyphShown;
        // Elementos do UXML já ligados nesta árvore. Uma nova árvore (live reload) zera o registro.
        private readonly HashSet<VisualElement> wired=new HashSet<VisualElement>();
        private VisualElement wiredTree;

        private bool Wire(VisualElement element)
        {
            if(wiredTree!=hud){wired.Clear();wiredTree=hud;}
            return wired.Add(element);
        }

        private void BuildOrbs()
        {
            Prepare(cameraOrb,"cameraOrb","cameraGlyph","cameraContent",
                ()=>L("Camera · ","Câmera · ")+(view.orthographic?"2D":"3D"));
            Prepare(timeOrb,"timeOrb","timeGlyph","timeContent",
                ()=>clock.Now.ToString("HH:mm",Culture)+" · "+TooltipDate());
            Prepare(settingsOrb,"settingsOrb","settingsGlyph",null,()=>L("Settings","Configurações"));

            // Câmera: âncora, 2D | 3D (dois botões diretos), órbita e home.
            Glyph(cameraOrb.Glyph,"camera");
            var anchor=new VisualElement{pickingMode=PickingMode.Ignore};
            anchor.AddToClassList("anchor");
            Glyph(anchor,"camera");
            cameraOrb.Content.Add(anchor);
            OrbCommand(cameraOrb,cameraOrb.Content,"view-2d",L("2D view","Visão 2D"),()=>SetView(true),()=>view.orthographic).AddToClassList("first");
            OrbCommand(cameraOrb,cameraOrb.Content,"view-3d",L("3D view","Visão 3D"),()=>SetView(false),()=>!view.orthographic);
            OrbCommand(cameraOrb,cameraOrb.Content,"orbit",L("Orbit","Órbita"),()=>{
                orbitMode=!orbitMode;catalogOpen=false;
                if(orbitMode && view.orthographic){view.orthographic=false;PositionCamera();}
            },()=>orbitMode).AddToClassList("group");
            OrbCommand(cameraOrb,cameraOrb.Content,"home",L("Center camera","Centralizar câmera"),()=>{
                orbitMode=false;focus=Vector3.zero;yaw=0;pitch=56;view.orthographic=false;view.orthographicSize=110;PositionCamera();
            });

            // Tempo: recolhido mostra o estado; aberto, relógio e velocidades.
            speedIcon=new VisualElement{pickingMode=PickingMode.Ignore};
            speedIcon.AddToClassList("glyph");
            timeOrb.Glyph.Add(speedIcon);
            speedGlyph=Text(timeOrb.Glyph,"");
            var face=new VisualElement{pickingMode=PickingMode.Ignore};
            face.AddToClassList("clock");
            timeOrb.Content.Add(face);
            clockTime=Text(face,"");clockTime.AddToClassList("clock-time");
            clockDate=Text(face,"");clockDate.AddToClassList("clock-date");
            clockShown=glyphShown=null;
            OrbCommand(timeOrb,timeOrb.Content,"pause",L("Pause (Space)","Pausar (Espaço)"),TogglePause,()=>clock.Speed==0).AddToClassList("first");
            foreach(int s in new[]{1,2,3})
            {
                int speed=s;
                var b=OrbCommand(timeOrb,timeOrb.Content,null,speed+"×",()=>SetSpeed(speed),()=>clock.Speed==speed);
                b.Q<Label>()?.AddToClassList("speed-label");
                string tip=L("Speed ","Velocidade ")+speed+"×  ·  +/−";
                b.RegisterCallback<PointerEnterEvent>(_=>ShowPopup(b,tip));
                b.RegisterCallback<PointerLeaveEvent>(_=>Fade(popup,false));
            }

            // Configurações: só clique (o menu contém ações de arquivo).
            Glyph(settingsOrb.Glyph,"settings");
            BuildSettings();

            refresh.Add(SyncOrbs);
            foreach(var orb in new[]{cameraOrb,timeOrb})Conceal(orb,false);
            if(!introShown)
            {
                // Primeiro uso na sessão: câmera e tempo abrem por alguns segundos.
                introShown=true;
                foreach(var orb in new[]{cameraOrb,timeOrb}){orb.Open=true;orb.CloseAt=Time.unscaledTime+IntroSeconds;}
            }
        }

        private CultureInfo Culture=>CultureInfo.GetCultureInfo(portuguese?"pt-BR":"en-US");
        private static string Clean(string text)=>text.Replace(".","");
        // "DOM · 13 DEZ" / "SUN · 13 DEC"
        private string ClockDate()=>Clean(clock.Now.ToString("ddd",Culture)).ToUpperInvariant()+" · "+
            clock.Now.Day+" "+Clean(clock.Now.ToString("MMM",Culture)).ToUpperInvariant();
        // "Dom 13 dez 2026" / "Sun Dec 13 2026"
        private string TooltipDate()
        {
            string day=Culture.TextInfo.ToTitleCase(Clean(clock.Now.ToString("ddd",Culture)));
            string month=Clean(clock.Now.ToString("MMM",Culture));
            return portuguese?day+" "+clock.Now.Day+" "+month+" "+clock.Now.Year:
                day+" "+month+" "+clock.Now.Day+" "+clock.Now.Year;
        }

        private void SetView(bool orthographic)
        {
            orbitMode=false;
            if(view.orthographic==orthographic)return;
            view.orthographic=orthographic;
            PositionCamera();
        }

        private void SetSpeed(int speed){clock.SetSpeed(speed);if(speed>0)resumeSpeed=speed;}

        private void TogglePause()
        {
            if(clock.Speed==0){clock.SetSpeed(resumeSpeed);return;}
            resumeSpeed=clock.Speed;
            clock.SetSpeed(0);
        }

        // +/−: sobe ou desce um passo; abaixo de 1× pausa, e da pausa o + volta a 1×.
        private void StepSpeed(int delta)
        {
            int next=Mathf.Clamp(clock.Speed+delta,0,3);
            if(next==clock.Speed)return;
            if(next==0){resumeSpeed=clock.Speed;clock.SetSpeed(0);}
            else SetSpeed(next);
        }

        private void Prepare(Orb orb,string root,string glyph,string content,Func<string> tooltip)
        {
            orb.Root=Q(root);orb.Glyph=Q(glyph);orb.Content=content==null?null:Q(content);orb.Tooltip=tooltip;
            orb.Glyph.Clear();orb.Content?.Clear();
            orb.Open=orb.Pinned=orb.Hover=false;
            orb.OpenAt=orb.CloseAt=orb.HoldUntil=-1;
            orb.Root.RemoveFromClassList("open");
            orb.Root.style.width=StyleKeyword.Null;
            orb.Root.focusable=true;
            orb.Root.tabIndex=0;
            if(!Wire(orb.Root))return;
            orb.Root.RegisterCallback<PointerEnterEvent>(_=>{
                orb.Hover=true;
                orb.CloseAt=-1;
                if(!orb.Open && orb.HoverOpens)orb.OpenAt=Time.unscaledTime+OpenDelay;
                if(!orb.Open)ShowPopup(orb.Root,orb.Tooltip());
            });
            orb.Root.RegisterCallback<PointerLeaveEvent>(_=>{
                orb.Hover=false;
                orb.OpenAt=-1;
                if(popupSource==orb.Root)Fade(popup,false);
                if(orb.Open && !orb.Pinned)orb.CloseAt=Mathf.Max(Time.unscaledTime+LeaveGrace,orb.HoldUntil);
            });
            orb.Root.RegisterCallback<ClickEvent>(e=>{
                if(e.button!=0)return;
                Toggle(orb);
                Fade(popup,false);
                e.StopPropagation();
            });
            orb.Root.RegisterCallback<KeyDownEvent>(e=>{
                if(e.target!=orb.Root)return;
                if(e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter || e.keyCode==KeyCode.Space)
                {Toggle(orb);e.StopPropagation();}
            });
            orb.Content?.RegisterCallback<GeometryChangedEvent>(e=>{
                // Largura natural do conteúdo (posição absoluta, sem quebra de linha).
                float width=Mathf.Ceil(e.newRect.width)+2;
                if(Mathf.Abs(width-orb.Width)<.5f)return;
                orb.Width=width;
                if(orb.Open)orb.Root.style.width=width;
            });
        }

        private void Toggle(Orb orb)
        {
            if(orb==settingsOrb){settingsOpen=!settingsOpen;return;}
            if(orb.Open && orb.Pinned)Collapse(orb);else Expand(orb,true);
        }

        private void Glyph(VisualElement parent,string icon)
        {
            var glyph=new VisualElement{pickingMode=PickingMode.Ignore};
            glyph.AddToClassList("glyph");
            glyph.style.backgroundImage=Background.FromVectorImage(Vector("Icons/"+icon));
            parent.Add(glyph);
        }

        // Comando interno: depois de uma ação, um orb temporário espera mais para fechar,
        // para o jogador ver o resultado. Enter ou Espaço acionam com foco de teclado.
        private VisualElement OrbCommand(Orb orb,VisualElement parent,string icon,string title,Action action,Func<bool> on=null)
        {
            void Run()
            {
                action();
                orb.HoldUntil=Time.unscaledTime+ActionHold;
                if(!orb.Pinned && orb.CloseAt>0)orb.CloseAt=Mathf.Max(orb.CloseAt,orb.HoldUntil);
            }
            var button=Command(parent,icon,title,Run,on);
            button.focusable=false;
            button.RegisterCallback<KeyDownEvent>(e=>{
                if(e.keyCode==KeyCode.Return || e.keyCode==KeyCode.KeypadEnter || e.keyCode==KeyCode.Space)
                {Run();e.StopPropagation();}
            });
            return button;
        }

        private void Expand(Orb orb,bool pinned)
        {
            orb.Open=true;
            orb.Pinned|=pinned;
            orb.OpenAt=orb.CloseAt=-1;
        }

        private void Collapse(Orb orb)
        {
            orb.Open=orb.Pinned=false;
            orb.OpenAt=orb.CloseAt=orb.HoldUntil=-1;
        }

        private bool AnyOrbOpen=>cameraOrb.Open || timeOrb.Open || settingsOpen || modalOpen;

        // Esc ou clique no mapa: recolhe tudo. O clique no mapa não é consumido.
        private void CollapseOrbs()
        {
            Collapse(cameraOrb);
            Collapse(timeOrb);
            settingsOpen=false;
            CancelModal();
        }

        private void TickOrbs()
        {
            clock.Advance(Time.unscaledDeltaTime);
            float now=Time.unscaledTime;
            foreach(var orb in new[]{cameraOrb,timeOrb})
            {
                if(!orb.Open && orb.OpenAt>0 && now>=orb.OpenAt){if(orb.Hover)Expand(orb,false);orb.OpenAt=-1;}
                if(orb.Open && !orb.Pinned && !orb.Hover && orb.CloseAt>0 && now>=orb.CloseAt)Collapse(orb);
            }
            TickSettings(now);
        }

        // Conteúdo oculto não recebe clique nem foco.
        private void Conceal(Orb orb,bool open)
        {
            SetPicking(orb.Content,open);
            foreach(var child in orb.Content.Query<VisualElement>(className:"command").ToList())child.focusable=open;
        }

        private void SyncOrbs()
        {
            foreach(var orb in new[]{cameraOrb,timeOrb})
            {
                if(orb.Root==null || orb.Root.ClassListContains("open")==orb.Open)continue;
                orb.Root.EnableInClassList("open",orb.Open);
                if(orb.Open && orb.Width>0)orb.Root.style.width=orb.Width;
                else if(!orb.Open)orb.Root.style.width=StyleKeyword.Null;
                Conceal(orb,orb.Open);
                if(orb.Open && popupSource==orb.Root)Fade(popup,false);
            }
            string time=clock.Now.ToString("HH:mm",Culture);
            if(time!=clockShown)
            {
                clockShown=time;
                clockTime.text=time;
                clockDate.text=ClockDate();
            }
            // Tempo recolhido: pausa e 2×/3× em ciano com anel; 1× neutro.
            timeOrb.Root.EnableInClassList("active",clock.Speed!=1 && !timeOrb.Open);
            string state=clock.Speed.ToString();
            if(state!=glyphShown)
            {
                glyphShown=state;
                bool paused=clock.Speed==0;
                speedIcon.style.display=paused?DisplayStyle.Flex:DisplayStyle.None;
                speedGlyph.style.display=paused?DisplayStyle.None:DisplayStyle.Flex;
                if(paused)speedIcon.style.backgroundImage=Background.FromVectorImage(Vector("Icons/pause"));
                else speedGlyph.text=clock.Speed+"×";
            }
            SyncSettings();
        }
    }
}
