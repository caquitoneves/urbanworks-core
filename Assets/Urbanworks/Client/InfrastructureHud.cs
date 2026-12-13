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
            drawing=ringTool=hideDraft=orbitMode=catalogOpen=false;
            ClearGroup();ClearSelection();ResetDraft();
        }

        private string CategoryName(Category c)=>c switch
        {
            Category.Infrastructure=>L("Infrastructure","Infraestrutura"),
            Category.Government=>L("Government","Governo"),
            Category.Operations=>L("Operations","Operações"),
            Category.Analytics=>L("Analytics","Análises"),
            _=>""
        };

        private bool ContextDock(float width,float height,Vector2 mouse)
        {
            if(category==Category.None)return false;
            var box=new Rect(width/2-205,height-67,410,54);
            GUI.Box(box,GUIContent.none,caption);
            string info=category==Category.Government?L("Municipal policies · Planned","Políticas municipais · Em breve"):
                category==Category.Operations?L("Traffic management · Planned","Gestão de tráfego · Em breve"):
                book.Count+L(" roads  /  "," vias  /  ")+book.Layout.Rings.Count+L(" roundabouts"," rotatórias");
            GUI.Label(box,CategoryName(category)+"    ·    "+info,normal);
            return box.Contains(mouse);
        }
        private int family;
        private readonly List<int> shortcuts=new List<int>();
        private readonly Dictionary<string,Texture2D> icons=new Dictionary<string,Texture2D>();
        private readonly string[] families={"Local","Collector","Arterial","Highway"};
        private string tip;
        private string L(string en,string pt)=>portuguese?pt:en;
        private static string Number(double value)=>Math.Round(value,MidpointRounding.AwayFromZero).ToString("0",CultureInfo.InvariantCulture);
        private string ProfileWidth(double value)=>value.ToString("0.#",CultureInfo.InvariantCulture).Replace('.',portuguese?',':'.');

        private void PrepareHud()
        {
            var face=Resources.Load<Font>("UrbanHud/Figtree");
            if(face)normal.font=active.font=caption.font=face;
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
                case "Perfis em linha exigem transição explícita":return "These profiles require an explicit transition";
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
                default:return value;
            }
        }

        private bool Item(Rect r,string icon,string name,bool selected=false,bool enabled=true,bool show=false)
        {
            bool over=r.Contains(Event.current.mousePosition);
            if(over)tip=name;
            bool prior=GUI.enabled;
            GUI.enabled=prior && enabled;
            bool pressed=GUI.Button(r,GUIContent.none,selected && enabled?active:normal);
            GUI.enabled=prior;
            var old=GUI.color;
            GUI.color=selected && enabled?new Color(.025f,.13f,.18f):enabled?Color.white:new Color(.87f,.90f,.94f,.52f);
            if(icon!=null)
            {
                if(!icons.TryGetValue(icon,out var texture))
                    icons[icon]=texture=Resources.Load<Texture2D>("UrbanHud/"+icon);
                if(texture)GUI.DrawTexture(new Rect(show?r.x+9:r.center.x-11,r.center.y-11,22,22),texture);
                else show=true;
            }
            if(show)
            {
                if(icon!=null)r.xMin+=27;
                GUI.Label(r,name,normal);
            }
            GUI.color=old;
            return enabled && pressed;
        }

        private void Choose(int index)
        {
            if(index!=profile) ResetDraft();
            profile=index;
            if(ringTool)ApplyRingProfile(index);
            shortcuts.Remove(index);
            shortcuts.Insert(0,index);
            if(shortcuts.Count>2)shortcuts.RemoveAt(2);
            catalogOpen=false;
        }

        private void DrawCatalogDrawer(Rect rect,Vector2 mouse)
        {
            GUI.Box(rect,GUIContent.none,caption);
            string[] labels=portuguese?new[]{"Locais","Coletoras","Arteriais","Rodovias"}:
                new[]{"Local","Collectors","Arterials","Highways"};
            float step=(rect.width-16)/4;
            for(int i=0;i<labels.Length;i++)
                if(Item(new Rect(rect.x+8+i*step,rect.y+8,step-3,34),null,labels[i],i==family,true,true))family=i;
            int count=0,hover=-1;
            Rect anchor=default;
            for(int i=0;i<profiles.Length;i++)
            {
                var p=profiles[i];
                if(p.family!=families[family])continue;
                var r=new Rect(rect.x+8+count++*110,rect.y+51,106,87);
                bool over=r.Contains(mouse);
                if(GUI.Button(r,GUIContent.none,i==profile?active:normal))Choose(i);
                GUI.DrawTexture(new Rect(r.x,r.y,106,66),Thumbnail(p));
                var old=GUI.color;
                GUI.color=i==profile?Color.black:over?Cyan:Color.white;
                GUI.Label(new Rect(r.x,r.y+61,106,24),ProfileWidth(p.width)+" m",normal);
                GUI.color=old;
                if(over){hover=i;anchor=r;}
            }
            if(hover!=hoveredProfile){hoveredProfile=hover;hoverSince=Time.unscaledTime;}
            if(hover>=0 && Time.unscaledTime-hoverSince>.32f)CatalogInfo(profiles[hover],anchor,rect);
        }

        private readonly float[] reveal=new float[4];
        private Category tapped;
        private float showUntil;

        private void Topbar(Rect top,Vector2 mouse)
        {
            GUI.Box(top,GUIContent.none,caption);
            for(int i=0;i<4;i++)
            {
                var c=(Category)(i+1);
                var r=new Rect(top.x+6+i*48,top.y+6,44,40);
                if(Event.current.type==EventType.KeyDown && Event.current.alt &&
                    Event.current.keyCode==(KeyCode)((int)KeyCode.Alpha1+i) && CanSwitch)
                {
                    SwitchCategory(c);tapped=c;showUntil=Time.unscaledTime+.8f;Event.current.Use();
                }
                if(Item(r,c==Category.Government?"Governance":c.ToString(),CategoryName(c),category==c,CanSwitch))
                {SwitchCategory(c);tapped=c;showUntil=Time.unscaledTime+.55f;}
                if(r.Contains(mouse))tip=null;
            }
            if(Event.current.type!=EventType.Repaint)return;
            int hover=-1;
            for(int i=0;i<4;i++)if(new Rect(top.x+6+i*48,top.y+6,44,40).Contains(mouse))hover=i;
            for(int i=0;i<4;i++)
            {
                var c=(Category)(i+1);
                bool show=hover>=0?hover==i:tapped==c && Time.unscaledTime<showUntil;
                reveal[i]=Mathf.MoveTowards(reveal[i],show?1:0,Time.unscaledDeltaTime/(show?.18f:.13f));
                if(reveal[i]<=0 || (hover>=0 && hover!=i))continue;
                float t=1-Mathf.Pow(1-reveal[i],3);
                var old=GUI.color;
                GUI.color=new Color(1,1,1,t);
                string name=CategoryName(c);
                float w=caption.CalcSize(new GUIContent(name)).x+24;
                Pill(new Rect(top.x+28+48*i-w/2-9*(1-t),top.yMax+6,w,30),name);
                GUI.color=old;
            }
        }

        private bool DrawHud(Vector2 pointer)
        {
            tip=null;
            var matrix=GUI.matrix;
            float scale=Mathf.Min(1,Screen.width/820f,Screen.height/410f);
            if(scale<=0)return true;
            GUI.matrix=Matrix4x4.Scale(new Vector3(scale,scale,1));
            float width=Screen.width/scale, height=Screen.height/scale;
            Vector2 mouse=pointer/scale;
            var top=new Rect(width/2-100,14,200,52);
            var language=new Rect(width-74,14,58,52);
            Topbar(top,mouse);
            void Future(float x,float y,string icon,string name)
            {
                Item(new Rect(x,y,42,40),icon,name+L("  ·  Coming soon","  ·  Em breve"),false,false);
            }
            GUI.Box(language,GUIContent.none,caption);
            if(Item(new Rect(language.x+5,20,48,40),null,L("EN","PT"),false,true,true))
            {
                portuguese=!portuguese;
                if(!ringTool){candidate=null;preview.Clear();message="";}
            }

            bool blocked=CameraPanel(mouse)||top.Contains(mouse)||language.Contains(mouse);
            blocked|=SelectionCard(mouse);
            if(category!=Category.Infrastructure){blocked|=ContextDock(width,height,mouse);GUI.matrix=matrix;return blocked;}
            float y=height-60;
            const float size=736;
            var dock=new Rect((width-size)/2,y-7,size,54);
            GUI.Box(dock,GUIContent.none,caption);
            blocked|=dock.Contains(mouse);
            float x=dock.x+7;
            bool available=!groupDown && draggedNode==0 && shapingRoad==0 && ringDrag==0;
            if(Item(new Rect(x,y,96,40),"Road",L("Roads","Vias"),drawing,available,true))
            {
                drawing=!drawing;ringTool=orbitMode=catalogOpen=hideDraft=false;
                ClearSelection();ClearGroup();ResetDraft();
            }
            if(Item(new Rect(x+100,y,130,40),null,"     "+L("Roundabout","Rotatória"),ringTool,available,true))
            {
                if(ringTool)EndCircle(false);else BeginCircle();
            }
            if(Event.current.type==EventType.Repaint)
            {
                var c=new Vector2(x+117,y+20);
                var ink=ringTool?Color.black:Cyan;
                for(int i=0;i<24;i++)
                {
                    Vector2 Dir(int j)=>new Vector2(Mathf.Cos(j*Mathf.PI/12),Mathf.Sin(j*Mathf.PI/12));
                    Stroke(c+Dir(i)*7,c+Dir(i+1)*7,ink,1.6f);
                    if(i%8==0)Stroke(c+Dir(i)*7,c+Dir(i)*11,ink,2);
                }
            }
            Future(x+234,y,"LotsZoning",L("Zones","Zonas"));
            Future(x+278,y,"Transit",L("Transit","Transporte coletivo"));
            Future(x+322,y,"Utilities",L("Utilities","Redes de serviço"));
            Future(x+366,y,"Landscape",L("Landscape","Paisagismo"));
            if(Event.current.type==EventType.Repaint)
                foreach(float offset in new[]{418f,616f})Stroke(new Vector2(x+offset,y+7),new Vector2(x+offset,y+33),new Color(1,1,1,.25f),1);
            if(Item(new Rect(x+428,y,178,40),null,multi?L("Multi-select · ","Seleção múltipla · ")+GroupCount:L("Multi-select","Seleção múltipla"),multi,available,true))
            {
                bool enable=!multi;
                drawing=ringTool=orbitMode=catalogOpen=hideDraft=false;
                ResetDraft();ClearGroup();ClearSelection();multi=enable;
            }
            void History(bool redo)
            {
                bool groupMode=multi;
                ClearGroup();multi=groupMode;ClearSelection();ResetDraft();
                if(redo)book.Redo();else book.Undo();
                Bake();
                if(ringTool)BeginCircle();
            }
            if(Item(new Rect(dock.xMax-96,y,42,40),"Undo",L("Undo","Desfazer"),false,available && book.CanUndo))History(false);
            if(Item(new Rect(dock.xMax-51,y,42,40),"Redo",L("Redo","Refazer"),false,available && book.CanRedo))History(true);
            if(ringTool)blocked|=RingPanel(mouse,width,dock.y);
            if(drawing)
            {
                var bar=new Rect(width/2-216,dock.y-60,432,54);
                GUI.Box(bar,GUIContent.none,caption);
                blocked|=bar.Contains(mouse);
                x=bar.x+7;
                float row=bar.y+7;
                if(Item(new Rect(x,row,40,40),"Plus",L("Road catalog","Catálogo de vias"),catalogOpen))
                    catalogOpen=!catalogOpen;
                for(int i=0;i<shortcuts.Count;i++)
                {
                    int id=shortcuts[i];
                    var p=profiles[id];
                    string label=p.id=="local-mao-dupla"?L("Local","Rua local"):
                        p.id=="avenida-canteiro"?L("Avenue","Avenida"):NameOf(p);
                    var r=new Rect(x+43+99*i,row,96,40);
                    if(Item(r,null,label+"\n"+ProfileWidth(p.width)+" m",profile==id,true,true))
                    {Choose(id);break;}
                    if(r.Contains(mouse))tip=NameOf(p)+"  ·  "+ProfileWidth(p.width)+" m";
                }
                if(Item(new Rect(x+247,row,40,40),"Straight",L("Straight","Reta"),!curve)&&curve)
                {curve=false;ResetDraft();}
                if(Item(new Rect(x+290,row,40,40),"Curve",L("Curve","Curva"),curve)&&!curve)
                {curve=true;ResetDraft();}
                if(Item(new Rect(x+333,row,40,40),"Guides",L("Alignment guides","Guias de alinhamento"),magnet)){magnet=!magnet;ResetInteraction();ClearGuideState();}
                if(Item(new Rect(x+376,row,40,40),"Cancel",L("Cancel preview","Cancelar prévia")))ResetDraft();
                }
            if(!catalogOpen)hoveredProfile=-1;
            if((drawing || ringTool) && catalogOpen)
            {
                var drawer=new Rect(width/2-336,dock.y-216,672,146);
                DrawCatalogDrawer(drawer,mouse);
                blocked|=drawer.Contains(mouse);
                if(Event.current.type==EventType.MouseDown && !drawer.Contains(mouse) && mouse.y<dock.y-60 && !dock.Contains(mouse) && !top.Contains(mouse) && !language.Contains(mouse))
                {catalogOpen=false;blocked=true;Event.current.Use();}
            }
            if(!blocked && !orbitMode && drawing && clicks>0)
                tip=curve && clicks==1?L("Place control point","Marque a alça"):LocalMessage(message);
            if(!ringTool && !string.IsNullOrEmpty(tip) && Event.current.type==EventType.Repaint)
            {
                float w=caption.CalcSize(new GUIContent(tip)).x+24;
                Pill(new Rect(Mathf.Clamp(mouse.x-w/2,6,width-w-6),
                    mouse.y<72?76:Mathf.Min(mouse.y-42,dock.y-38),w,30),tip);
            }
            GUI.matrix=matrix;
            return blocked;
        }
    }
}
