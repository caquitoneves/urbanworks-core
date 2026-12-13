using System;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private Sketchbook.Change proposal;
        private bool frozen;
        private long draggedNode;
        private Point grabOffset, targetNode;
        private Point dragStartNode;
        private Vector2 dragOrigin;
        private bool displaced;

        private long PickEndpoint(Vector2 pixel,out Point position)
        {
            long best=0;
            Point winner=default;
            float distance=14*14;
            for(int i=0;i<book.Count;i++)
            {
                var road=book[i];
                Consider(road.StartId,road.Path.Start);
                Consider(road.EndId,road.Path.End);
            }
            position=winner;
            return best;

            void Consider(long id,Point point)
            {
                float d=(ScreenPoint(point)-pixel).sqrMagnitude;
                if(d>distance || d==distance && best!=0 && best<=id)return;
                best=id;distance=d;winner=point;
            }
        }

        private void MovePreview(Point location)
        {
            var pixel=Event.current.mousePosition;
            if(magnet && book.SnapToRoad(location,ScreenWorldRadius(pixel),out var snapped,draggedNode) &&
                (ScreenPoint(snapped)-pixel).sqrMagnitude<=16*16)
            {
                ClearGuideState();
                relationKey=default;
                activeSnapPoint=snapped;
                activeSnapLabel=book.NearestEndpoint(snapped,0,1e-6,out _)!=0?
                    L("Connect to node","Conectar ao nó"):L("On road axis","No eixo da via");
                location=snapped;
            }
            else location=Guide(location,dragStartNode,out _,new RelationRequest{Active=true,Moving=draggedNode});
            targetNode=location;
            bool hiddenArms=proposal!=null;
            proposal=book.Move(draggedNode,location,out message,out diagnostic);
            preview.Clear();
            if(proposal==null)
            {
                if(hiddenArms)Bake();
                return;
            }
            if(displaced && !hiddenArms)Bake(draggedNode);
            var buffers=new StripBuffers();
            foreach(var road in proposal.After)buffers.Append(road.Path,null,true);
            buffers.Junctions(proposal.Junctions);
            buffers.Apply(preview);
        }

        private void EndMove()
        {
            displaced=frozen=false;
            draggedNode=0;
            shapingRoad=0;
            ClearGuideState();
            ResetDraft();
            Bake();
        }

        private void ReviewMove()
        {
            if(Event.current.type==EventType.Repaint)
            {
                JunctionMarkers();Marker(targetNode,24,Cyan);
                if(draggedNode!=0)DrawNodeDimensions();
                else if(shapingRoad!=0)DrawCurveDimensions();
            }
            float x=Screen.width*.5f-156;
            GUI.Box(new Rect(x,14,312,52),GUIContent.none,caption);
            GUI.Label(new Rect(x+6,20,92,40),proposal.After.Count+L(" roads"," vias"),normal);
            if(GUI.Button(new Rect(x+100,20,95,40),L("Cancel","Cancelar"),normal))
            {EndMove();return;}
            if(GUI.Button(new Rect(x+200,20,105,40),L("Confirm","Confirmar"),active))
            {
                book.Commit(proposal);
                EndMove();
            }
        }

        private bool HandleEndpoints(Event ev,bool blocked)
        {
            if(moving || rotating)return false;
            var pixel=ev.mousePosition;
            if(draggedNode==0)
            {
                if(blocked || book.Count==0)return false;
                if(ev.type!=EventType.Repaint && !(ev.type==EventType.MouseDown && ev.button==0))return false;
                long id=PickEndpoint(pixel,out var position);
                if(id==0)return false;
                if(ev.type==EventType.Repaint){Marker(position,22,Cyan);return false;}
                draggedNode=id;
                dragStartNode=position;
                dragOrigin=pixel;
                grabOffset=position-Project(pixel);
                targetNode=position;
                ev.Use();
                return true;
            }
            if(ev.type==EventType.MouseDown && ev.button==1)
            {EndMove();ev.Use();return true;}
            if(ev.type==EventType.MouseDrag && ev.button==0 && !blocked)
            {
                if(!displaced && (pixel-dragOrigin).sqrMagnitude>=9)
                {
                    displaced=true;
                }
                if(displaced)MovePreview(Project(pixel)+grabOffset);
                ev.Use();
            }
            if(ev.type==EventType.Repaint)
            {
                if(displaced){JunctionMarkers();DrawSpatialDiagnostic();}
                Marker(targetNode,24,displaced && proposal==null?Coral:Cyan);
                if(displaced && proposal!=null)DrawNodeDimensions();
                if(displaced && guideHeld)DrawAlignmentGuide(targetNode,Cyan);
                if(displaced && activeSnapPoint.HasValue)
                {
                    Marker(activeSnapPoint.Value,13,Cyan);
                    PointerLabel(ScreenPoint(activeSnapPoint.Value),activeSnapLabel);
                }
                if(displaced && proposal==null && !blocked)
                    GUI.Label(new Rect(Mathf.Clamp(pixel.x-145,0,Mathf.Max(0,Screen.width-290)),
                        Mathf.Max(70,pixel.y-50),290,32),LocalMessage(message),caption);
            }
            if(ev.type==EventType.MouseUp && ev.button==0)
            {
                if(displaced && !blocked)MovePreview(Project(pixel)+grabOffset);
                bool tap=!blocked && !displaced;
                if(blocked || !displaced || proposal==null)EndMove();
                if(tap)Select(dragOrigin);
                else frozen=true;
                ClearGuideState();
                ev.Use();
            }
            return true;
        }

        private void DrawNodeDimensions()
        {
            if(proposal==null)return;
            int arm=0;
            foreach(var road in proposal.After)
            {
                var original=book.Road(road.Id);
                if(original==null)continue;
                var oldDirection=original.Outward(draggedNode);
                var newDirection=road.Outward(draggedNode);
                DrawPathDimensions(road.Path);
                float radius=18+arm*9;
                DrawAngleDimension(targetNode,oldDirection,newDirection,
                    "Δθ "+Number(AngleDegrees(oldDirection,newDirection))+"°",Cyan,new Vector2(0,-38),
                    radius,radius+20);
                arm++;
            }
            DimensionPill(ScreenPoint(targetNode),"Δ "+Meters((targetNode-dragStartNode).Length),new Vector2(0,38));
        }

        private void OnApplicationFocus(bool focused)
        {
            if(focused)return;
            cameraButton=-1;
            moving=rotating=false;
            if((draggedNode!=0 || shapingRoad!=0) && !frozen)EndMove();
        }
    }
}
