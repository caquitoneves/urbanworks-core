using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private enum LotAnchorState { Idle, Hover, Short, Occupied, Anchored }
        private readonly List<(Point point,double station,LotAnchorState state)> lotAnchors =
            new List<(Point point,double station,LotAnchorState state)>(2);
        private readonly List<(Point point,LotAnchorState state)> roadAnchorVisuals =
            new List<(Point point,LotAnchorState state)>(4);
        private Mesh lotAnchorQuad;
        private Material lotAnchorMaterial;
        private MaterialPropertyBlock lotAnchorProperties;
        private AnchorBloom anchorBloom;
        private static readonly int AnchorHalo = Shader.PropertyToID("_Halo");
        private static readonly int AnchorStrength = Shader.PropertyToID("_Strength");
        private static readonly int AnchorBeam = Shader.PropertyToID("_Beam");
        private static readonly int AnchorShape = Shader.PropertyToID("_Shape");

        private bool HasHighlightedLotAnchor =>
            lotAnchors.Exists(anchor=>anchor.state==LotAnchorState.Hover);

        private void QueueRoadAnchor(Point point,bool active)
        {
            if(lotMode || ringTool || activeRim!=0)return;
            var state=active?LotAnchorState.Hover:LotAnchorState.Idle;
            var visual=(point,state);
            for(int i=0;i<roadAnchorVisuals.Count;i++)
                if((roadAnchorVisuals[i].point-point).Length<.001)
                {
                    if(active)roadAnchorVisuals[i]=visual;
                    return;
                }
            if(roadAnchorVisuals.Count<4)roadAnchorVisuals.Add(visual);
            else if(active)
                for(int i=roadAnchorVisuals.Count-1;i>=0;i--)
                    if(roadAnchorVisuals[i].state==LotAnchorState.Idle){roadAnchorVisuals[i]=visual;break;}
        }

        private void DrawLotAnchors()
        {
            if(orbitMode || ringTool || (lotMode? !lotGhostVisible && (!magnet || lotAnchors.Count==0):roadAnchorVisuals.Count==0))return;
            if(!lotAnchorQuad)
            {
                lotAnchorQuad=new Mesh
                {
                    name="Lot anchor billboard",
                    vertices=new[]{new Vector3(-.5f,-.5f),new Vector3(.5f,-.5f),
                        new Vector3(.5f,.5f),new Vector3(-.5f,.5f)},
                    uv=new[]{Vector2.zero,Vector2.right,Vector2.one,Vector2.up},
                    triangles=new[]{0,1,2,0,2,3}
                };
                lotAnchorMaterial=new Material(Resources.Load<Shader>("LotAnchor"));
                lotAnchorProperties=new MaterialPropertyBlock();
                if(view.allowHDR)
                {
                    anchorBloom=view.gameObject.AddComponent<AnchorBloom>();
                }
            }

            if(!lotMode)
            {
                foreach(var entry in roadAnchorVisuals)
                    DrawAnchor(entry.point,entry.state,new Color32(34,211,238,255));
                return;
            }
            foreach(var entry in lotAnchors)
            {
                var state=entry.state;
                if(reviewingLot && lotDiagnostic.Refusal!=Urbanworks.Application.LotRefusal.None)
                    state=LotAnchorState.Occupied;
                DrawAnchor(entry.point,state,new Color32(255,138,61,255));
            }
            if(lotGhostVisible && !HasHighlightedLotAnchor)
                DrawAnchor(lotCursor,LotAnchorState.Hover,lotCursorSnapped?
                    new Color32(255,138,61,255):new Color32(34,211,238,255));
        }

        private static readonly Quaternion HorizontalHalo = Quaternion.Euler(90,0,0);

        private void DrawAnchor(Point point,LotAnchorState state,Color idleHalo)
        {
            float wave=Mathf.Sin(Time.unscaledTime*Mathf.PI);
            float elevation=1.02f+(state==LotAnchorState.Idle ? .02f*wave : 0);
            var root=new Vector3((float)point.X,GroundAt(point),(float)point.Z);
            var center=root+Vector3.up*elevation;
            var viewport=view.WorldToViewportPoint(center);
            if(viewport.z<=0 || viewport.x<0 || viewport.x>1 || viewport.y<0 || viewport.y>1)return;

            bool active=state==LotAnchorState.Hover;
            bool confirmed=state==LotAnchorState.Anchored;
            bool muted=state==LotAnchorState.Short;
            bool conflict=state==LotAnchorState.Occupied;
            float height=view.orthographic?view.orthographicSize*2:
                2*viewport.z*Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f);
            float pixel=height/Mathf.Max(1,view.pixelHeight);
            float scale=active ? 1.13f : 1;
            // Keep a few pixels of glow visible in the plan camera at city zoom.
            float haloDiameter=(lotMode?Mathf.Clamp(pixel*11,.56f,4.5f):Mathf.Clamp(pixel*4,.56f,1.4f))*scale;
            Color halo=idleHalo;
            if(conflict)halo=new Color32(229,72,77,255);
            else if(muted)halo=new Color32(151,123,102,255);
            float pulse=state==LotAnchorState.Idle ? 1+.08f*wave : 1;
            float opacity=active ? .85f : confirmed ? .34f : .45f;
            lotAnchorProperties.SetColor(AnchorHalo,halo);
            lotAnchorProperties.SetFloat(AnchorStrength,opacity*pulse);
            lotAnchorProperties.SetFloat(AnchorBeam,(active ? 1 : .78f)*pulse);
            Draw(0,center,HorizontalHalo,Vector3.one*haloDiameter);
            if(muted || conflict)return;

            var rotation=Quaternion.Euler(0,view.transform.eulerAngles.y,0);
            float beamHeight=lotMode?Mathf.Clamp(pixel*11,1.06f,3.5f):1.06f;
            float beamWidth=lotMode?Mathf.Clamp(pixel*1.8f,.19f,.76f):.19f;
            Draw(1,center,rotation,new Vector3(beamWidth*scale,beamHeight*scale,1));
            Draw(2,root+Vector3.up*(elevation*.5f),rotation,new Vector3(.12f,elevation,1));
            if(anchorBloom)anchorBloom.MarkVisible();
        }

        private void Draw(float shape,Vector3 center,Quaternion rotation,Vector3 scale)
        {
            lotAnchorProperties.SetFloat(AnchorShape,shape);
            Graphics.DrawMesh(lotAnchorQuad,Matrix4x4.TRS(center,rotation,scale),lotAnchorMaterial,0,
                view,0,lotAnchorProperties,ShadowCastingMode.Off,false);
        }
    }
}
