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
            bool same=next.Kind==selected.Kind && (next.Kind==PickKind.Road?next.RoadId==selected.RoadId:next.NodeId==selected.NodeId);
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
            switch(selected.Kind)
            {
                case PickKind.Node:
                    title=L("Node","Nó")+" #"+selected.NodeId;
                    lines.Add(ShapeOf(selected.Arms));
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
                    lines.Add(Meters(road.Path.Length)+L(" long  ·  "," de extensão  ·  ")+Meters(road.Path.Width)+L(" wide"," de largura"));
                    lines.Add(L("Segment ","Segmento ")+(selected.Span+1)+L(" of "," de ")+road.Path.Spans.Count+"  ·  "+
                        L("station ","estaca ")+Meters(selected.Station));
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

        private IReadOnlyList<JunctionLayout.Arm> JunctionArms(long node)
        {
            foreach(var pair in book.Layout.Nodes)if(pair.Key==node)return pair.Value;
            return null;
        }

        // Cartão no canto esquerdo, abaixo da câmera. Retorna true se o ponteiro está sobre ele.
        private bool SelectionCard(Vector2 mouse)
        {
            RefreshSelection();
            if(selected.IsEmpty || drawing)return false;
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
            w=Mathf.Clamp(w,240,400);
            string action=selected.Kind==PickKind.Road?L("Split here","Dividir aqui"):
                selected.Kind==PickKind.Node && selected.Arms==2 && mergeOk?L("Merge roads","Fundir vias"):null;
            float h=48+lines.Count*22+(action!=null?44:0);
            var box=new Rect(14,74,w,h);
            GUI.Box(box,GUIContent.none,caption);
            GUI.Label(new Rect(box.x+14,box.y+8,box.width-56,28),title,head);
            for(int i=0;i<lines.Count;i++)
                GUI.Label(new Rect(box.x+14,box.y+38+i*22,box.width-24,22),lines[i],body);
            if(action!=null && Item(new Rect(box.x+10,box.yMax-46,124,36),null,action,false,true,true))
            {
                if(selected.Kind==PickKind.Road)SplitHere();else MergeHere();
                return box.Contains(mouse);
            }
            if(Item(new Rect(box.xMax-38,box.y+7,30,30),null,"×",false,true,true))ClearSelection();
            var road=SelectedRoad();
            if(road!=null && !JunctionLayout.Straight(road.Path) &&
                Item(new Rect(box.xMax-112,box.y+7,70,30),null,L("Straighten","Retificar"),false,true,true))Straighten();
            return box.Contains(mouse);
        }

        private void DrawSelection()
        {
            if(selected.IsEmpty || drawing || shapingRoad!=0 || Event.current.type!=EventType.Repaint)return;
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
                    var path=road.Path;
                    double a=book.Layout.Trim(road.Id,true),b=book.Layout.Trim(road.Id,false);
                    JunctionLayout.FillSections(path,a,b,selectionRows);
                    var left=new List<Point>();var right=new List<Point>();
                    foreach(var row in selectionRows){left.Add(row.left);right.Add(row.right);}
                    Path(left,false,1.4f);Path(right,false,1.4f);
                    var bands=book.Bands(road.ProfileId);
                    if(bands!=null && selected.Band>=0)
                    {
                        // Bordas da faixa escolhida, restritas ao segmento selecionado.
                        double before=0;
                        for(int i=0;i<selected.Band;i++)before+=bands[i].width;
                        double f0=before/path.Width,f1=(before+bands[selected.Band].width)/path.Width;
                        var span=path.Spans[selected.Span];
                        double from=Math.Max(a,path.DistanceAt(span.From)),to=Math.Min(path.Length-b,path.DistanceAt(span.To));
                        var e0=new List<Point>();var e1=new List<Point>();
                        foreach(var row in selectionRows)
                        {
                            if(row.distance<from-1e-9 || row.distance>to+1e-9)continue;
                            var across=row.right-row.left;
                            e0.Add(row.left+across*f0);e1.Add(row.left+across*f1);
                        }
                        foreach(double d in new[]{from,to})
                        {
                            var s=JunctionLayout.Section(path,d);
                            var across=s.right-s.left;
                            var p0=s.left+across*f0;var p1=s.left+across*f1;
                            if(d==from){e0.Insert(0,p0);e1.Insert(0,p1);}else{e0.Add(p0);e1.Add(p1);}
                        }
                        Path(e0,false,2.6f);Path(e1,false,2.6f);
                        // Ponto de divisão sobre o eixo.
                        Marker(path.At(path.Project(selectedAt)),13,Cyan);
                        Stroke(ScreenPoint(e0[0]),ScreenPoint(e1[0]),line,2.6f);
                        Stroke(ScreenPoint(e0[e0.Count-1]),ScreenPoint(e1[e1.Count-1]),line,2.6f);
                    }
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
