using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private Point? incoming;
        private bool magnet=true;
        private static readonly Color Coral=new Color32(239,68,68,255);
        private readonly List<Rect> pillRects=new List<Rect>();
        private static readonly Vector2[] pillOffsets=
        {
            Vector2.zero,new Vector2(0,-30),new Vector2(0,30),new Vector2(30,0),new Vector2(-30,0),
            new Vector2(0,-60),new Vector2(0,60),new Vector2(60,0),new Vector2(-60,0)
        };

        private Point? guideAxis,guideFoot;
        private bool parallelGuide,diagonalGuide;

        private void BeginPills()
        {
            pillRects.Clear();
            pillRects.Add(new Rect(0,0,Screen.width,68));
            pillRects.Add(new Rect(0,Screen.height-64,Screen.width,64));
            if(!drawing && !selected.IsEmpty)
                pillRects.Add(new Rect(0,68,430,Mathf.Max(0,Screen.height-132)));
        }

        private void Pill(Rect rect,string text)
        {
            if(Event.current.type!=EventType.Repaint)return;
            GUI.Label(rect,text,caption);
            var matrix=GUI.matrix;
            var a=matrix.MultiplyPoint3x4(new Vector3(rect.x,rect.y,0));
            var b=matrix.MultiplyPoint3x4(new Vector3(rect.xMax,rect.yMax,0));
            pillRects.Add(Rect.MinMaxRect(a.x,a.y,b.x,b.y));
        }

        private void DimensionPill(Vector2 anchor,string text,Vector2 offset)
        {
            if(Event.current.type!=EventType.Repaint || string.IsNullOrEmpty(text))return;
            float width=caption.CalcSize(new GUIContent(text)).x+20;
            const float height=28;
            Rect best=default;
            int bestCollisions=int.MaxValue;
            for(int i=0;i<pillOffsets.Length;i++)
            {
                var center=anchor+offset+pillOffsets[i];
                var rect=new Rect(
                    Mathf.Clamp(center.x-width*.5f,4,Mathf.Max(4,Screen.width-width-4)),
                    Mathf.Clamp(center.y-height*.5f,68,Mathf.Max(68,Screen.height-height-68)),
                    width,height);
                int collisions=0;
                foreach(var used in pillRects)if(rect.Overlaps(used))collisions++;
                if(collisions>=bestCollisions)continue;
                best=rect;bestCollisions=collisions;
                if(collisions==0)break;
            }
            Pill(best,text);
        }

        private void DrawPathDimensions(Alignment path)
        {
            var middle=path.At(path.ParameterAtDistance(path.Length*.5));
            var anchor=ScreenPoint(middle);
            DimensionPill(anchor,Meters(path.Length),new Vector2(0,28));
            double radius=path.MinimumRadius;
            if(!double.IsInfinity(radius) && !double.IsNaN(radius))
                DimensionPill(anchor,"R "+Meters(radius),new Vector2(0,58));
        }

        private static double AngleDegrees(Point from,Point to)
        {
            return System.Math.Abs(System.Math.Atan2(from.Left.Dot(to),from.Dot(to)))*180/System.Math.PI;
        }

        private void DrawAngleDimension(Point vertex,Point from,Point to,string label,Color tint,Vector2 labelOffset,
            float radius=25,float pillRadius=42)
        {
            if(from.Length<1e-9 || to.Length<1e-9)return;
            var origin=ScreenPoint(vertex);
            var first=(ScreenPoint(vertex+from*(1/from.Length))-origin).normalized;
            var last=(ScreenPoint(vertex+to*(1/to.Length))-origin).normalized;
            if(first.sqrMagnitude<1e-8 || last.sqrMagnitude<1e-8)return;
            float sweep=Vector2.SignedAngle(first,last);
            Stroke(origin+first*14,origin+first*34,Color.white,1.1f,true);
            Stroke(origin+last*14,origin+last*34,tint,1.5f);
            if(Mathf.Abs(sweep)>1)
            {
                Vector2 Radial(float t)=>Quaternion.Euler(0,0,sweep*t)*(Vector3)first;
                var previous=origin+Radial(0)*radius;
                int steps=Mathf.Max(1,Mathf.CeilToInt(Mathf.Abs(sweep)/8));
                for(int i=1;i<=steps;i++)
                {
                    var next=origin+Radial((float)i/steps)*radius;
                    Stroke(previous,next,new Color(1,1,1,.78f),1.5f);
                    previous=next;
                }
                DimensionPill(origin+Radial(.5f)*pillRadius,label,labelOffset);
            }
            else DimensionPill(origin+first*(pillRadius-4),label,labelOffset);
        }

        private Point Guide(Point cursor,out bool held)
        {
            held=false;
            var offset=cursor-start;
            if(!magnet || offset.Length<.001)return cursor;
            double limit=offset.Length*System.Math.Sin(3*System.Math.PI/180);
            double best=double.PositiveInfinity;
            Point result=cursor;
            var pixel=ScreenPoint(cursor);

            // Manter a tangente da via de origem para medir o ângulo de saída.
            void Consider(Point axis,Point? foot,double priority)
            {
                axis=axis*(1/axis.Length);
                double forward=offset.Dot(axis),side=offset.Dot(axis.Left);
                bool parallel=System.Math.Abs(side)<=System.Math.Abs(forward);
                bool diagonal=System.Math.Min(System.Math.Abs(side),System.Math.Abs(forward))>limit;
                if(diagonal && (!foot.HasValue || (foot.Value-start).Length>.001))return;
                var line=diagonal?(axis+axis.Left*(forward*side<0?-1:1))*(1/System.Math.Sqrt(2)):
                    parallel?axis:axis.Left;
                if(System.Math.Abs(offset.Dot(line.Left))>limit)return;
                var target=start+line*offset.Dot(line);
                double pixels=(ScreenPoint(target)-pixel).magnitude;
                if(pixels>12 || pixels+priority>=best)return;
                best=pixels+priority;
                result=target;
                guideAxis=axis;
                guideFoot=foot;
                diagonalGuide=diagonal;
                parallelGuide=parallel && !diagonal;
            }

            if(incoming.HasValue)Consider(incoming.Value,null,0);
            for(int i=0;i<book.Count;i++)
            {
                var path=book[i].Path;
                double t=path.Project(start);
                var foot=path.At(t);
                double distance=(foot-start).Length;
                if(distance>120 || (distance>.001 && !JunctionLayout.Straight(path)))continue;
                var tangent=path.TangentAt(t);
                if(distance>.001 && System.Math.Abs((start-foot).Dot(tangent))>.001)continue;
                if(distance<=.001 && !incoming.HasValue && !guideAxis.HasValue)guideAxis=tangent;
                Consider(tangent,foot,distance/120);
            }
            if(!incoming.HasValue)Consider(new Point(1,0),null,2);
            held=best<double.PositiveInfinity;
            return result;
        }

        private void DrawAlignmentGuide(Point target,Color tint)
        {
            if(!guideAxis.HasValue)return;
            var direction=diagonalGuide?(target-start)*(1/(target-start).Length):
                parallelGuide?guideAxis.Value:guideAxis.Value.Left;
            if((target-start).Dot(direction)<0)direction=direction*-1;
            Stroke(ScreenPoint(start-direction*18),ScreenPoint(target+direction*18),tint,1.3f,true);
            if(!guideFoot.HasValue || !parallelGuide || curve)return;
            var foot=guideFoot.Value;
            double spacing=System.Math.Abs((foot-start).Dot(guideAxis.Value.Left));
            if(spacing<.01)return;
            var a=ScreenPoint(foot);
            var b=ScreenPoint(start);
            Stroke(a,b,Color.white,1.4f,true);
            Marker(foot,11,Cyan);
            DimensionPill((a+b)*.5f,L("Axes ","Eixos ")+Meters(spacing),new Vector2(0,-18));
        }

        private Vector2 ScreenPoint(Point point)
        {
            var v=view.WorldToScreenPoint(new Vector3((float)point.X,0,(float)point.Z));
            return new Vector2(v.x,Screen.height-v.y);
        }

        private static Texture2D RingTexture()
        {
            var tex=new Texture2D(96,96,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int y=0;y<96;y++)
                for(int x=0;x<96;x++)
                {
                    float r=new Vector2(x-47.5f,y-47.5f).magnitude/28;
                    float halo=.12f*Mathf.Clamp01((1.58f-r)*5);
                    float glow=.39f*Mathf.Exp(-5*Mathf.Abs(r-.84f));
                    float inner=Mathf.Clamp01((.19f-Mathf.Abs(r-.82f))*16);
                    float outer=Mathf.Clamp01((.08f-Mathf.Abs(r-1.33f))*16);
                    float center=Mathf.Max(Mathf.Clamp01((.30f-r)*18),.72f*Mathf.Exp(-4*r));
                    tex.SetPixel(x,y,new Color(1,1,1,Mathf.Max(center,Mathf.Max(halo+glow,Mathf.Max(inner,outer*.84f)))));

                }
            tex.Apply();
            return tex;
        }

        private void Marker(Point p,float diameter,Color tint)
        {
            var world=view.WorldToScreenPoint(new Vector3((float)p.X,0,(float)p.Z));
            if(world.z<=0)return;
            var v=new Vector2(world.x,Screen.height-world.y);
            bool small=diameter<=15;
            float r=diameter*.5f;
            float squash=view.orthographic?1:Mathf.Clamp(Mathf.Sin(pitch*Mathf.Deg2Rad),.55f,1);
            var old=GUI.color;
            var core=Color.Lerp(tint,Color.white,.89f);
            core.a=tint.a;
            float beam=r*(small?5:9)*Mathf.Sqrt(1-squash*squash);
            if(beam>2)
            {
                GUI.color=new Color(core.r,core.g,core.b,.9f*tint.a);
                GUI.DrawTexture(new Rect(v.x-1,v.y-beam,2,beam),beamFade);
            }
            void Stamp(Vector2 center,float size,Color color,Texture2D texture)
            {
                GUI.color=color;
                GUI.DrawTexture(new Rect(center.x-size*.5f,center.y-size*squash*.5f,size,size*squash),texture);
            }
            Stamp(v,diameter*1.72f,tint,node);
            float dot=Mathf.Max(3,r*.54f);
            Stamp(v,dot,core,lightDot);
            if(small)
            {
                Stamp(v-Vector2.right*r,dot,core,lightDot);
                Stamp(v+Vector2.up*r*squash,dot,core,lightDot);
                Stamp(v-Vector2.up*r*squash,dot,core,lightDot);
            }
            GUI.color=old;
        }

        private Texture2D lightDot,beamFade;
        private void CreateMarkerLight()
        {
            lightDot=Tile(Color.white,12);
            beamFade=new Texture2D(1,64,TextureFormat.RGBA32,false){wrapMode=TextureWrapMode.Clamp};
            for(int i=0;i<64;i++)beamFade.SetPixel(0,i,new Color(1,1,1,1-i/63f));
            beamFade.Apply();
        }

        private static void Stroke(Vector2 a,Vector2 b,Color color,float width,bool dashed=false)
        {
            var d=b-a;
            float length=d.magnitude;
            if(length<.01f || length>100000f || float.IsNaN(length))return;
            var old=GUI.matrix;
            var tint=GUI.color;
            GUI.color=color;
            GUIUtility.RotateAroundPivot(Mathf.Atan2(d.y,d.x)*Mathf.Rad2Deg,a);
            if(dashed)
            {
                for(float x=0;x<length;x+=11)
                    GUI.DrawTexture(new Rect(a.x+x,a.y-width*.5f,Mathf.Min(6,length-x),width),Texture2D.whiteTexture);
            }
            else GUI.DrawTexture(new Rect(a.x,a.y-width*.5f,length,width),Texture2D.whiteTexture);
            GUI.matrix=old;
            GUI.color=tint;
        }

        private void DrawGuides(Point cursor,bool held)
        {
            Color tint=candidate==null || (proposal==null && (!curve || clicks==2))?Coral:Cyan;
            var origin=ScreenPoint(start);
            var tip=ScreenPoint(cursor);
            var target=curve && clicks==2?control:cursor;
            if(curve && clicks==2)
            {
                var h=ScreenPoint(control);
                Stroke(origin,h,Color.white,1.5f,true);
                Stroke(h,tip,Color.white,1.5f,true);
                Marker(control,15,tint);
            }
            if(candidate==null)Stroke(origin,tip,Coral,2,true);
            else foreach(var span in candidate.Spans)
                if(span.From>0 && !HasJunction(candidate.At(span.From)))Marker(candidate.At(span.From),11,tint);
            if(!HasJunction(start))Marker(start,24,Cyan);
            if(!HasJunction(cursor))Marker(cursor,22,tint);
            var direction=target-start;
            if(direction.Length<.01)return;
            if(held)DrawAlignmentGuide(target,tint);
            var reference=guideAxis ?? incoming ?? new Point(1,0);
            double angle=System.Math.Atan2(reference.Left.Dot(direction),reference.Dot(direction));
            string text=Number(System.Math.Abs(angle)*180/System.Math.PI)+"°"+(held?(diagonalGuide?L("  ·  diagonal","  ·  diagonal"):parallelGuide?L("  ·  parallel","  ·  paralela"):L("  ·  perpendicular","  ·  perpendicular")):"");
            DrawAngleDimension(start,reference,direction,text,tint,Vector2.zero);
        }
    }
}
