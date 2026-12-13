using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    // Alça da curva na via selecionada. Arrastar gera uma prévia descartável;
    // soltar abre a mesma revisão de Confirmar/Cancelar do movimento de nós.
    public sealed partial class SketchView
    {
        private long shapingRoad;
        private Vector2 shapeOrigin;
        private Point shapeGrab;

        private PhysicalRoad SelectedRoad()=>!drawing && selected.Kind==PickKind.Road?book.Road(selected.RoadId):null;

        private void CurveGuides(PhysicalRoad road,Point control,bool valid)
        {
            var tint=valid?new Color(.54f,.87f,1,.9f):Coral;
            var c=ScreenPoint(control);
            Stroke(ScreenPoint(road.Path.Start),c,tint,1.4f,true);
            Stroke(ScreenPoint(road.Path.End),c,tint,1.4f,true);
            Marker(control,19,valid?Cyan:Coral);
        }

        private bool HandleCurve(WorldEvent ev,bool blocked)
        {
            if(moving || rotating || draggedNode!=0)return false;
            var pixel=ev.mousePosition;
            if(shapingRoad==0)
            {
                var road=SelectedRoad();
                if(road==null)return false;
                var control=road.Path.Control;
                if(ev.type==EventType.Repaint){CurveGuides(road,control,true);return false;}
                if(blocked || ev.type!=EventType.MouseDown || ev.button!=0)return false;
                if((ScreenPoint(control)-pixel).sqrMagnitude>14*14)return false;
                shapingRoad=road.Id;
                shapeOrigin=pixel;
                shapeGrab=control-Project(pixel);
                targetNode=control;
                displaced=false;
                ev.Use();
                return true;
            }
            if(ev.type==EventType.MouseDown && ev.button==1){EndMove();ev.Use();return true;}
            if(ev.type==EventType.MouseDrag && ev.button==0 && !blocked)
            {
                if(!displaced && (pixel-shapeOrigin).sqrMagnitude>=9)displaced=true;
                if(displaced)ShapePreview(Project(pixel)+shapeGrab);
                ev.Use();
            }
            if(ev.type==EventType.Repaint)
            {
                var road=book.Road(shapingRoad);
                if(road!=null)CurveGuides(road,targetNode,!displaced || proposal!=null);
                if(displaced){JunctionMarkers();DrawSpatialDiagnostic();}
                if(displaced && proposal!=null)DrawCurveDimensions();
                if(displaced && guideHeld)DrawAlignmentGuide(targetNode,Cyan);
                if(displaced && activeSnapPoint.HasValue)
                {
                    Marker(activeSnapPoint.Value,13,Cyan);
                    PointerLabel(ScreenPoint(activeSnapPoint.Value),activeSnapLabel);
                }
                if(displaced && proposal==null && !blocked && !string.IsNullOrEmpty(message))
                    GUI.Label(new Rect(Mathf.Clamp(pixel.x-145,0,Mathf.Max(0,Screen.width-290)),
                        Mathf.Max(70,pixel.y-50),290,32),LocalMessage(message),caption);
            }
            if(ev.type==EventType.MouseUp && ev.button==0)
            {
                if(displaced && !blocked)ShapePreview(Project(pixel)+shapeGrab);
                if(blocked || !displaced || proposal==null)EndMove();
                else frozen=true;
                ClearGuideState();
                ev.Use();
            }
            return true;
        }

        private void DrawCurveDimensions()
        {
            var original=book.Road(shapingRoad);
            if(original==null || proposal==null)return;
            PhysicalRoad edited=null;
            foreach(var road in proposal.After)
                if(road.Id==shapingRoad){edited=road;break;}
            if(edited==null)return;

            DrawPathDimensions(edited.Path);
            void Join(long id,bool start)
            {
                string grade=book.Continuity(id,edited.Id,edited.Path,start);
                if(grade=="")return;
                string hint=grade=="G0"?L(" · corner"," · quebra de direção"):
                    grade=="G1"?L(" · tangent"," · tangente"):L(" · smooth"," · suave");
                DimensionPill(ScreenPoint(start?edited.Path.Start:edited.Path.End),grade+hint,new Vector2(0,-32));
            }
            Join(edited.StartId,true);Join(edited.EndId,false);
            double startAngle=AngleDegrees(original.Path.TangentAt(0),edited.Path.TangentAt(0));
            double endAngle=AngleDegrees(original.Path.TangentAt(1),edited.Path.TangentAt(1));
            DrawAngleDimension(edited.Path.Start,original.Path.TangentAt(0),edited.Path.TangentAt(0),
                "Δθ "+Number(startAngle)+"°",Cyan,new Vector2(0,38));
            DrawAngleDimension(edited.Path.End,original.Path.TangentAt(1),edited.Path.TangentAt(1),
                "Δθ "+Number(endAngle)+"°",Cyan,new Vector2(0,-38));
        }

        private void ShapePreview(Point control)
        {
            var original=book.Road(shapingRoad);
            if(original!=null)control=Resolve(new SpatialQuery{Gesture=SpatialGesture.Reshape,
                Cursor=control,Anchor=original.Path.Start,Finish=original.Path.End,Road=shapingRoad});
            targetNode=control;
            proposal=book.Reshape(shapingRoad,control,out message,out diagnostic);
            RenderProposal();
        }

        private void Straighten()
        {
            var road=SelectedRoad();
            if(road==null)return;
            var change=book.Straighten(road.Id,out message);
            if(change!=null && book.Commit(change))Bake();
        }
    }
}
