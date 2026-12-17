using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private struct WorldEvent
        {
            public EventType type;
            public int button;
            public Vector2 mousePosition,delta;
            public KeyCode keyCode;
            public bool control,shift,alt;
            public void Use()=>type=EventType.Used;
        }

        // World gestures and survey graphics use top-left screen coordinates.
        private static Vector2 WorldCursor()
        {
            var p=Mouse.current?.position.ReadValue() ?? new Vector2(-1,-1);
            return new Vector2(p.x,Screen.height-p.y);
        }

        private void ReadWorldInput()
        {
            var point=WorldCursor();
            var mouse=Mouse.current;
            if(mouse!=null)
            {
                Dispatch(mouse.leftButton,0);
                Dispatch(mouse.rightButton,1);
                Dispatch(mouse.middleButton,2);
                var wheel=mouse.scroll.ReadValue().y;
                if(wheel!=0)ProcessWorld(new WorldEvent{type=EventType.ScrollWheel,mousePosition=point,
                    delta=new Vector2(0,-Mathf.Clamp(wheel*3f,-6,6))},point);
            }
            var keys=Keyboard.current;
            if(keys==null)return;
            PanWithKeys(keys);
            Press(keys.escapeKey,KeyCode.Escape);
            Press(keys.deleteKey,KeyCode.Delete);
            Press(keys.enterKey,KeyCode.Return);
            Press(keys.numpadEnterKey,KeyCode.Return);
            Press(keys.zKey,KeyCode.Z);
            Press(keys.yKey,KeyCode.Y);
            Press(keys.spaceKey,KeyCode.Space);
            Press(keys.equalsKey,KeyCode.Equals);
            Press(keys.minusKey,KeyCode.Minus);
            Press(keys.numpadPlusKey,KeyCode.KeypadPlus);
            Press(keys.numpadMinusKey,KeyCode.KeypadMinus);
            Press(keys.digit1Key,KeyCode.Alpha1);
            Press(keys.digit2Key,KeyCode.Alpha2);
            Press(keys.digit3Key,KeyCode.Alpha3);

            void Press(KeyControl key,KeyCode code)
            {
                // Com um comando do HUD em foco, Enter pertence ao HUD, não à ferramenta.
                if((code==KeyCode.Return || code==KeyCode.Space) && hud?.panel?.focusController?.focusedElement!=null)return;
                if(key.wasPressedThisFrame)ProcessWorld(new WorldEvent{type=EventType.KeyDown,keyCode=code,
                    control=keys.ctrlKey.isPressed,shift=keys.shiftKey.isPressed,mousePosition=point},point);
            }
            void Dispatch(ButtonControl button,int index)
            {
                if(button.wasPressedThisFrame)Send(EventType.MouseDown);
                else if(index==0 && button.isPressed && mouse.delta.ReadValue()!=Vector2.zero)Send(EventType.MouseDrag);
                if(button.wasReleasedThisFrame)Send(EventType.MouseUp);
                void Send(EventType type)=>ProcessWorld(new WorldEvent{type=type,button=index,mousePosition=point,
                    alt=Keyboard.current?.altKey.isPressed==true},point);
            }
        }
    }
}
