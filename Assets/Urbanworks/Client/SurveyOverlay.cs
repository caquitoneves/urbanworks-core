using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Application;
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
        private AlignmentGuide? activeGuide;
        private AlignmentGuideIntersection? guideIntersection;
        private Point guideAnchor;
        private string activeGuideLabel;
        private Point? activeSnapPoint;
        private string activeSnapLabel;
        private long activeRim,activeArc;
        private Point? rimAxis;
        private bool parallelGuide,diagonalGuide,guideHeld;
        private EndAlignment? relation;
        private static readonly Color RelationTint=new Color(1,.74f,.3f);
        private readonly SpatialInteraction interaction=new SpatialInteraction();
        private SpatialMatch match;
        private Vector2 snapPixel;
        private double PixelDistance(Point p)=>(ScreenPoint(p)-snapPixel).magnitude;

        private Sketchbook cachedBook;
        private long cachedRevision;
        private SpatialQuery cachedQuery;
        private Matrix4x4 cachedProjection;
        private Rect cachedViewport;
        private SpatialResult cachedHit;

        private void ResetInteraction()
        {
            interaction.Reset();
            cachedBook=null;
        }

        private SpatialResult QueryInteraction(SpatialQuery q)
        {
            // Repaint e clique no mesmo pixel usam a mesma decisão, inclusive em perspectiva.
            var projection=view.projectionMatrix*view.worldToCameraMatrix;
            var last=cachedQuery;
            static bool Same(Point? a,Point? b)=>a?.X==b?.X && a?.Z==b?.Z;
            if(cachedBook==book && cachedRevision==book.Revision && cachedViewport==view.pixelRect &&
                cachedProjection.Equals(projection) && last.Gesture==q.Gesture && last.Enabled==q.Enabled &&
                last.Radius==q.Radius && last.Road==q.Road && last.StartNode==q.StartNode &&
                last.Moving==q.Moving && Same(last.Cursor,q.Cursor) && Same(last.Anchor,q.Anchor) &&
                Same(last.Incoming,q.Incoming) && Same(last.Finish,q.Finish))return cachedHit;
            cachedHit=interaction.Resolve(book,q,PixelDistance);
            cachedBook=book;cachedRevision=book.Revision;cachedQuery=q;
            cachedProjection=projection;cachedViewport=view.pixelRect;
            return cachedHit;
        }

        private Point Resolve(SpatialQuery query)
        {
            ClearGuideState();
            snapPixel=ScreenPoint(query.Cursor);
            query.Radius=ScreenWorldRadius(snapPixel);
            query.Enabled=magnet;
            var hit=QueryInteraction(query);
            activeRim=hit.RingId;activeArc=hit.ArcId;rimAxis=hit.RimReference;
            if(!guides){activeRim=activeArc=0;return hit.Position;}
            match=hit.Match;
            relation=hit.Relation;
            guideIntersection=hit.Intersection;
            activeGuide=hit.Guide;
            guideAxis=hit.Axis;guideFoot=hit.Foot;
            guideHeld=relation.HasValue || guideIntersection.HasValue || activeGuide.HasValue;
            bool handle=query.Gesture==SpatialGesture.Reshape || query.Gesture==SpatialGesture.CurveControl;
            if(activeGuide.HasValue)
            {
                var line=activeGuide.Value;
                guideAnchor=line.Origin;
                parallelGuide=line.Angle==0;
                diagonalGuide=line.Angle==45;
                activeGuideLabel=match==SpatialMatch.Curvature?L("G2 · curvature","G2 · curvatura"):
                    match==SpatialMatch.Symmetry?L("Symmetric","Simétrica"):match==SpatialMatch.Tangent?L("Tangent","Tangente"):
                    parallelGuide?L("Parallel","Paralela"):Number(line.Angle)+"°";
            }
            else if(relation.HasValue)activeGuideLabel=RelationLabel(relation.Value);
            else if(guideIntersection.HasValue)activeGuideLabel=L("Guide intersection","Interseção das guias");
            else if(match!=SpatialMatch.Free)
            {
                activeSnapPoint=hit.Position;
                switch(match)
                {
                    case SpatialMatch.Node:activeSnapLabel=handle || query.Moving!=0?
                        L("Node reference","Referência de nó"):L("Connect to node","Conectar ao nó");break;
                    case SpatialMatch.Passage:activeSnapLabel=L("Existing node","Nó intermediário");break;
                    case SpatialMatch.Midpoint:activeSnapLabel=L("Midpoint","Ponto médio");break;
                    case SpatialMatch.Angle45:activeSnapLabel="45°";break;
                    case SpatialMatch.Angle90:activeSnapLabel="90°";break;
                    default:activeSnapLabel=L("On road axis","No eixo da via");break;
                }
            }
            if(activeRim!=0)
            {
                activeSnapLabel=(activeArc!=0?L("Split arc","Dividir arco"):L("Perimeter node","Nó do anel"))+
                    (hit.RimDegrees.HasValue?" · "+hit.RimDegrees.Value+"°":"");
            }
            if(query.Gesture==SpatialGesture.Reshape && match==SpatialMatch.Direction && guideAxis.HasValue)
                activeGuideLabel=Number(AngleDegrees(guideAxis.Value,hit.Position-guideAnchor))+"°";
            return hit.Position;
        }

        private void BeginPills()
        {
            pillRects.Clear();
            pillRects.Add(new Rect(0,0,Screen.width,68));
            pillRects.Add(new Rect(0,Screen.height-64,Screen.width,64));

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
            if(bestCollisions==0)Pill(best,text);
        }

        private void DrawPathDimensions(Alignment path)
        {
            var middle=path.At(path.ParameterAtDistance(path.Length*.5));
            var anchor=ScreenPoint(middle);
            DimensionPill(anchor,Meters(path.Length),new Vector2(0,28));
            double radius=path.MinimumRadius;
            double handleOffset=(path.Control-(path.Start+path.End)*.5).Length;
            if(!double.IsInfinity(radius) && !double.IsNaN(radius) &&
                handleOffset>System.Math.Max(1e-6,path.Length*1e-7))
                DimensionPill(anchor,"R min "+Meters(radius),new Vector2(0,58));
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



        private string RelationName(EndRelationKind kind)
        {
            switch(kind)
            {
                case EndRelationKind.Facing:return L("Facing ends","Pontas frente a frente");
                case EndRelationKind.Abeam:return L("Ends side by side","Pontas lado a lado");
                case EndRelationKind.TangentParallel:return L("Tangent parallel to end","Tangente paralela à ponta");
                case EndRelationKind.TangentContinuous:return L("Tangent on end axis","Tangente no eixo da ponta");
                case EndRelationKind.Perpendicular:return L("Perpendicular to end","Perpendicular à ponta");
                case EndRelationKind.Rearward:return L("End axis (180°)","Eixo da ponta (180°)");
                default:return L("Axis extension","Prolongamento do eixo");
            }
        }

        private string RelationLabel(EndAlignment hit)
        {
            var first=hit.First;
            if(hit.Square)return L("90° Corner","Canto a 90°")+"  ·  "+RelationName(first.Kind);
            if(hit.HasSecond)
                return first.Kind==EndRelationKind.Extension && hit.Second.Kind==EndRelationKind.Extension?
                    L("Extensions meet","Cruzamento de prolongamentos"):
                    RelationName(first.Kind)+" + "+RelationName(hit.Second.Kind);
            if(hit.HasGuide)
                return RelationName(first.Kind)+" + "+(hit.Guide.Angle==0?L("parallel","paralela"):Number(hit.Guide.Angle)+"°");
            if(first.Kind==EndRelationKind.Facing)
                return RelationName(first.Kind)+"  ·  "+Meters((hit.Position-first.Origin).Length);
            if(first.Kind==EndRelationKind.Abeam)
                return RelationName(first.Kind)+L("  ·  axes ","  ·  eixos ")+Meters((hit.Position-first.Origin).Length);
            return RelationName(first.Kind);
        }

        // Ponta de referência em âmbar com o sentido de saída, linha proposta tracejada e encaixe em ciano.
        private void DrawRelation(EndAlignment hit)
        {
            var tint=new Color(.54f,.87f,1,.85f);
            void Line(EndReference r)
            {
                var from=r.LineOrigin;
                var direction=r.Direction;
                if((hit.Position-from).Dot(direction)<0)direction=direction*-1;
                Stroke(ScreenPoint(r.Ray?from:from-direction*12),ScreenPoint(hit.Position+direction*12),tint,1.4f,true);
                var origin=ScreenPoint(r.Origin);
                var exit=ScreenPoint(r.Origin+r.Exit)-origin;
                if(exit.sqrMagnitude>1e-6)Stroke(origin,origin+exit.normalized*24,RelationTint,2.2f);
                Marker(r.Origin,13,RelationTint);
            }
            Line(hit.First);
            if(hit.HasSecond)Line(hit.Second);
            if(hit.HasGuide)
            {
                // Linha de construção: da âncora ao cruzamento.
                var g=hit.Guide.Direction;
                if((hit.Position-hit.Guide.Origin).Length>1e-6)
                    Stroke(ScreenPoint(hit.Guide.Origin),ScreenPoint(hit.Position+g*((hit.Position-hit.Guide.Origin).Dot(g)<0?-18:18)),
                        Color.white,1.3f,true);
                else Stroke(ScreenPoint(hit.Position-g*18),ScreenPoint(hit.Position+g*18),Color.white,1.3f,true);
            }
            if(hit.Square)DrawCorner(hit);
            else Marker(hit.Position,13,Cyan);
        }

        // Canto a 90°: esquadro voltado às linhas e cruz iluminada, distinta dos anéis de nó.
        private void DrawCorner(EndAlignment hit)
        {
            var center=ScreenPoint(hit.Position);
            var a=hit.First.Direction;
            if((hit.First.LineOrigin-hit.Position).Dot(a)<0)a=a*-1;
            var otherOrigin=hit.HasSecond?hit.Second.LineOrigin:hit.Guide.Origin;
            var b=hit.HasSecond?hit.Second.Direction:hit.Guide.Direction;
            if((otherOrigin-hit.Position).Dot(b)<0)b=b*-1;
            var u=(ScreenPoint(hit.Position+a)-center).normalized*12;
            var v=(ScreenPoint(hit.Position+b)-center).normalized*12;
            if(u.sqrMagnitude>1e-6 && v.sqrMagnitude>1e-6)
            {
                Stroke(center+u,center+u+v,Color.white,1.4f);
                Stroke(center+v,center+u+v,Color.white,1.4f);
            }
            var glow=new Color(.46f,.94f,1);
            Stroke(center+new Vector2(-7,-7),center+new Vector2(7,7),new Color(.02f,.66f,1,.35f),5);
            Stroke(center+new Vector2(-7,7),center+new Vector2(7,-7),new Color(.02f,.66f,1,.35f),5);
            Stroke(center+new Vector2(-7,-7),center+new Vector2(7,7),glow,1.6f);
            Stroke(center+new Vector2(-7,7),center+new Vector2(7,-7),glow,1.6f);
        }

        private void ClearGuideState()
        {
            relation=null;
            guideIntersection=null;
            activeGuide=null;
            guideAxis=guideFoot=null;
            activeGuideLabel=activeSnapLabel=null;
            activeRim=activeArc=0;rimAxis=null;
            activeSnapPoint=null;
            match=SpatialMatch.Free;
            parallelGuide=diagonalGuide=guideHeld=false;
        }

        private void DrawAlignmentGuide(Point target,Color tint)
        {
            if(relation.HasValue)
            {
                DrawRelation(relation.Value);
                DimensionPill(ScreenPoint(relation.Value.Position),activeGuideLabel,new Vector2(0,-24));
                return;
            }
            if(guideIntersection.HasValue)
            {
                var hit=guideIntersection.Value;
                void Draw(AlignmentGuide line,Color color)
                {
                    var direction=line.Direction;
                    var from=line.Origin;
                    var to=hit.Position+direction*18;
                    if((from-hit.Position).Dot(direction)>0)
                    {
                        from=hit.Position-direction*18;
                        to=line.Origin;
                    }
                    Stroke(ScreenPoint(from),ScreenPoint(to),color,1.4f,true);
                }
                Draw(hit.First,tint);
                Draw(hit.Second,RelationTint);
                Marker(hit.Position,13,Cyan);
                DimensionPill(ScreenPoint(hit.Position),activeGuideLabel,new Vector2(0,24));
                return;
            }
            if(!activeGuide.HasValue)return;
            var active=activeGuide.Value;
            var direction=active.Direction;
            if((target-guideAnchor).Dot(direction)<0)direction=direction*-1;
            Stroke(ScreenPoint(guideAnchor-direction*18),ScreenPoint(target+direction*18),tint,1.3f,true);
            if((shapingRoad!=0 || draggedNode!=0) && !string.IsNullOrEmpty(activeGuideLabel))
                DimensionPill(ScreenPoint(target),activeGuideLabel,new Vector2(0,20));
            if(!guideFoot.HasValue || !parallelGuide || shapingRoad!=0 || drawing && curve)return;
            var foot=guideFoot.Value+guideAxis.Value*(guideAnchor-guideFoot.Value).Dot(guideAxis.Value);
            double spacing=System.Math.Abs((foot-guideAnchor).Dot(guideAxis.Value.Left));
            if(spacing<.01)return;
            var a=ScreenPoint(foot);
            var b=ScreenPoint(guideAnchor);
            Stroke(a,b,Color.white,1.4f,true);
            Marker(foot,11,Cyan);
            DimensionPill((a+b)*.5f,L("Axes ","Eixos ")+Meters(spacing),new Vector2(0,-18));
        }

        private Vector2 ScreenPoint(Point point)
        {
            var v=view.WorldToScreenPoint(new Vector3((float)point.X,GroundAt(point),(float)point.Z));
            return new Vector2(v.x,Screen.height-v.y);
        }

        private double ScreenWorldRadius(Vector2 pixel,float pixels=14)
        {
            var origin=Project(pixel);
            double horizontal=(Project(pixel+Vector2.right*pixels)-origin).Length;
            double vertical=(Project(pixel+Vector2.up*pixels)-origin).Length;
            return System.Math.Min(10,System.Math.Max(horizontal,vertical));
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
            var world=view.WorldToScreenPoint(new Vector3((float)p.X,GroundAt(p),(float)p.Z));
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

        private void DrawGuides(Point cursor,bool held,Point anchor)
        {
            Color tint=candidate==null || (proposal==null && (!curve || clicks==2))?Coral:Cyan;
            var origin=ScreenPoint(start);
            var tip=ScreenPoint(cursor);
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
            if(!HasJunction(cursor) && !(relation?.Square??false))Marker(cursor,22,tint);
            var direction=cursor-anchor;
            if(direction.Length<.01)return;
            if(held)DrawAlignmentGuide(cursor,tint);
            var reference=guideAxis ?? (curve && clicks==2?control-start:incoming) ?? new Point(1,0);
            double angle=System.Math.Atan2(reference.Left.Dot(direction),reference.Dot(direction));
            string suffix="";
            if(activeGuide.HasValue)
                suffix=match==SpatialMatch.Tangent?L("  ·  tangent","  ·  tangente"):
                    diagonalGuide?L("  ·  diagonal","  ·  diagonal"):parallelGuide?L("  ·  parallel","  ·  paralela"):L("  ·  perpendicular","  ·  perpendicular");
            string text=Number(System.Math.Abs(angle)*180/System.Math.PI)+"°"+suffix;

            if(guides)DrawAngleDimension(anchor,reference,direction,text,tint,Vector2.zero);
        }
    }
}
