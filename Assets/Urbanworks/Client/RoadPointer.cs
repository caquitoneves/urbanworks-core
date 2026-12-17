using System;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool hideDraft;
        private SpatialDiagnostic? diagnostic;

        private void DrawSpatialDiagnostic()
        {
            if(!diagnostic.HasValue)return;
            var p=diagnostic.Value.Location;
            var pixel=ScreenPoint(p);
            if(pixel.x<0 || pixel.y<0 || pixel.x>Screen.width || pixel.y>Screen.height)return;
            var u=new Vector2(8,8);
            var v=new Vector2(8,-8);
            Marker(p,30,Coral);
            Stroke(pixel-u,pixel+u,Color.black,5);
            Stroke(pixel-v,pixel+v,Color.black,5);
            Stroke(pixel-u,pixel+u,Color.white,2);
            Stroke(pixel-v,pixel+v,Color.white,2);
        }
        private string snapHint;
        private Point snapPoint;
        private Texture2D roadStrokeTexture;
        private void HighlightAxis(PhysicalRoad road,Point pointer)
        {
            var axis=road.Path.Axis;
            var glow=new Color(.02f,.66f,1,.32f);
            for(int i=1;i<axis.Count;i++)
            {
                var a=ScreenPoint(axis[i-1]);
                var b=ScreenPoint(axis[i]);
                if(drawing && activeRim==0)SoftRoadStroke(a,b,.50f,4);
                else
                {
                    Stroke(a,b,glow,6);
                    Stroke(a,b,new Color(.46f,.94f,1),1.6f);
                }
            }
            for(int i=0;i<road.NodeIds.Count;i++)
            {
                var point=road.Position(i);
                bool near=(ScreenPoint(point)-ScreenPoint(pointer)).sqrMagnitude<14*14;
                if(near && (drawing || i==0 || i==road.NodeIds.Count-1))continue;
                if(drawing && activeRim==0)QueueRoadAnchor(point,near);
                else Marker(point,near?15:i==0 || i==road.NodeIds.Count-1?17:11,Cyan);
            }
        }

        private Point Pointer(Vector2 pixel,bool endpoint,out bool snapped,EventType phase)
        {
            var raw=Project(pixel);
            var result=raw;
            snapped=false;
            if(drawing)
            {
                var gesture=clicks==0?SpatialGesture.First:!curve?SpatialGesture.Line:
                    clicks==1?SpatialGesture.CurveControl:SpatialGesture.CurveEnd;
                result=Resolve(new SpatialQuery{Gesture=gesture,Cursor=raw,
                    Anchor=clicks==0?default:curve && clicks==2?control:start,
                    Incoming=clicks==0?null:curve && clicks==2?control-start:incoming,
                    StartNode=clicks==0?0:book.NearestEndpoint(start,0,1e-6,out _)});
                snapped=match!=SpatialMatch.Free;
                snapHint=activeSnapLabel;
                snapPoint=result;
            }
            if(phase!=EventType.Repaint)return result;
            if(!drawing)
            {
                var hover=book.Pick(raw,PixelRadius(pixel,14));
                if(hover.Kind==PickKind.Arc)HighlightArc(hover.NodeId,hover.ArcId);
                else if(hover.Kind==PickKind.PerimeterNode)Marker(hover.Location,21,Cyan);
            }
            var road=book.FindAxis(raw,ScreenWorldRadius(pixel),true,out var foot);
            if(road!=null)HighlightAxis(road,result);
            if(!drawing)return raw;
            if(activeRim!=0)
            {
                if(activeArc!=0)HighlightArc(activeRim,activeArc);
                Marker(result,25,Cyan);
                var center=book.Layout.CircleAt(activeRim).Center.Value;
                Stroke(ScreenPoint(center),ScreenPoint(result),Cyan,1,true);
                if(rimAxis.HasValue)
                    Stroke(ScreenPoint(center),ScreenPoint(center+rimAxis.Value*book.Layout.CircleAt(activeRim).Outer),Cyan,1,true);
            }
            bool roadSnap=snapped && activeRim==0 && endpoint && road!=null &&
                (match==SpatialMatch.Node || match==SpatialMatch.Passage || match==SpatialMatch.Axis ||
                    match==SpatialMatch.Midpoint || match==SpatialMatch.Intersection);
            if(snapped)
            {
                if(clicks==0 && guideHeld)DrawAlignmentGuide(result,Cyan);
                if(roadSnap)
                {
                    QueueRoadAnchor(result,true);
                    SoftRoadStroke(pixel,ScreenPoint(result),.42f,3);
                }
                else
                {
                    Stroke(pixel,ScreenPoint(result),Color.white,1,true);
                    if(clicks==0 && !guideHeld)Marker(result,31,Cyan);
                }
                if(activeSnapPoint.HasValue && (activeRim!=0 || clicks==0 || curve && clicks==1))
                    PointerLabel(ScreenPoint(result),activeSnapLabel);
            }

            else if(road!=null && endpoint && magnet)Marker(foot,10,new Color(.54f,.87f,1,.65f));
            if(clicks==0 && !roadSnap)
            {
                // O círculo ocupa o diâmetro físico do perfil, inclusive em perspectiva.
                double r=profiles[profile].width*.5;
                var last=ScreenPoint(result+new Point(r,0));
                for(int i=1;i<=40;i++)
                {
                    double angle=i*Math.PI/20;
                    var next=ScreenPoint(result+new Point(Math.Cos(angle)*r,Math.Sin(angle)*r));
                    SoftRoadStroke(last,next,.20f,3);
                    last=next;
                }
                if(!snapped)Marker(result,15,Cyan);
            }
            return result;
        }

        private void SoftRoadStroke(Vector2 a,Vector2 b,float opacity,float width)
        {
            var offset=b-a;
            float length=offset.magnitude;
            if(!(length>.01f && length<100000))return;
            if(!roadStrokeTexture)
            {
                roadStrokeTexture=new Texture2D(1,32,TextureFormat.RGBA32,false)
                    { name="Road guide glow",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear };
                for(int y=0;y<32;y++)
                {
                    float across=y/31f*2-1;
                    float alpha=Mathf.Exp(-across*across*4)*(1-Mathf.SmoothStep(.68f,1,Mathf.Abs(across)));
                    roadStrokeTexture.SetPixel(0,y,new Color(1,1,1,alpha));
                }
                roadStrokeTexture.Apply(false,true);
            }
            var matrix=GUI.matrix;
            var color=GUI.color;
            GUI.color=new Color(34/255f,211/255f,238/255f,opacity);
            GUIUtility.RotateAroundPivot(Mathf.Atan2(offset.y,offset.x)*Mathf.Rad2Deg,a);
            GUI.DrawTexture(new Rect(a.x,a.y-width*.5f,length,width),roadStrokeTexture);
            GUI.matrix=matrix;
            GUI.color=color;
        }

        private void PointerLabel(Vector2 pixel,string text)
        {
            DimensionPill(pixel,text,new Vector2(18,16));
        }

        private bool HasJunction(Point p)
        {
            if(proposal!=null)
                foreach(var arms in proposal.Junctions)
                    if((arms[0].Origin-p).Length<1e-6)return true;
            return false;
        }

        private void JunctionMarkers()
        {
            if(proposal==null)return;
            foreach(var arms in proposal.Junctions)
            {
                var p=arms[0].Origin;
                var pixel=ScreenPoint(p);
                if(pixel.x<0 || pixel.x>Screen.width || pixel.y<0 || pixel.y>Screen.height)continue;
                if(drawing && activeRim==0)QueueRoadAnchor(p,false);
                else Marker(p,arms.Count>2?29:20,Cyan);
                if(arms.Count<3)continue;
                string shape=arms.Count==3?"T":arms.Count==4?"X":arms.Count+L(" arms"," braços");
                if(arms.Count<=4)
                {
                    double smallest=Math.PI;
                    for(int i=0;i<arms.Count;i++)
                        smallest=Math.Min(smallest,arms[i].GapTo(arms[(i+1)%arms.Count]));
                    shape+="  ·  "+Number(smallest*180/Math.PI)+"°";
                }
                if(drawing && snapHint!=null && (snapPoint-p).Length<1e-6 && !snapHint.EndsWith("°"))
                    shape=snapHint+"  ·  "+shape;
                PointerLabel(pixel,shape);
            }
        }
    }
}
