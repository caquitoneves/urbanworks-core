using UnityEngine;
using UnityEngine.InputSystem;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool orbitMode;
        private bool preserveToolOnOrbit;
        private bool cameraPanStarted;
        private bool CameraLeftGesture => !frozen &&
            (lotPressed || lotOperationStart.HasValue || draggedNode!=0 || shapingRoad!=0 || groupDown || ringDrag!=0);

        // A interface decide onde o gesto começa. O movimento continua mesmo
        // ao passar pelo HUD, sem depender de MouseDrag ou Event.delta.
        private bool CameraGesture(WorldEvent ev,Vector2 mouse,bool blocked)
        {
            if(cameraButton>=0)return true;
            if(blocked)return true;
            if(ev.type==EventType.MouseDown && (ev.button==1 || ev.button==2 || (ev.button==0 && (!drawing || orbitMode))))
            {
                cameraButton=ev.button;
                preserveToolOnOrbit=ev.alt || lotMode || drawing || ringTool;
                rotating=cameraButton==1 || (cameraButton==0 && orbitMode);
                moving=!rotating;
                cameraPanStarted=false;
                rotated=false;
                press=previousPointer=mouse;
                ev.Use();
                return true;
            }
            if(ev.type!=EventType.ScrollWheel)return false;
            var anchor=Project(mouse);
            view.orthographicSize=Mathf.Clamp(view.orthographicSize*Mathf.Exp(ev.delta.y*.055f),12,380);
            PositionCamera();
            PanTo(anchor-Project(mouse));
            ev.Use();
            return true;
        }

        private void PanTo(Domain.Point delta)
        {
            focus=Vector3.ClampMagnitude(focus+new Vector3((float)delta.X,0,(float)delta.Z),2500);
            PositionCamera();
        }

        private void TrackCamera()
        {
            var device=UnityEngine.InputSystem.Mouse.current;
            if(device==null){cameraButton=-1;moving=rotating=false;return;}
            var screen=device.position.ReadValue();
            var mouse=new Vector2(Mathf.Clamp(screen.x,0,Screen.width),Mathf.Clamp(Screen.height-screen.y,0,Screen.height));
            var button=cameraButton==0?device.leftButton:cameraButton==1?device.rightButton:device.middleButton;
            UpdateCameraGesture(mouse,button.isPressed,button.wasReleasedThisFrame);
        }

        private void UpdateCameraGesture(Vector2 mouse,bool pressed,bool released)
        {
            var delta=mouse-previousPointer;
            if(moving)
            {
                bool lotClick=cameraButton==0 && lotMode && !orbitMode;
                if(!lotClick || cameraPanStarted || (mouse-press).sqrMagnitude>=16)
                {
                    PanTo(Project(cameraPanStarted || !lotClick?previousPointer:press)-Project(mouse));
                    cameraPanStarted=true;
                }
            }
            if(rotating && (rotated || (mouse-press).sqrMagnitude>=16))
            {
                if(!rotated)delta=mouse-press;
                rotated=true;
                if(view.orthographic){view.orthographic=false;pitch=86;}
                yaw=Mathf.Repeat(yaw+delta.x*.32f,360);
                pitch=Mathf.Clamp(pitch+delta.y*.24f,32,89);
                PositionCamera();
            }
            previousPointer=mouse;
            if(pressed)return;
            // Clique curto sem arraste seleciona; o mesmo gesto arrastado desloca a câmera.
            if(cameraButton==0 && moving && !frozen && !drawing && !orbitMode && (mouse-press).sqrMagnitude<16)
            {
                if(lotMode && !cameraPanStarted && !lotDefinitionOpen)SelectLotAt(mouse);
                else if(!lotMode)Select(mouse);
            }
            if(cameraButton==1 && !rotated && !frozen && !preserveToolOnOrbit && released)
            {
                if(!drawing && !orbitMode){ClearSelection();ClearGroup();}
                if(orbitMode)orbitMode=false;
                else if(drawing){ResetDraft();drawing=false;catalogOpen=false;}
            }
            cameraButton=-1;
            moving=rotating=false;
        }

        private void PanWithKeys(Keyboard keys)
        {
            if(cameraButton>=0 || CameraLeftGesture || modalOpen || settingsOpen || catalogOpen ||
                hud?.panel?.focusController?.focusedElement!=null || keys.altKey.isPressed || keys.ctrlKey.isPressed)return;
            int right=(keys.dKey.isPressed || keys.rightArrowKey.isPressed ? 1 : 0)-
                (keys.aKey.isPressed || keys.leftArrowKey.isPressed ? 1 : 0);
            int forward=(keys.wKey.isPressed || keys.upArrowKey.isPressed ? 1 : 0)-
                (keys.sKey.isPressed || keys.downArrowKey.isPressed ? 1 : 0);
            if(right==0 && forward==0)return;
            var direction=Quaternion.Euler(0,yaw,0)*new Vector3(right,0,forward).normalized;
            float distance=view.orthographicSize*Time.unscaledDeltaTime;
            PanTo(new Domain.Point(direction.x*distance,direction.z*distance));
        }

    }
}
