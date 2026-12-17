using UnityEngine;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool orbitMode;

        // A interface decide onde o gesto começa. O movimento continua mesmo
        // ao passar pelo HUD, sem depender de MouseDrag ou Event.delta.
        private bool CameraGesture(WorldEvent ev,Vector2 mouse,bool blocked)
        {
            if(cameraButton>=0)return true;
            if(blocked)return true;
            if(ev.button==1 && drawing && !orbitMode)return false;
            if(ev.type==EventType.MouseDown && (ev.button==1 || ev.button==2 || (ev.button==0 && (!drawing || orbitMode))))
            {
                cameraButton=ev.button;
                rotating=cameraButton==1 || (cameraButton==0 && orbitMode);
                moving=!rotating;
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
            var delta=mouse-previousPointer;
            if(moving)PanTo(Project(previousPointer)-Project(mouse));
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
            var button=cameraButton==0?device.leftButton:cameraButton==1?device.rightButton:device.middleButton;
            if(button.isPressed)return;
            // Clique curto sem arraste seleciona; o mesmo gesto arrastado desloca a câmera.
            if(cameraButton==0 && moving && !frozen && !drawing && !lotMode && !orbitMode && (mouse-press).sqrMagnitude<16)Select(mouse);
            if(cameraButton==1 && !rotated && !frozen && button.wasReleasedThisFrame)
            {
                if(!drawing && !orbitMode){ClearSelection();ClearGroup();}
                if(orbitMode)orbitMode=false;
                else if(drawing){ResetDraft();drawing=false;catalogOpen=false;}
            }
            cameraButton=-1;
            moving=rotating=false;
        }

    }
}
