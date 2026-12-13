using System;
using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool ringTool,ringPlaced,ringLocked,restoreJunction;
        private long ringNode,ringDrag;
        private Point ringCenter;
        private Roundabout ringSpec;
        private readonly HashSet<long> ringTips=new HashSet<long>();
        private readonly Dictionary<long,double> ringAngles=new Dictionary<long,double>();
        private readonly SortedDictionary<long,double> ringArms=new SortedDictionary<long,double>();
        private bool SplittingRoad=>ringPlaced && ringNode==0 && book.FindAxis(ringCenter,1e-6,false,out _)!=null;
        private bool RingInvalid=>ringPlaced && proposal==null;

        private void BeginCircle()
        {
            ClearSelection();ClearGroup();ResetDraft();
            drawing=orbitMode=catalogOpen=hideDraft=false;
            ringTool=true;
            ringPlaced=ringLocked=restoreJunction=false;
            ringNode=ringDrag=0;
            ringTips.Clear();ringAngles.Clear();ringArms.Clear();
            ringSpec=new Roundabout(20);
            ApplyRingProfile(profile);
            constructionHintActive=!constructionHintSeen;
            constructionHintUntil=Time.unscaledTime+3;
        }

        private void EndCircle(bool apply)
        {
            if(apply && !book.Commit(proposal))return;
            ringTool=false;
            ringDrag=0;
            ResetDraft();
            if(apply)Bake();
        }

        private void CancelCirclePreview()
        {
            ringPlaced=ringLocked=false;
            ringNode=ringDrag=0;
            ringTips.Clear();ringAngles.Clear();ringArms.Clear();
            ResetDraft();
        }

        private void PreviewCircle()
        {
            ringArms.Clear();
            void Include(long node)
            {
                foreach(var arm in book.Layout.ArmsAt(node))
                {
                    long id=arm.Road.Id;
                    double angle=arm.Angle;
                    if(node!=ringNode && arm.Road.MoveEndpoint(node,ringCenter,out var path,out _))
                    {
                        var dir=path.TangentAt(arm.Start?0:1)*(arm.Start?1:-1);
                        angle=Math.Atan2(dir.Z,dir.X);
                    }
                    ringArms[id]=ringAngles.TryGetValue(id,out double adjusted)?adjusted:angle;
                }
            }
            if(ringNode!=0 && book.Degree(ringNode)>0)Include(ringNode);
            foreach(long tip in ringTips)Include(tip);
            proposal=restoreJunction?book.EditRing(ringNode,ringCenter,null,null,null,out message):
                book.EditRing(ringNode,ringCenter,ringSpec,ringTips,ringAngles,out message);
            RenderProposal();
        }

        private void CommitCircleDirect()
        {
            if(proposal==null || !book.Commit(proposal))return;
            Bake();
            FinishConstructionHint();
            ringPlaced=ringLocked=false;
            ringNode=ringDrag=0;
            ringTips.Clear();ringAngles.Clear();ringArms.Clear();
            ResetDraft();
        }

        private void ApplyRingProfile(int index)
        {
            if(index<0 || index>=profiles.Length)return;
            var preset=profiles[index];
            if(!Roundabout.TryFromProfile(preset.id,preset.elements,ringSpec.Radius,out var configured,out message))
                return;
            ringSpec=configured;
            if(ringPlaced)PreviewCircle();
        }

        private void SetRingRadius(double radius)
        {
            radius=Math.Max(.5,radius);
            if(Math.Abs(radius-ringSpec.Radius)<1e-6)return;
            ringSpec=new Roundabout(radius,ringSpec.Lanes,ringSpec.LaneWidth,
                ringSpec.ProfileId,ringSpec.SidewalkWidth,ringSpec.CurbWidth);
            ringLocked=false;
            if(ringPlaced)PreviewCircle();
        }

        private void RotateEntry(Point target)
        {
            var delta=target-ringCenter;
            if(delta.Length<.01)return;
            double raw=Math.Atan2(delta.Z,delta.X),angle=raw;
            double best=4*Math.PI/180;
            void Compare(Point axis)
            {
                foreach(var line in AlignmentGuides.Lines(ringCenter,axis))
                {
                    var d=line.Direction;
                    double offset=Math.IEEERemainder(Math.Atan2(d.Z,d.X)-raw,Math.PI);
                    if(Math.Abs(offset)>best)continue;
                    best=Math.Abs(offset);angle=raw+offset;
                }
            }
            if(magnet)
            {
                Compare(new Point(1,0));
                foreach(var arm in ringArms)
                    if(arm.Key!=ringDrag)Compare(new Point(Math.Cos(arm.Value),Math.Sin(arm.Value)));
            }
            ringAngles[ringDrag]=angle;
            PreviewCircle();
        }

        private bool RingPanel(Vector2 mouse,float screenWidth,float bottom)
        {
            float w=420,x=(screenWidth-w)*.5f,y=bottom-118;
            var panel=new Rect(x,y,w,112);
            GUI.Box(panel,GUIContent.none,caption);
            Rect Cell(float left,float top,float width)=>new Rect(x+left,y+top,width,32);
            bool Button(float left,float top,float size,string label,bool on=false,bool enabled=true)=>
                Item(Cell(left,top,size),null,label,on,enabled,true);
            var r=ringSpec;
            string hint=restoreJunction?L("Restore standard junction?","Restaurar junção convencional?"):
                !ringPlaced?L("Click a junction or place the center","Clique numa junção ou defina o centro"):
                !ringLocked?L("Move to set radius and click to lock","Mova para ajustar o raio e clique para fixar"):
                L("Adjust the profile or confirm","Ajuste o perfil ou confirme");
            if(SplittingRoad && ringLocked)hint=L("Confirm the split, then add approaches with Roads","Confirme a divisão e adicione acessos com Vias");
            if(RingInvalid)hint=!r.Valid?L("Increase radius or narrow the ring","Aumente o raio ou reduza a largura"):LocalMessage(message);
            GUI.Label(Cell(6,2,408),hint,normal);
            if(Button(6,37,32,"−",false,!restoreJunction))SetRingRadius(r.Radius-1);
            if(Button(38,37,32,"+",false,!restoreJunction))SetRingRadius(r.Radius+1);
            if(Button(70,37,58,"R  "+Meters(r.Radius),!ringLocked,ringPlaced && !restoreJunction))ringLocked=false;
            var preset=Array.Find(profiles,p=>p.id==r.ProfileId);
            string profileLabel=preset==null?L("Legacy profile","Perfil legado"):NameOf(preset);
            if(Button(132,37,150,profileLabel,catalogOpen,!restoreJunction))
                catalogOpen=!catalogOpen;
            GUI.Label(Cell(290,37,55),
                ProfileWidth(r.Width)+" m · "+r.Lanes+(r.Lanes==1?L(" lane"," faixa"):L(" lanes"," faixas")),normal);
            if(Button(350,37,64,L("Guides","Guias"),magnet))magnet=!magnet;
            if(Button(6,74,100,L("Cancel","Cancelar"))){EndCircle(false);return true;}
            if(Button(310,74,104,L("Confirm","Confirmar"),ringLocked && proposal!=null,ringLocked && proposal!=null)){EndCircle(true);return true;}
            return panel.Contains(mouse);
        }

        private void RingInput(Event ev,Vector2 mouse,bool blocked)
        {
            if(orbitMode){CameraGesture(ev,mouse,blocked);return;}
            if(!ringTool)return;
            if(ev.type==EventType.MouseDown && ev.button==1 && !blocked)
            {CancelCirclePreview();ev.Use();return;}
            if(ev.type==EventType.MouseUp && ev.button==0)ringDrag=0;
            if(cameraButton>=0 || ev.type==EventType.ScrollWheel || ev.button!=0)
            {if(CameraGesture(ev,mouse,blocked))return;}
            if(restoreJunction || (ev.type!=EventType.MouseDown && ev.type!=EventType.MouseDrag && ev.type!=EventType.Repaint))return;
            var world=Project(mouse);
            bool click=!blocked && ev.type==EventType.MouseDown && ev.button==0;
            if(ringDrag!=0 && ev.type==EventType.MouseDrag && !blocked){RotateEntry(world);ev.Use();return;}
            var hit=blocked?default:book.Pick(world,PixelRadius(mouse,14));
            long node=hit.NodeId;
            if(hit.Kind==PickKind.PerimeterNode)
                foreach(var pair in book.Layout.Rings)
                    if(pair.Value.Graph.Nodes.ContainsKey(node)){node=pair.Key;break;}
            if(!ringPlaced)
            {
                if(blocked)return;
                foreach(var pair in book.Layout.Isolated)
                {
                    var circle=book.Layout.CircleAt(pair.Key);
                    if((circle.Center.Value-world).Length<=circle.Outer){node=pair.Key;break;}
                }
                bool found=book.Degree(node)>0 || book.Layout.CircleAt(node)!=null;
                var center=found?book.Layout.CircleAt(node)?.Center??book.Layout.ArmsAt(node)[0].Origin:world;
                if(!found && book.FindAxis(world,PixelRadius(mouse,10),true,out var foot)!=null)center=foot;
                if(click)
                {
                    ringNode=found?node:0;ringCenter=center;ringPlaced=true;
                    var saved=book.Layout.CircleAt(ringNode);
                    if(saved!=null)
                    {
                        ringSpec=saved;ringLocked=true;
                        int selected=Array.FindIndex(profiles,p=>p.id==saved.ProfileId);
                        if(selected>=0)profile=selected;
                    }
                    PreviewCircle();
                    if(!found)CommitCircleDirect();
                    ev.Use();
                }
                else if(ev.type==EventType.Repaint)Marker(center,24,Cyan);
                return;
            }
            if(!ringLocked && !blocked)
            {
                double radius=Math.Max(.5,Math.Round((world-ringCenter).Length*10)/10);
                if(radius!=ringSpec.Radius)
                {
                    ringSpec=new Roundabout(radius,ringSpec.Lanes,ringSpec.LaneWidth);
                    PreviewCircle();
                }
                if(click){ringLocked=true;ev.Use();return;}
            }
            if(click)
            {
                foreach(var arm in ringArms)
                {
                    var at=ringSpec.At(ringCenter,arm.Value,ringSpec.Outer);
                    if(Vector2.Distance(ScreenPoint(at),mouse)>13)continue;
                    ringDrag=arm.Key;ev.Use();return;
                }
                if(!SplittingRoad && node!=ringNode && book.Degree(node)==1 && book.Layout.CircleAt(node)==null)
                {
                    long road=book.Layout.ArmsAt(node)[0].Road.Id;
                    if(ringTips.Remove(node))ringAngles.Remove(road);
                    else if(!ringArms.ContainsKey(road))ringTips.Add(node);
                    PreviewCircle();
                }
                ev.Use();return;
            }
            if(ev.type!=EventType.Repaint)return;
            DrawRing();
            if(!blocked && !ringLocked)PointerLabel(mouse,"R "+Meters(ringSpec.Radius));
            if(!blocked && ringLocked && !SplittingRoad && node!=ringNode && book.Layout.CircleAt(node)==null && book.Degree(node)==1 && book.TryNode(node,out var end))Marker(end,22,Cyan);
        }

        private void DrawRing()
        {
            var tint=RingInvalid?Color.red:Cyan;
            Marker(ringCenter,18,tint);
            void Circle(double radius,bool dashed)
            {
                if(radius<=0)return;
                var previous=ScreenPoint(ringSpec.At(ringCenter,0,radius));
                int steps=Math.Clamp((int)Math.Ceiling(Math.PI/Math.Acos(1-Math.Min(1,Alignment.ChordTolerance/radius))),48,1024);
                for(int i=1;i<=steps;i++)
                {
                    var p=ScreenPoint(ringSpec.At(ringCenter,i*Math.PI*2/steps,radius));
                    if(ringSpec.Present((i-.5)*Math.PI*2/steps) && (!dashed || i%2==0))Stroke(previous,p,tint,dashed?1:2);
                    previous=p;
                }
            }
            for(int i=0;i<=ringSpec.Lanes;i++)Circle(ringSpec.Inner+i*ringSpec.LaneWidth,i>0 && i<ringSpec.Lanes);
            Roundabout active=null;
            if(ringNode!=0)
                active=proposal?.PreviewLayout.CircleAt(ringNode)??book.Layout.CircleAt(ringNode);
            else if(proposal!=null)
                foreach(var pair in proposal.PreviewLayout.Rings)
                    if((pair.Value.Center.Value-ringCenter).Length<1e-5){active=pair.Value;break;}
            if(active?.Graph!=null)
                foreach(var n in active.Graph.Nodes)
                    Marker(active.At(active.Center.Value,n.Value,active.Radius),18,Cyan);
            foreach(var arm in ringArms)
            {
                var at=ringSpec.At(ringCenter,arm.Value,ringSpec.Outer);
                Stroke(ScreenPoint(ringCenter),ScreenPoint(at),tint,1,true);
                Marker(at,22,arm.Key==ringDrag?RelationTint:tint);
                if(arm.Key==ringDrag)PointerLabel(ScreenPoint(at),((arm.Value*180/Math.PI+360)%360).ToString("0.#")+"°");
            }
            foreach(long id in ringTips)if(book.TryNode(id,out var tip))Marker(tip,16,RelationTint);
        }
    }
}
