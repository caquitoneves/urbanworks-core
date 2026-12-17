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
        private Texture2D solidDisc, conflictDisc, discWall, discLight, discRim, snapRim;

        private void DrawSurveyDiscs()
        {
            if(orbitMode || ringTool)return;
            if(!lotMode)
            {
                foreach(var entry in roadAnchorVisuals)
                    DrawSurveyDisc(entry.point,RoadDisc,entry.state,snap:entry.state==LotAnchorState.Hover);
                return;
            }
            if(!lotGhostVisible && (!magnet || lotAnchors.Count==0))return;
            Point? selectedPoint=null;
            if(selectedLotVertex>=0 && book.Lots.TryGet(selectedLot,out var lot) &&
                selectedLotVertex<lot.Boundary.Vertices.Count)
                selectedPoint=lot.Boundary.Vertices[selectedLotVertex];
            foreach(var entry in lotAnchors)
            {
                var state=reviewingLot && lotDiagnostic.Refusal!=LotRefusal.None?
                    LotAnchorState.Occupied:entry.state;
                bool snap=lotGhostVisible && lotCursorSnapped && SameMarkerPoint(entry.point,lotCursor);
                DrawSurveyDisc(entry.point,FrontageDisc,state,
                    selectedPoint.HasValue && SameMarkerPoint(entry.point,selectedPoint.Value),snap);
            }
            if(lotGhostVisible && !HasHighlightedLotAnchor)
            {
                foreach(var entry in lotAnchors)
                    if(SameMarkerPoint(entry.point,lotCursor))return;
                DrawSurveyDisc(lotCursor,lotCursorSnapped?FrontageDisc:RoadDisc,LotAnchorState.Hover,
                    selectedPoint.HasValue && SameMarkerPoint(lotCursor,selectedPoint.Value),lotCursorSnapped);
            }
        }

        private static bool SameMarkerPoint(Point a,Point b) => (a-b).Length<.001;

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
            var projected=view.WorldToScreenPoint(new Vector3((float)point.X,GroundAt(point),(float)point.Z));
            if(projected.z<=0)return;
            if(!solidDisc)CreateSurveyTextures();
            bool conflict=state==LotAnchorState.Occupied;
            bool unavailable=state==LotAnchorState.Short;
            bool active=state==LotAnchorState.Hover;
            bool emphasized=active || snap || selected;
            if(conflict)color=new Color32(229,72,77,255);
            if(unavailable)color=new Color32(110,118,129,255);
            float scale=Screen.height/1080f;
            float diameter=30f*scale*(snap?1.12f:active?1.08f:1f);
            float thickness=3.5f*scale;
            float height=diameter*Mathf.Clamp01(Mathf.Sin(pitch*Mathf.Deg2Rad));
            height=Mathf.Max(height,diameter*.42f);
            var top=new Rect(projected.x-diameter*.5f,Screen.height-projected.y-height*.5f-thickness,
                diameter,height);
            var old=GUI.color;
            float opacity=state==LotAnchorState.Anchored && !selected && !snap ? .40f : 1f;
            Stamp(discWall,new Rect(top.x,top.y+thickness,top.width,top.height),
                Color.Lerp(color,new Color(.03f,.09f,.10f),.54f),.66f);
            Stamp(conflict?conflictDisc:solidDisc,top,color,emphasized?.40f:.35f);
            if(!conflict && !unavailable)
                Stamp(discLight,top,selected?MarkerWhite:Color.Lerp(color,MarkerWhite,.4f),
                    selected?.43f:emphasized?.26f:.17f);
            Stamp(discRim,top,Color.Lerp(color,MarkerWhite,emphasized?.25f:.09f),emphasized?.96f:.76f);
            if(snap && !conflict && !unavailable)
            {
                var ring=new Rect(top.center.x-top.width*.8f,top.center.y-top.height*.8f,
                    top.width*1.6f,top.height*1.6f);
                Stamp(snapRim,ring,MarkerWhite,.85f);
            }
            GUI.color=old;

            void Stamp(Texture2D texture,Rect rect,Color tint,float alpha)
            {
                tint.a=alpha*opacity;
                GUI.color=tint;
                GUI.DrawTexture(rect,texture);
            }
        }

        private void CreateSurveyTextures()
        {
            solidDisc=SurveyTexture("Survey disc face",(x,y,r)=>new Color(1,1,1,Coverage(r)));
            conflictDisc=SurveyTexture("Survey disc incised X",(x,y,r)=>
            {
                float slash=Mathf.Abs(Mathf.Abs(x)-Mathf.Abs(y));
                float inset=(1-Mathf.InverseLerp(.06f,.16f,slash))*(1-Mathf.InverseLerp(.68f,.76f,r));
                float shade=1-.80f*inset;
                return new Color(shade,shade,shade,Coverage(r));
            });
            discWall=SurveyTexture("Survey disc wall",(x,y,r)=>new Color(1,1,1,Coverage(r)*Mathf.Clamp01(y*3+.3f)));
            discLight=SurveyTexture("Survey disc inner light",(x,y,r)=>new Color(1,1,1,Mathf.Exp(-3.8f*r*r)*Coverage(r)));
            discRim=SurveyTexture("Survey disc semantic rim",(x,y,r)=>new Color(1,1,1,
                Coverage(r)*Mathf.SmoothStep(0,1,Mathf.InverseLerp(.82f,.93f,r))));
            snapRim=SurveyTexture("Survey concentric snap",(x,y,r)=>new Color(1,1,1,
                Coverage(r)*Mathf.InverseLerp(.92f,.97f,r)));

            static float Coverage(float radius) => 1-Mathf.InverseLerp(.95f,1f,radius);
        }

        private static Texture2D SurveyTexture(string name,System.Func<float,float,float,Color> shade)
        {
            const int size=128;
            var texture=new Texture2D(size,size,TextureFormat.RGBA32,false)
            {
                name=name,wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
            };
            var pixels=new Color32[size*size];
            for(int j=0;j<size;j++)
                for(int i=0;i<size;i++)
                {
                    float x=(2*i+1f)/size-1,y=(2*j+1f)/size-1;
                    pixels[j*size+i]=shade(x,y,Mathf.Sqrt(x*x+y*y));
                }
            texture.SetPixels32(pixels);
            texture.Apply(false,true);
            return texture;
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
            var fill=color;
            fill.a=selected?.16f:hovered?.14f:.12f;
            var edge=selected?Color.Lerp(color,MarkerWhite,.58f):color;
            edge.a=selected?.92f:hovered?.80f:.60f;
            painter.lineWidth=1.5f*scale;
            painter.strokeColor=edge;
            Face(north,east,middle,west);
            Face(west,middle,bottom,southwest);
            Face(middle,east,southeast,bottom);
            if(selected)
            {
                painter.BeginPath();
                painter.MoveTo(north);
                painter.LineTo(east);painter.LineTo(southeast);painter.LineTo(bottom);
                painter.LineTo(southwest);painter.LineTo(west);
                painter.ClosePath();
                painter.strokeColor=new Color(MarkerWhite.r,MarkerWhite.g,MarkerWhite.b,.68f);
                painter.lineWidth=scale;
                painter.Stroke();
            }
            painter.BeginPath();
            painter.Arc(worldCenter+new Vector2(0,half*.16f),2f*scale,Angle.Degrees(0),Angle.Degrees(360));
            painter.fillColor=new Color(MarkerWhite.r,MarkerWhite.g,MarkerWhite.b,.68f);
            painter.Fill();

            void Face(Vector2 a,Vector2 b,Vector2 c,Vector2 d)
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
