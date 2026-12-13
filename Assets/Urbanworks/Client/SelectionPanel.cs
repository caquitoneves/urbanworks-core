using System;
using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    // Seleção contextual fora da ferramenta de desenho. A seleção guarda identidades;
    // a cada revisão da rede ela é consultada de novo e some se o alvo deixou de existir.
    public sealed partial class SketchView
    {
        private NetworkPick selected;
        private string reviewTitle;
        private void ReviewRoad(bool remove)
        {
            proposal=remove?book.RemoveRoad(selected.RoadId,out actionNote):
                book.ChangeProfile(selected.RoadId,profiles[profile].id,out actionNote);
            if(proposal==null){actionNote=LocalMessage(actionNote);return;}
            actionNote=null;
            reviewTitle=remove?L("Remove","Remover"):L("Profile","Perfil");
            frozen=true;
            RenderProposal();
        }
        private Point selectedAt;
        private GUIStyle cardHead,cardBody;
        // Diagnóstico de fusão do nó selecionado, recalculado só quando a rede muda.
        private string mergeNote,actionNote;
        private bool mergeOk;
        private long noteRevision=-1,noteNode;
        private readonly List<(Point left,Point right,double distance)> selectionRows=new List<(Point,Point,double)>();

        private double PixelRadius(Vector2 pixel,float pixels)
        {
            var raw=Project(pixel);
            return Math.Max((Project(pixel+Vector2.right*pixels)-raw).Length,(Project(pixel+Vector2.up*pixels)-raw).Length);
        }

        private void Select(Vector2 pixel)
        {
            actionNote=null;
            selectedAt=Project(pixel);
            selected=book.Pick(selectedAt,PixelRadius(pixel,14));
        }

        private void ClearSelection(){selected=default;actionNote=null;}

        private void DeleteSelection()
        {
            if(selected.Kind==PickKind.Road){ReviewRoad(true);return;}
            if(selected.Kind!=PickKind.Arc)return;
            IEnumerable<(long,long)> keys=groupArcs.Count!=0?groupArcs:
                new[]{(selected.NodeId,selected.ArcId)};
            var change=book.RemoveArcs(keys,out string reason);
            if(change==null || !book.Commit(change)){actionNote=LocalMessage(reason);return;}
            ClearSelection();groupArcs.Clear();Bake();
        }

        private void MergeDiagnosis()
        {
            if(noteRevision==book.Revision && noteNode==selected.NodeId)return;
            noteRevision=book.Revision;noteNode=selected.NodeId;
            if(book.Degree(selected.NodeId)==0)
            {mergeOk=false;mergeNote=L("Internal passage of a single road","Passagem interna de uma única via");return;}
            var change=book.Merge(selected.NodeId,out string why);
            mergeOk=change!=null;
            if(!mergeOk){mergeNote=LocalMessage(why);return;}
            foreach(var pair in change.Replaced)
                mergeNote=L("Roads #","Vias #")+pair.Value+L(" and #"," e #")+pair.Key+L(" can merge; #"," podem ser fundidas; fica a #")+pair.Value+L(" stays","");
        }

        // Divide no ponto clicado e seleciona o novo nó; a operação é desfeita por Desfazer.
        private void SplitHere()
        {
            var change=book.Split(selected.RoadId,selectedAt,out string why);
            if(change==null || !book.Commit(change)){actionNote=LocalMessage(why);return;}
            Bake();
            long node=change.After[0].EndId;
            if(book.TryNode(node,out var at)){selectedAt=at;selected=book.Pick(at,1e-6);}
            actionNote=null;
        }

        private void ReverseHere()
        {
            var at=selectedAt;
            var change=book.Reverse(selected.RoadId,out string why);
            if(change==null || !book.Commit(change)){actionNote=LocalMessage(why);return;}
            Bake();
            selectedAt=at;
            selected=book.Pick(selectedAt,0);
            actionNote=null;
        }

        private void MergeHere()
        {
            var change=book.Merge(selected.NodeId,out string why);
            if(change==null || !book.Commit(change)){actionNote=LocalMessage(why);return;}
            Bake();
            var at=selected.Location;
            selectedAt=at;selected=book.Pick(at,0);
            actionNote=null;
        }

        private void RefreshSelection()
        {
            if(selected.IsEmpty || selected.Revision==book.Revision)return;
            if(selected.Kind==PickKind.Node)
            {
                if(!book.TryNode(selected.NodeId,out var at)){ClearSelection();return;}
                var again=book.Pick(at,1e-6);
                selected=again.Kind==PickKind.Node && again.NodeId==selected.NodeId?again:default;
                selectedAt=at;
                return;
            }
            var kept=selected.Kind==PickKind.Road?book.Road(selected.RoadId):null;
            if(kept!=null)
            {
                // A via editada continua selecionada: reposiciona o ponto na mesma faixa.
                var path=kept.Path;
                double t=path.Project(selectedAt);
                selectedAt=path.At(t)+path.TangentAt(t).Left*selected.Offset;
            }
            var next=book.Pick(selectedAt,0);
            bool same=next.Kind==selected.Kind && next.ArcId==selected.ArcId && (next.Kind==PickKind.Road?next.RoadId==selected.RoadId:next.NodeId==selected.NodeId);
            selected=same?next:default;
        }

        private string BandName(string kind)
        {
            switch(kind)
            {
                case "Sidewalk":return L("Sidewalk","Calçada");
                case "TravelLane":return L("Travel lane","Faixa de rolamento");
                case "Median":return L("Median","Canteiro central");
                case "BikeLane":return L("Bike lane","Ciclofaixa");
                case "BusLane":return L("Bus lane","Faixa de ônibus");
                case "Parking":return L("Parking lane","Faixa de estacionamento");
                case "Verge":return L("Planting strip","Faixa verde");
                case "Shoulder":return L("Shoulder","Acostamento");
                case "Barrier":return L("Barrier","Barreira");
                case "TurnLane":return L("Center turn lane","Faixa de conversão");
                default:return kind ?? "—";
            }
        }

        private string Meters(double value)=>value.ToString("0.#",CultureInfo.InvariantCulture).Replace('.',portuguese?',':'.')+" m";

        private string ShapeOf(int arms)=>arms<=1?L("Dead end","Ponta livre"):arms==2?L("Continuation","Continuidade"):
            arms==3?L("T junction","Interseção em T"):arms==4?L("Crossroads","Interseção em X"):arms+L("-arm junction"," braços");

        private List<string> Describe(out string title)
        {
            var lines=new List<string>();
            title="";
            if(selected.NodeId!=0 && selected.Arms>=3)
            {
                int count=0;
                foreach(var arm in book.Layout.ArmsAt(selected.NodeId))
                    if(book.Layout.Crossing(arm.Road.Id,arm.Start)!=null)count++;
                lines.Add(L("Crosswalks ","Travessias ")+count+" / "+selected.Arms);
            }
            switch(selected.Kind)
            {
                case PickKind.Node:
                    title=L("Node","Nó")+" #"+selected.NodeId;
                    lines.Add(ShapeOf(selected.Arms));
                    lines.Add(L("Drag the node to preview a move","Arraste o nó para prever o deslocamento"));
                    lines.Add("X "+Meters(selected.Location.X)+"  ·  Z "+Meters(selected.Location.Z));
                    if(selected.Arms>=2){MergeDiagnosis();lines.Add(mergeNote);}
                    if(actionNote!=null)lines.Add(actionNote);
                    break;
                case PickKind.Junction:
                {
                    title=ShapeOf(selected.Arms)+"  ·  "+L("node","nó")+" #"+selected.NodeId;
                    string part=selected.RoadId==0?
                        (selected.BandKind=="Sidewalk"?L("Corner sidewalk","Calçada da esquina"):L("Shared pavement","Leito comum")):
                        BandName(selected.BandKind)+L(" at the mouth of road #"," na boca da via #")+selected.RoadId;
                    lines.Add(part);
                    var arms=JunctionArms(selected.NodeId);
                    if(arms!=null)
                    {
                        double smallest=Math.PI;
                        for(int i=0;i<arms.Count;i++)smallest=Math.Min(smallest,arms[i].GapTo(arms[(i+1)%arms.Count]));
                        var patch=arms[0].Patch;
                        lines.Add(L("Smallest angle ","Menor ângulo ")+Number(smallest*180/Math.PI)+"°"+
                            (patch!=null?"  ·  "+Number(patch.Area)+" m²":""));
                    }
                    break;
                }
                case PickKind.Road:
                {
                    var road=book.Road(selected.RoadId);
                    if(road==null)break;
                    var preset=Array.Find(profiles,p=>p.id==road.ProfileId);
                    title=(preset!=null?NameOf(preset):road.ProfileId)+"  ·  #"+road.Id;
                    // A unidade apresentada é a via entre junções; segmentos internos ficam ocultos.
                    var chain=book.Stretch(road.Id);
                    double total=StretchMeasure(chain,out double station,out bool bounded);
                    lines.Add(Meters(total)+(bounded?L(" between junctions  ·  "," entre junções  ·  "):L(" long  ·  "," de extensão  ·  "))+
                        Meters(road.Path.Width)+L(" wide"," de largura"));
                    lines.Add(L("Station ","Estaca ")+Meters(station)+(chain.Count>1?"  ·  "+chain.Count+L(" parts"," partes"):""));
                    var bands=book.Bands(road.ProfileId);
                    if(bands!=null && selected.Band>=0)
                    {
                        var band=bands[selected.Band];
                        string line=BandName(band.kind)+"  ·  "+Meters(band.width);
                        if(band.direction=="Forward")line+=L("  ·  with the drawing direction","  ·  no sentido do traçado");
                        else if(band.direction=="Backward")line+=L("  ·  against the drawing direction","  ·  contra o sentido do traçado");
                        lines.Add(line);
                    }
                    double r=road.Path.MinimumRadius;
                    if(!double.IsInfinity(r))lines.Add(L("Min radius ","Raio mínimo ")+Meters(r));
                    lines.Add(L("Drag the handle to bend the road","Arraste a alça para curvar a via"));
                    if(actionNote!=null)lines.Add(actionNote);
                    break;
                }
            }
            return lines;
        }

        // Extensão do trecho entre junções e estaca do ponto escolhido ao longo dele,
        // respeitando o sentido de cada via interna.
        private double StretchMeasure(List<PhysicalRoad> chain,out double station,out bool bounded)
        {
            double total=0;station=selected.Station;
            long first=0,last=0;
            for(int i=0;i<chain.Count;i++)
            {
                var road=chain[i];
                long entry;
                if(i>0)entry=chain[i-1].StartId==road.StartId || chain[i-1].EndId==road.StartId?road.StartId:road.EndId;
                else if(chain.Count>1)entry=chain[1].StartId==road.StartId || chain[1].EndId==road.StartId?road.EndId:road.StartId;
                else entry=road.StartId;
                if(i==0)first=entry;
                if(i==chain.Count-1)last=road.StartId==entry?road.EndId:road.StartId;
                if(road.Id==selected.RoadId)
                    station=total+(road.StartId==entry?selected.Station:road.Path.Length-selected.Station);
                total+=road.Path.Length;
            }
            // "Entre junções" só quando as duas extremidades são junções (inclui esquina em L).
            bounded=book.Degree(first)>=2 && book.Degree(last)>=2;
            return total;
        }

        private IReadOnlyList<JunctionLayout.Arm> JunctionArms(long node)
        {
            return book.Layout.ArmsAt(node);
        }

        // Cartão no canto esquerdo, abaixo da câmera. Retorna true se o ponteiro está sobre ele.
        private bool SelectionCard(Vector2 mouse)
        {
            RefreshSelection();
            if(!drawing && !displaced && selected.Kind==PickKind.PerimeterNode && groupArcs.Count==0)
            {
                var card=new Rect(16,80,280,54);
                GUI.Box(card,L("Perimeter node #","Nó do anel #")+selected.NodeId+"   ·   "+selected.Arms+L(" links"," ligações"),caption);
                return card.Contains(mouse);
            }
            if(!drawing && !displaced && (selected.Kind==PickKind.Arc || groupArcs.Count!=0))
            {SelectionPill(mouse);return ArcCard(mouse);}
            if(!drawing && !displaced && selected.Kind==PickKind.Road)SelectionPill(mouse);
            if(selected.IsEmpty || drawing || displaced)return false;
            var lines=Describe(out string title);
            if(lines.Count==0){ClearSelection();return false;}
            if(cardHead==null)
            {
                cardHead=new GUIStyle(normal){alignment=TextAnchor.MiddleLeft,fontStyle=FontStyle.Bold};
                cardBody=new GUIStyle(caption){alignment=TextAnchor.MiddleLeft,wordWrap=false};
                cardBody.normal.background=cardBody.hover.background=null;
            }
            var head=cardHead;var body=cardBody;
            // A largura acompanha o texto mais longo, limitada para não invadir o centro da tela.
            var curved=SelectedRoad();
            float w=head.CalcSize(new GUIContent(title)).x+(curved!=null && !JunctionLayout.Straight(curved.Path)?150:70);
            foreach(var text in lines)w=Mathf.Max(w,body.CalcSize(new GUIContent(text)).x+36);
            if(selected.Kind==PickKind.Road)w=Mathf.Max(w,272);
            w=Mathf.Clamp(w,240,400);
            string action=selected.Kind==PickKind.Road?L("Split here","Dividir aqui"):
                selected.Kind==PickKind.Node && selected.Arms==2 && mergeOk?L("Merge roads","Fundir vias"):null;
            string reverse=selected.Kind==PickKind.Road?L("Reverse direction","Inverter sentido"):null;
            float h=48+lines.Count*22+(action!=null?44:0)+(curved!=null?42:0);
            var box=new Rect(14,74,w,h);
            if(Event.current.type==EventType.Repaint)
            {
                var extent=GUI.matrix.MultiplyPoint3x4(new Vector3(box.xMax,box.yMax,0));
                pillRects.Add(Rect.MinMaxRect(0,68,extent.x+4,extent.y+4));
            }
            GUI.Box(box,GUIContent.none,caption);
            GUI.Label(new Rect(box.x+14,box.y+8,box.width-56,28),title,head);
            for(int i=0;i<lines.Count;i++)
                GUI.Label(new Rect(box.x+14,box.y+38+i*22,box.width-24,22),lines[i],body);
            if(action!=null && selected.Kind==PickKind.Road)
            {
                if(Item(new Rect(box.x+10,box.yMax-88,112,36),null,L("Remove #","Remover #")+curved.Id,false,true,true))
                {ReviewRoad(true);return true;}
                if(Item(new Rect(box.x+130,box.yMax-88,132,36),null,L("Apply ","Aplicar ")+ProfileWidth(profiles[profile].width)+" m",
                    false,curved.ProfileId!=profiles[profile].id,true))
                {ReviewRoad(false);return true;}
                if(Item(new Rect(box.x+10,box.yMax-46,112,36),null,action,false,true,true))
                {SplitHere();return box.Contains(mouse);}
                if(Item(new Rect(box.x+130,box.yMax-46,132,36),null,reverse,false,true,true))
                {ReverseHere();return box.Contains(mouse);}
            }
            else if(action!=null && Item(new Rect(box.x+10,box.yMax-46,124,36),null,action,false,true,true))
            {
                MergeHere();
                return box.Contains(mouse);
            }

            if(Item(new Rect(box.xMax-38,box.y+7,30,30),null,"×",false,true,true))ClearSelection();
            var road=SelectedRoad();
            if(road!=null && !JunctionLayout.Straight(road.Path) &&
                Item(new Rect(box.xMax-112,box.y+7,70,30),null,L("Straighten","Retificar"),false,true,true))Straighten();
            return box.Contains(mouse);
        }

        private bool SelectionPill(Vector2 mouse)
        {
            var anchor=ScreenPoint(selected.Location);
            float w=236,h=44;
            var box=new Rect(Mathf.Clamp(anchor.x+18,8,Screen.width-w-8),
                Mathf.Clamp(anchor.y-h*.5f,72,Screen.height-h-8),w,h);
            GUI.Box(box,GUIContent.none,caption);
            if(Item(new Rect(box.x+8,box.y+6,118,32),null,
                L("Bulldoze (Del)","Demolir (Del)"),false,true,true))
            {DeleteSelection();return true;}
            if(Item(new Rect(box.x+132,box.y+6,96,32),null,
                L("Undo (Ctrl+Z)","Desfazer (Ctrl+Z)"),false,book.CanUndo,true))
            {UndoNetwork(false);return true;}
            return box.Contains(mouse);
        }

        private bool ArcCard(Vector2 mouse)
        {
            bool several=groupArcs.Count!=0;
            var box=new Rect(16,80,314,string.IsNullOrEmpty(actionNote)?106:142);
            GUI.Box(box,GUIContent.none,caption);
            string label;
            if(several)label=groupArcs.Count+L(" circular segments"," arcos selecionados");
            else
            {
                var ring=book.Layout.CircleAt(selected.NodeId);
                label=L("Ring #","Anel #")+selected.NodeId+"  /  "+L("Arc ","Arco ")+selected.ArcId+"   ·   "+(ring.Graph.Arcs[selected.ArcId].Sweep*180/System.Math.PI).ToString("0.##")+"°   ·   R "+Meters(ring.Radius);
            }
            GUI.Label(new Rect(box.x+8,box.y+5,298,35),label,normal);
            if(!string.IsNullOrEmpty(actionNote))GUI.Label(new Rect(box.x+6,box.y+39,302,36),actionNote,normal);
            var old=GUI.color;GUI.color=Coral;
            var removeBox=new Rect(box.x+9,box.yMax-55,several?186:110,42);
            GUI.DrawTexture(new Rect(removeBox.x+4,removeBox.y+11,3,20),Texture2D.whiteTexture);
            bool remove=GUI.Button(removeBox,L("Remove arc","Remover arco")+(several?" × "+groupArcs.Count:""),normal) && !groupDown;
            GUI.color=old;
            if(!several && Item(new Rect(box.x+121,box.yMax-55,78,42),null,L("Split","Dividir"),false,true,true))
            {
                var split=book.SplitArc(selected.NodeId,selected.ArcId,selectedAt,out string why);
                if(split!=null && book.Commit(split)){ClearSelection();Bake();}
                else actionNote=LocalMessage(why);
                return true;
            }
            if(remove)
            {
                IEnumerable<(long,long)> keys=several?groupArcs:new[]{(selected.NodeId,selected.ArcId)};
                var change=book.RemoveArcs(keys,out string reason);
                if(change!=null && book.Commit(change)){ClearSelection();groupArcs.Clear();Bake();}
                else actionNote=LocalMessage(reason);
                return true;
            }
            if(Item(new Rect(box.x+202,box.yMax-55,102,42),null,L("Clear","Limpar"),false,true,true))
            {ClearSelection();groupArcs.Clear();}
            return box.Contains(mouse);
        }

        private void HighlightArc(long node,long id)
        {
            var ring=book.Layout.CircleAt(node);
            if(ring==null || !ring.Graph.Arcs.TryGetValue(id,out var arc))return;
            var center=ring.Center.Value;
            var glow=new Color(.02f,.66f,1,.38f);
            Vector2 At(double t,double r)=>ScreenPoint(ring.At(center,arc.Start+t*arc.Sweep,r));
            void Edge(Vector2 a,Vector2 b){Stroke(a,b,glow,6);Stroke(a,b,Cyan,2);}
            for(int i=0;i<32;i++)
            {
                double a=i/32d,b=(i+1)/32d;
                Edge(At(a,ring.Inner),At(b,ring.Inner));Edge(At(a,ring.Outer),At(b,ring.Outer));
            }
            Edge(At(0,ring.Inner),At(0,ring.Outer));Edge(At(1,ring.Inner),At(1,ring.Outer));
        }

        private void DrawSelection()
        {
            if(selected.IsEmpty || drawing || shapingRoad!=0 || Event.current.type!=EventType.Repaint)return;
            if(selected.Kind==PickKind.PerimeterNode){Marker(selected.Location,28,Cyan);return;}
            if(selected.Kind==PickKind.Arc){HighlightArc(selected.NodeId,selected.ArcId);return;}
            var glow=new Color(.02f,.66f,1,.34f);
            var line=new Color(.62f,.96f,1);
            void Path(IReadOnlyList<Point> points,bool closed,float width=2)
            {
                for(int i=1;i<points.Count+(closed?1:0);i++)
                {
                    var a=ScreenPoint(points[i-1]);var b=ScreenPoint(points[i%points.Count]);
                    Stroke(a,b,glow,width+5);
                    Stroke(a,b,line,width);
                }
            }
            switch(selected.Kind)
            {
                case PickKind.Node:
                    Marker(selected.Location,30,Cyan);
                    break;
                case PickKind.Junction:
                {
                    var arms=JunctionArms(selected.NodeId);
                    var patch=arms?[0].Patch;
                    if(patch==null)break;
                    JunctionPatch.CornerSample corner=null;
                    if(selected.RoadId==0 && selected.BandKind=="Sidewalk")
                        foreach(var c in patch.Corners)if(Contains(c,selectedAt))corner=c;
                    if(corner==null)Path(patch.Contour,true,1.6f);
                    else
                    {
                        // Somente o passeio escolhido: meio-fio, borda externa e as duas bocas.
                        Path(corner.Curb,false,2.6f);Path(corner.Back,false,2.6f);
                        Stroke(ScreenPoint(corner.Curb[0]),ScreenPoint(corner.Back[0]),line,2.6f);
                        int k=corner.Curb.Length-1;
                        Stroke(ScreenPoint(corner.Curb[k]),ScreenPoint(corner.Back[k]),line,2.6f);
                        break;
                    }
                    Marker(selected.Location,20,Cyan);
                    break;
                }
                case PickKind.Road:
                {
                    var road=book.Road(selected.RoadId);
                    if(road==null)break;
                    // Quadro de calçada a calçada em toda a via entre junções.
                    var chain=book.Stretch(road.Id);
                    for(int i=0;i<chain.Count;i++)
                    {
                        var piece=chain[i];
                        double a=book.Layout.Trim(piece.Id,true),b=book.Layout.Trim(piece.Id,false);
                        JunctionLayout.FillSections(piece.Path,a,b,selectionRows);
                        var left=new List<Point>();var right=new List<Point>();
                        foreach(var row in selectionRows){left.Add(row.left);right.Add(row.right);}
                        Path(left,false,3f);Path(right,false,3f);
                        // Tampa só nas extremidades do trecho, não nos nós de continuidade.
                        bool Outer(long node)=>chain.Count==1 || (i==0 || i==chain.Count-1) &&
                            !(i>0 && (chain[i-1].StartId==node || chain[i-1].EndId==node)) &&
                            !(i<chain.Count-1 && (chain[i+1].StartId==node || chain[i+1].EndId==node));
                        void Cap(int k)
                        {
                            Stroke(ScreenPoint(left[k]),ScreenPoint(right[k]),glow,8);
                            Stroke(ScreenPoint(left[k]),ScreenPoint(right[k]),line,3f);
                        }
                        if(Outer(piece.StartId))Cap(0);
                        if(Outer(piece.EndId))Cap(left.Count-1);
                    }
                    // Ponto de divisão sobre o eixo, exatamente onde o jogador clicou.
                    Marker(road.Path.At(road.Path.Project(selectedAt)),13,Cyan);
                    break;
                }
            }
        }

        private static bool Contains(JunctionPatch.CornerSample c,Point p)
        {
            // Polígono do passeio: meio-fio de ida e borda externa de volta.
            bool inside=false;
            var ring=new List<Point>(c.Curb);
            for(int i=c.Back.Length-1;i>=0;i--)ring.Add(c.Back[i]);
            for(int i=0,j=ring.Count-1;i<ring.Count;j=i++)
                if((ring[i].Z>p.Z)!=(ring[j].Z>p.Z) &&
                    p.X<(ring[j].X-ring[i].X)*(p.Z-ring[i].Z)/(ring[j].Z-ring[i].Z)+ring[i].X)inside=!inside;
            return inside;
        }
    }
}
