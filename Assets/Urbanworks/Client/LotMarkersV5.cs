using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private static readonly Color RoadDisc = new Color32(34,211,238,255);
        private static readonly Color FrontageDisc = new Color32(255,138,61,255);
        private static readonly Color MarkerWhite = new Color32(244,247,245,255);
        private const int DiscSegments=48;
        private static readonly Vector2[] DiscCircle=CreateDiscCircle();
        private readonly Vector2[] discBase=new Vector2[DiscSegments],discTop=new Vector2[DiscSegments],
            discSnap=new Vector2[DiscSegments];
        private readonly List<Point> anchoredFrontagePoints=new List<Point>(4);
        private Material surveyDiscMaterial;

        private void DrawSurveyDiscs()
        {
            if(orbitMode || ringTool)return;
            if(!lotMode)
            {
                foreach(var entry in roadAnchorVisuals)
                    DrawSurveyDisc(entry.point,RoadDisc,entry.state,snap:entry.state==LotAnchorState.Hover);
                return;
            }
            DrawLockedFrontageDiscs();
            DrawLotEditControls();
            if(!lotGhostVisible && (!magnet || lotAnchors.Count==0))return;
            Point? selectedPoint=null;
            if(selectedLotVertex>=0 && book.Lots.TryGet(selectedLot,out var lot) &&
                selectedLotVertex<lot.Boundary.Vertices.Count)
                selectedPoint=lot.Boundary.Vertices[selectedLotVertex];
            foreach(var entry in lotAnchors)
            {
                if(HasLockedFrontageDisc(entry.point))continue;
                var state=reviewingLot && lotDiagnostic.Refusal!=LotRefusal.None?
                    LotAnchorState.Occupied:entry.state;
                bool snap=lotGhostVisible && lotCursorSnapped && SameMarkerPoint(entry.point,lotCursor);
                DrawSurveyDisc(entry.point,FrontageDisc,state,
                    selectedPoint.HasValue && SameMarkerPoint(entry.point,selectedPoint.Value),snap);
            }
            if(lotGhostVisible && !HasHighlightedLotAnchor)
            {
                if(HasLockedFrontageDisc(lotCursor))return;
                foreach(var entry in lotAnchors)
                    if(SameMarkerPoint(entry.point,lotCursor))return;
                DrawSurveyDisc(lotCursor,lotCursorSnapped?FrontageDisc:RoadDisc,LotAnchorState.Hover,
                    selectedPoint.HasValue && SameMarkerPoint(lotCursor,selectedPoint.Value),lotCursorSnapped);
            }
        }

        private static bool SameMarkerPoint(Point a,Point b) => (a-b).Length<.001;

        private void DrawLockedFrontageDiscs()
        {
            anchoredFrontagePoints.Clear();
            if(!book.Lots.TryGet(selectedLot,out var lot) || !lot.Definition.IsLocked ||
                book.Lots.Assessment(selectedLot) is not LotAssessment assessment)return;
            var vertices=lot.Boundary.Vertices;
            foreach(var frontage in assessment.Frontages)
            {
                int edge=frontage.Reference.EdgeIndex;
                var start=vertices[edge];
                var direction=(vertices[(edge+1)%vertices.Count]-start)*(1/lot.Boundary.EdgeLength(edge));
                foreach(var support in frontage.Supports)
                {
                    if(!support.HasContact || support.Ambiguous)continue;
                    DrawEnd(start+direction*support.Start);
                    DrawEnd(start+direction*support.End);
                }
            }

            void DrawEnd(Point point)
            {
                if(HasLockedFrontageDisc(point))return;
                anchoredFrontagePoints.Add(point);
                DrawSurveyDisc(point,FrontageDisc,LotAnchorState.Anchored);
            }
        }

        private bool HasLockedFrontageDisc(Point point)
        {
            foreach(var existing in anchoredFrontagePoints)
                if(SameMarkerPoint(existing,point))return true;
            return false;
        }

        private bool HasSurveyFrontageDisc(Point point)
        {
            if(!magnet)return false;
            foreach(var entry in lotAnchors)
                if(SameMarkerPoint(entry.point,point))return true;
            return false;
        }

        private void DrawSurveyDisc(Point point,Color color,LotAnchorState state=LotAnchorState.Idle,
            bool selected=false,bool snap=false)
        {
            if(Event.current.type!=EventType.Repaint)return;
            var position=new Vector3((float)point.X,GroundAt(point),(float)point.Z);
            var ground=view.WorldToScreenPoint(position);
            if(ground.z<=view.nearClipPlane)return;
            bool conflict=state==LotAnchorState.Occupied;
            bool unavailable=state==LotAnchorState.Short;
            bool active=state==LotAnchorState.Hover;
            snap &= !conflict && !unavailable;
            selected &= !conflict && !unavailable;
            if(conflict)color=new Color32(229,72,77,255);
            if(unavailable)color=new Color32(110,118,129,255);
            float scale=Screen.height/1080f;
            float diameter=30f*scale*(snap?1.12f:active?1.08f:1f);
            float radiusOnScreen=diameter*(snap?.87f:.62f);
            if(SurveyCovered(new Rect(ground.x-radiusOnScreen,Screen.height-ground.y-radiusOnScreen-4,
                2*radiusOnScreen,2*radiusOnScreen+4)))return;
            float halfView=view.orthographic?view.orthographicSize:
                ground.z*Mathf.Tan(view.fieldOfView*.5f*Mathf.Deg2Rad);
            float pixelsPerMetre=view.pixelHeight/(2*halfView);
            // The cap bounds the marker footprint at the far edge of the camera range.
            float radius=Mathf.Min(diameter/(2*pixelsPerMetre),96f);
            float verticalPixelsPerMetre=pixelsPerMetre*Mathf.Abs(view.transform.up.y);
            float thickness=Mathf.Min(3.5f*scale/Mathf.Max(verticalPixelsPerMetre,.001f),radius*.55f);
            if(view.orthographic && verticalPixelsPerMetre<.01f)thickness=0;
            var roof=position+Vector3.up*thickness;
            var center=ProjectDiscPoint(roof);
            for(int i=0;i<DiscSegments;i++)
            {
                var unit=DiscCircle[i];
                var offset=new Vector3(unit.x,0,unit.y)*radius;
                discBase[i]=ProjectDiscPoint(position+offset);
                discTop[i]=ProjectDiscPoint(roof+offset);
                if(snap)discSnap[i]=ProjectDiscPoint(roof+offset*1.6f);
            }

            if(!surveyDiscMaterial)
            {
                surveyDiscMaterial=new Material(Shader.Find("Hidden/Internal-Colored"))
                {
                    hideFlags=HideFlags.HideAndDontSave
                };
                surveyDiscMaterial.SetInt("_SrcBlend",(int)UnityEngine.Rendering.BlendMode.SrcAlpha);
                surveyDiscMaterial.SetInt("_DstBlend",(int)UnityEngine.Rendering.BlendMode.OneMinusSrcAlpha);
                surveyDiscMaterial.SetInt("_Cull",(int)UnityEngine.Rendering.CullMode.Off);
                surveyDiscMaterial.SetInt("_ZWrite",0);
                surveyDiscMaterial.SetInt("_ZTest",(int)UnityEngine.Rendering.CompareFunction.Always);
            }
            if(!surveyDiscMaterial.SetPass(0))return;
            float opacity=state==LotAnchorState.Anchored?.40f:1f;
            var rim=Tint(color,unavailable?.67f:.94f);
            var edge=Tint(color,.35f);
            var core=Tint(Color.Lerp(color,MarkerWhite,selected?.60f:active?.17f:unavailable?0f:.09f),
                selected?.55f:active?.40f:.36f);
            var wall=Tint(Color.Lerp(color,new Color(.025f,.055f,.07f),.64f),.79f);
            var lip=Tint(Color.Lerp(color,new Color(.07f,.10f,.12f),.45f),.72f);
            var white=Tint(MarkerWhite,.85f);
            float rimWidth=(selected?2f:active?1.55f:1.3f)*scale;
            GL.PushMatrix();
            GL.LoadPixelMatrix(0,Screen.width,Screen.height,0);
            GL.Begin(GL.TRIANGLES);
            for(int i=0;i<DiscSegments;i++)
            {
                int j=(i+1)%DiscSegments;
                var near=(discTop[i]+discTop[j])*.5f-center;
                var drop=(discBase[i]+discBase[j]-discTop[i]-discTop[j])*.5f;
                if(Vector2.Dot(near,drop)>0)
                {
                    Vertex(discTop[i],lip);Vertex(discTop[j],lip);Vertex(discBase[j],wall);
                    Vertex(discTop[i],lip);Vertex(discBase[j],wall);Vertex(discBase[i],wall);
                }
            }
            for(int i=0;i<DiscSegments;i++)
            {
                int j=(i+1)%DiscSegments;
                Vertex(center,conflict?edge:core);Vertex(discTop[i],edge);Vertex(discTop[j],edge);
            }
            if(conflict)
            {
                var inset=Tint(new Color(.17f,.045f,.06f),.58f);
                var right=view.transform.right;
                var across=Vector3.Cross(right,Vector3.up);
                Cut((right+across).normalized,inset);
                Cut((right-across).normalized,inset);
            }
            for(int i=0;i<DiscSegments;i++)
            {
                StrokeRing(discTop,i,rimWidth,rim);
                if(snap)StrokeRing(discSnap,i,1.7f*scale,white);
            }
            GL.End();
            GL.PopMatrix();

            Color Tint(Color rgb,float alpha)
            {
                rgb.a=alpha*opacity;
                return rgb;
            }

            void Cut(Vector3 direction,Color tint)
            {
                var end=direction*(radius*.60f);
                var halfWidth=Vector3.Cross(direction,Vector3.up)*(scale/pixelsPerMetre);
                Quad(ProjectDiscPoint(roof-end+halfWidth),ProjectDiscPoint(roof+end+halfWidth),
                    ProjectDiscPoint(roof+end-halfWidth),ProjectDiscPoint(roof-end-halfWidth),tint);
            }
        }

        private Vector2 ProjectDiscPoint(Vector3 point)
        {
            var pixel=view.WorldToScreenPoint(point);
            return new Vector2(pixel.x,Screen.height-pixel.y);
        }

        private static void StrokeRing(Vector2[] ring,int i,float width,Color tint)
        {
            int j=(i+1)%DiscSegments;
            var n0=Normal(i);
            var n1=Normal(j);
            var clear=new Color(tint.r,tint.g,tint.b,0);
            float solid=Mathf.Max(.10f,width*.5f-.28f);
            const float feather=.56f;
            Quad(ring[i]+n0*solid,ring[j]+n1*solid,ring[j]-n1*solid,ring[i]-n0*solid,tint);
            Feather(n0,n1);
            Feather(-n0,-n1);

            void Feather(Vector2 first,Vector2 last)
            {
                var a=ring[i]+first*solid;
                var b=ring[j]+last*solid;
                var c=b+last*feather;
                var d=a+first*feather;
                Vertex(a,tint);Vertex(b,tint);Vertex(c,clear);
                Vertex(a,tint);Vertex(c,clear);Vertex(d,clear);
            }

            Vector2 Normal(int vertex)
            {
                var tangent=ring[(vertex+1)%DiscSegments]-ring[(vertex+DiscSegments-1)%DiscSegments];
                return Vector2.Perpendicular(tangent).normalized;
            }
        }

        private static void Quad(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color tint)
        {
            Vertex(a,tint);Vertex(b,tint);Vertex(c,tint);
            Vertex(a,tint);Vertex(c,tint);Vertex(d,tint);
        }

        private static void Vertex(Vector2 p,Color tint)
        {
            GL.Color(tint);
            GL.Vertex3(p.x,p.y,0);
        }

        private static Vector2[] CreateDiscCircle()
        {
            var circle=new Vector2[DiscSegments];
            for(int i=0;i<circle.Length;i++)
            {
                float angle=i*(2*Mathf.PI/DiscSegments);
                circle[i]=new Vector2(Mathf.Cos(angle),Mathf.Sin(angle));
            }
            return circle;
        }


        private void PaintLotZoneCube(Painter2D painter,Lot lot,PlanarRegion slabs,float slabHeight)
        {
            var center=LotCentroid(lot.Boundary.Vertices);
            var screen=ProjectMarker(center,2);
            if(screen.z<=0)return;
            bool selected=lot.Id==selectedLot;
            bool hovered=lot.Id==hoverLot;
            var worldCenter=PanelPosition(screen);
            float scale=PanelPosition(screen+Vector3.right*(Screen.height/1080f)).x-worldCenter.x;
            float half=25f*scale*(hovered?1.1f:1f);
            worldCenter.y-=half*1.05f;
            if(slabs!=null)
                for(int i=0;i<slabs.PartCount;i++)
                    foreach(var vertex in slabs[i].Outer)
                        worldCenter.y=Mathf.Min(worldCenter.y,PanelPosition(ProjectMarker(vertex,slabHeight)).y-half-10);
            Color color=LotDefinition.UseOf(lot.Definition.Type) switch
            {
                LotUse.Residential=>new Color32(245,197,66,255),
                LotUse.Commercial=>new Color32(229,72,77,255),
                LotUse.Industrial=>new Color32(139,92,246,255),
                LotUse.Civic=>new Color32(59,130,246,255),
                LotUse.Green=>new Color32(47,191,113,255),
                _=>new Color32(255,138,61,255)
            };
            var north=worldCenter+new Vector2(0,-half);
            var west=worldCenter+new Vector2(-half,-half*.54f);
            var east=worldCenter+new Vector2(half,-half*.54f);
            var middle=worldCenter+new Vector2(0,-half*.08f);
            var bottom=worldCenter+new Vector2(0,half);
            var southwest=worldCenter+new Vector2(-half,half*.54f);
            var southeast=worldCenter+new Vector2(half,half*.54f);
            var lightFace=Color.Lerp(color,MarkerWhite,.20f);
            lightFace.a=.16f;
            var leftFace=color;
            leftFace.a=.15f;
            var rightFace=Color.Lerp(color,new Color(.09f,.12f,.15f),.25f);
            rightFace.a=.13f;
            var edge=selected?Color.Lerp(color,MarkerWhite,.28f):color;
            edge.a=selected?.92f:hovered?.80f:.60f;
            painter.lineWidth=1.5f*scale;
            painter.strokeColor=edge;
            Face(north,east,middle,west,lightFace);
            Face(west,middle,bottom,southwest,leftFace);
            Face(middle,east,southeast,bottom,rightFace);
            if(selected)
            {
                painter.BeginPath();
                painter.MoveTo(north);
                painter.LineTo(east);painter.LineTo(southeast);painter.LineTo(bottom);
                painter.LineTo(southwest);painter.LineTo(west);
                painter.ClosePath();
                painter.strokeColor=new Color(MarkerWhite.r,MarkerWhite.g,MarkerWhite.b,.48f);
                painter.lineWidth=scale;
                painter.Stroke();
            }
            painter.BeginPath();
            painter.Arc(worldCenter+new Vector2(0,half*.16f),1.5f*scale,Angle.Degrees(0),Angle.Degrees(360));
            var core=Color.Lerp(color,MarkerWhite,.42f);
            core.a=.57f;
            painter.fillColor=core;
            painter.Fill();

            void Face(Vector2 a,Vector2 b,Vector2 c,Vector2 d,Color fill)
            {
                const float cut=.055f;
                painter.BeginPath();
                painter.MoveTo(Vector2.Lerp(a,d,cut));
                painter.LineTo(Vector2.Lerp(a,b,cut));painter.LineTo(Vector2.Lerp(b,a,cut));
                painter.LineTo(Vector2.Lerp(b,c,cut));painter.LineTo(Vector2.Lerp(c,b,cut));
                painter.LineTo(Vector2.Lerp(c,d,cut));painter.LineTo(Vector2.Lerp(d,c,cut));
                painter.LineTo(Vector2.Lerp(d,a,cut));painter.ClosePath();
                painter.fillColor=fill;
                painter.Fill();
                painter.Stroke();
            }
        }

        private Vector3 ProjectMarker(Point point,float elevation) =>
            view.WorldToScreenPoint(new Vector3((float)point.X,GroundAt(point)+elevation,(float)point.Z));

        private Vector2 PanelPosition(Vector3 screen) =>
            RuntimePanelUtils.ScreenToPanel(lotFill.panel,new Vector2(screen.x,Screen.height-screen.y));

        private static Point LotCentroid(IReadOnlyList<Point> ring)
        {
            var origin=ring[0];
            double x=0,z=0,sum=0;
            for(int i=0;i<ring.Count;i++)
            {
                var a=ring[i]-origin;
                var b=ring[(i+1)%ring.Count]-origin;
                double cross=a.X*b.Z-b.X*a.Z;
                sum+=cross;
                x+=(a.X+b.X)*cross;
                z+=(a.Z+b.Z)*cross;
            }
            return sum==0?origin:new Point(origin.X+x/(3*sum),origin.Z+z/(3*sum));
        }
    }
}
