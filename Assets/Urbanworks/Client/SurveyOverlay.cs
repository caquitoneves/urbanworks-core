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
        private int guideAngle;
        private bool parallelGuide,diagonalGuide,guideHeld;
        private EndAlignment? relation;
        private EndAlignmentKey relationKey;
        private static readonly Color RelationTint=new Color(1,.74f,.3f);

        // Pedido de alinhamento relacional: ponta de traçado (From), ponta arrastada (Moving)
        // ou alça Bézier (Handle, tangentes em Start e Finish).
        private struct RelationRequest
        {
            public bool Active,Handle;
            public long Moving,Anchor,Road;
            public Point? From,Finish;
            public Point Start;
        }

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
            double handleOffset=(path.Control-(path.Start+path.End)*.5).Length;
            if(!double.IsInfinity(radius) && !double.IsNaN(radius) &&
                handleOffset>System.Math.Max(1e-6,path.Length*1e-7))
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

        private bool TryGuideIntersection(Point cursor,Vector2 pixel,
            IReadOnlyList<AlignmentReference> references,out AlignmentGuideIntersection selected)
        {
            return TryGuideIntersection(cursor,pixel,AlignmentGuides.ReferenceLines(references),out selected);
        }

        private bool TryGuideIntersection(Point cursor,Vector2 pixel,
            IReadOnlyList<AlignmentGuide> lines,out AlignmentGuideIntersection selected)
        {
            selected=default;
            var intersections=AlignmentGuides.Intersections(lines,cursor,120);
            float best=12*12;
            bool found=false;
            foreach(var intersection in intersections)
            {
                float distance=(ScreenPoint(intersection.Position)-pixel).sqrMagnitude;
                if(distance>best)continue;
                best=distance;
                selected=intersection;
                found=true;
            }
            return found;
        }

        private Point Guide(Point cursor,Point anchor,out bool held,RelationRequest request=default)
        {
            ClearGuideState();
            guideAnchor=anchor;
            held=false;
            if(!magnet){relationKey=default;return cursor;}
            var references=AlignmentGuides.Nearby(book,cursor,120,3);
            var pixel=ScreenPoint(cursor);
            var lines=AlignmentGuides.Construction(references,anchor,incoming);
            // No arraste, a linha de construção também parte da ponta fixa da via (canto a 90°).
            var crossing=lines;
            if(request.Moving!=0 && book.Pivot(request.Moving,out var pivot,out var arrival))
            {
                crossing=new List<AlignmentGuide>(lines);
                crossing.AddRange(AlignmentGuides.Construction(references,pivot,arrival));
            }
            var previous=relationKey;
            bool related=Relate(cursor,request,crossing,out var relatedPoint);
            if(TryGuideIntersection(cursor,pixel,references,out var intersection) &&
                !(related && EndAlignment.Precedes(relation.Value,intersection,cursor,previous)))
            {
                ClearGuideState();
                guideAnchor=anchor;
                relationKey=default;
                guideIntersection=intersection;
                guideAxis=intersection.First.Direction;
                guideFoot=intersection.First.Origin;
                activeGuideLabel=L("Guide intersection","Interseção das guias");
                guideHeld=true;
                held=true;
                return intersection.Position;
            }
            if(related){held=true;return relatedPoint;}

            var offset=cursor-anchor;
            if(!magnet || offset.Length<.001)return cursor;
            double angularLimit=offset.Length*System.Math.Sin(3*System.Math.PI/180);
            double best=double.PositiveInfinity;
            Point result=cursor;
            foreach(var line in lines)
            {
                if(System.Math.Abs(offset.Dot(line.Direction.Left))>angularLimit)continue;
                var target=anchor+line.Direction*offset.Dot(line.Direction);
                double pixels=(ScreenPoint(target)-pixel).magnitude;
                double priority=2;
                foreach(var reference in references)
                    if(reference.RoadId==line.RoadId)
                    {priority=reference.Distance/120;break;}
                if(pixels>12 || pixels+priority>=best)continue;
                best=pixels+priority;
                result=target;
                activeGuide=line;
                guideHeld=true;
                guideAngle=line.Angle;
                activeGuideLabel=line.Angle==0?L("Parallel","Paralela"):Number(line.Angle)+"°";
                parallelGuide=line.Angle==0;
                diagonalGuide=line.Angle==45;
                foreach(var reference in references)
                    if(reference.RoadId==line.RoadId)
                    {guideAxis=reference.Direction;guideFoot=reference.Foot;break;}
                if(!guideAxis.HasValue)guideAxis=line.Direction;
            }
            held=best<double.PositiveInfinity;
            return result;
        }

        private Point GuideCurveControl(Point cursor,Alignment path,long excludedRoad,out bool held)
        {
            ClearGuideState();
            held=false;
            if(!magnet){relationKey=default;return cursor;}

            var pixel=ScreenPoint(cursor);
            if(book.SnapToRoad(cursor,ScreenWorldRadius(Event.current.mousePosition),out var snapped,0,excludedRoad) &&
                (ScreenPoint(snapped)-Event.current.mousePosition).sqrMagnitude<=16*16)
            {
                relationKey=default;
                activeSnapPoint=snapped;
                activeSnapLabel=book.NearestEndpoint(snapped,0,1e-6,out _)!=0?
                    L("Connect to node","Conectar ao nó"):L("On road axis","No eixo da via");
                return snapped;
            }

            var references=AlignmentGuides.Nearby(book,cursor,120,3,excludedRoad);
            var lines=AlignmentGuides.Lines(references,path.Start);
            lines.AddRange(AlignmentGuides.Lines(references,path.End));
            var previous=relationKey;
            var handle=new RelationRequest{Active=true,Handle=true,Start=path.Start,Finish=path.End,Road=excludedRoad};
            bool related=Relate(cursor,handle,lines,out var relatedPoint);
            var relationHit=relation;
            if(TryGuideIntersection(cursor,pixel,references,out var intersection) &&
                !(related && EndAlignment.Precedes(relationHit.Value,intersection,cursor,previous)) ||
                TryGuideIntersection(cursor,pixel,lines,out intersection) &&
                !(related && EndAlignment.Precedes(relationHit.Value,intersection,cursor,previous)))
            {
                ClearGuideState();
                relationKey=default;
                guideIntersection=intersection;
                guideAxis=intersection.First.Direction;
                guideFoot=intersection.First.Origin;
                activeGuideLabel=L("Guide intersection","Interseção das guias");
                guideHeld=held=true;
                return intersection.Position;
            }
            if(related){held=true;return relatedPoint;}

            double best=double.PositiveInfinity;
            Point result=cursor;
            double angularFactor=System.Math.Sin(3*System.Math.PI/180);
            foreach(var line in lines)
            {
                var offset=cursor-line.Origin;
                if(offset.Length<.001 || System.Math.Abs(offset.Dot(line.Direction.Left))>offset.Length*angularFactor)continue;
                var target=line.Origin+line.Direction*offset.Dot(line.Direction);
                double pixels=(ScreenPoint(target)-pixel).magnitude;
                double priority=2;
                foreach(var reference in references)
                    if(reference.RoadId==line.RoadId)
                    {priority=reference.Distance/120;break;}
                if(pixels>12 || pixels+priority>=best)continue;
                best=pixels+priority;
                result=target;
                activeGuide=line;
                guideAnchor=line.Origin;
                guideAngle=line.Angle;
                activeGuideLabel=line.Angle==0?L("Parallel","Paralela"):Number(line.Angle)+"°";
                parallelGuide=line.Angle==0;
                diagonalGuide=line.Angle==45;
                foreach(var reference in references)
                    if(reference.RoadId==line.RoadId)
                    {guideAxis=reference.Direction;guideFoot=reference.Foot;break;}
                if(!guideAxis.HasValue)guideAxis=line.Direction;
            }
            held=guideHeld=best<double.PositiveInfinity;
            return result;
        }

        // Relação entre a ponta em edição e uma ponta livre próxima. A sugestão é só posição:
        // a conexão continua dependendo da confirmação do traçado ou da revisão.
        private bool Relate(Point cursor,RelationRequest request,IReadOnlyList<AlignmentGuide> lines,out Point position)
        {
            position=cursor;
            relation=null;
            if(!request.Active || !magnet){relationKey=default;return false;}
            double tolerance=ScreenWorldRadius(ScreenPoint(cursor));
            EndAlignment hit;
            bool found;
            if(request.Handle)
                found=book.AlignHandle(cursor,tolerance,request.Start,request.Finish,request.Road,lines,relationKey,out hit);
            else
            {
                Point? approach=null;
                if(request.Moving!=0){if(book.ArrivalAt(request.Moving,cursor,out var arrival))approach=arrival;}
                else if(request.From.HasValue && (cursor-request.From.Value).Length>.001)approach=cursor-request.From.Value;
                var query=new EndAlignmentQuery{Cursor=cursor,Tolerance=tolerance,Approach=approach,
                    MovingNode=request.Moving,AnchorNode=request.Anchor,ExcludedRoad=request.Road,
                    Guides=lines,Previous=relationKey};
                found=book.AlignEnd(query,out hit);
            }
            relationKey=found?hit.Key:default;
            if(!found)return false;
            relation=hit;
            activeGuideLabel=RelationLabel(hit);
            guideHeld=true;
            position=hit.Position;
            return true;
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
            activeSnapPoint=null;
            guideAngle=0;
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
                    Stroke(ScreenPoint(hit.Position-direction*18),ScreenPoint(hit.Position+direction*18),color,1.4f,true);
                }
                Draw(hit.First,tint);
                Draw(hit.Second,Color.white);
                Marker(hit.Position,13,Cyan);
                if(shapingRoad!=0 || draggedNode!=0)
                    DimensionPill(ScreenPoint(hit.Position),activeGuideLabel,new Vector2(0,20));
                return;
            }
            if(!activeGuide.HasValue)return;
            var active=activeGuide.Value;
            var direction=active.Direction;
            if((target-guideAnchor).Dot(direction)<0)direction=direction*-1;
            Stroke(ScreenPoint(guideAnchor-direction*18),ScreenPoint(target+direction*18),tint,1.3f,true);
            if((shapingRoad!=0 || draggedNode!=0) && !string.IsNullOrEmpty(activeGuideLabel))
                DimensionPill(ScreenPoint(target),activeGuideLabel,new Vector2(0,20));
            if(!guideFoot.HasValue || !parallelGuide || curve)return;
            var foot=guideFoot.Value;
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
            var v=view.WorldToScreenPoint(new Vector3((float)point.X,0,(float)point.Z));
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
            if(!HasJunction(cursor))Marker(cursor,22,tint);
            var direction=cursor-anchor;
            if(direction.Length<.01)return;
            if(held)DrawAlignmentGuide(cursor,tint);
            var reference=guideAxis ?? incoming ?? new Point(1,0);
            double angle=System.Math.Atan2(reference.Left.Dot(direction),reference.Dot(direction));
            string text=Number(System.Math.Abs(angle)*180/System.Math.PI)+"°"+(held && !relation.HasValue?(diagonalGuide?L("  ·  diagonal","  ·  diagonal"):parallelGuide?L("  ·  parallel","  ·  paralela"):L("  ·  perpendicular","  ·  perpendicular")):"");
            DrawAngleDimension(anchor,reference,direction,text,tint,Vector2.zero);
        }
    }
}
