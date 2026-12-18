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
            DrawSurveyDisc(p,RoadDisc,LotAnchorState.Occupied);
        }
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
                else DrawSurveyDisc(point,RoadDisc,near?LotAnchorState.Hover:LotAnchorState.Idle);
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
                    if(clicks==0 && !guideHeld && activeRim==0)DrawSurveyDisc(result,RoadDisc,LotAnchorState.Hover,snap:true);
                }
                if(activeSnapPoint.HasValue && (activeRim!=0 || clicks==0 || curve && clicks==1) &&
                    (activeRim!=0 || activeSnapLabel==null || !activeSnapLabel.Contains("°")))
                    PointerLabel(ScreenPoint(result),activeSnapLabel);
            }

            else if(road!=null && endpoint && magnet)DrawSurveyDisc(foot,RoadDisc);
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
                if(!snapped)DrawSurveyDisc(result,RoadDisc,LotAnchorState.Hover);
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
            SurveyLine(a,b,new Color(34/255f,211/255f,238/255f,opacity),width,false,roadStrokeTexture);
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
            System.Collections.Generic.IReadOnlyList<JunctionLayout.Arm> nearest=null;
            var cursor=WorldCursor();
            float best=float.PositiveInfinity;
            foreach(var arms in proposal.Junctions)
            {
                var p=arms[0].Origin;
                var pixel=ScreenPoint(p);
                if(pixel.x<0 || pixel.x>Screen.width || pixel.y<0 || pixel.y>Screen.height)continue;
                if(drawing && activeRim==0)QueueRoadAnchor(p,false);
                else DrawSurveyDisc(p,RoadDisc);
                if(arms.Count<2)continue;
                float distance=(pixel-cursor).sqrMagnitude;
                if(distance<best){best=distance;nearest=arms;}
            }
            if(nearest==null || !guides)return;
            var origin=nearest[0].Origin;
            var heading=Project(cursor)-origin;
            int active=0;
            for(int i=1;i<nearest.Count;i++)
                if(Direction(i).Dot(heading)>Direction(active).Dot(heading))active=i;
            int adjacent=(active+1)%nearest.Count;
            int previous=(active+nearest.Count-1)%nearest.Count;
            var from=Direction(active);
            if(from.Dot(Direction(previous))>from.Dot(Direction(adjacent)))adjacent=previous;
            var to=Direction(adjacent);
            DrawAngleDimension(origin,from,to,Number(AngleDegrees(from,to))+"°",RoadDisc,Vector2.zero);
            if(guideHeld)DrawJunctionFan(origin,from);

            Point Direction(int i) => new Point(Math.Cos(nearest[i].Angle),Math.Sin(nearest[i].Angle));
        }

        private static readonly int[] JunctionFanAngles={15,30,45,60,90,135};

        private void DrawJunctionFan(Point origin,Point direction)
        {
            var p=ScreenPoint(origin);
            var previous=(ScreenPoint(origin+direction)-p).normalized;
            float width=1.3f+.4f*(Screen.height/1080f);
            for(int i=1;i<=27;i++)
            {
                double angle=i*5*Math.PI/180;
                var ray=direction*Math.Cos(angle)+direction.Left*Math.Sin(angle);
                var next=(ScreenPoint(origin+ray)-p).normalized;
                Stroke(p+previous*49,p+next*49,new Color(.13f,.83f,.93f,.65f),width,true);
                if(Array.IndexOf(JunctionFanAngles,i*5)>=0)
                    Stroke(p+next*46,p+next*52,Color.white,width);
                previous=next;
            }
        }
    }
}
