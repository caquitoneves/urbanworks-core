using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private enum LotAnchorState { Idle, Hover, Short, Occupied, Anchored }
        private readonly List<(Point point, double station, LotAnchorState state)> lotAnchors =
            new List<(Point point, double station, LotAnchorState state)>(2);
        private Mesh lotAnchorQuad;
        private Material lotAnchorMaterial;
        private MaterialPropertyBlock lotAnchorProperties;

        private bool HasHighlightedLotAnchor =>
            lotAnchors.Exists(anchor=>anchor.state==LotAnchorState.Hover);

        private void DrawLotAnchors()
        {
            if(!lotMode || !magnet || orbitMode || lotAnchors.Count==0)return;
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
            }

            foreach(var entry in lotAnchors)
            {
                var position=new Vector3((float)entry.point.X,GroundAt(entry.point)+.12f,(float)entry.point.Z);
                var viewport=view.WorldToViewportPoint(position);
                if(viewport.z<=0 || viewport.x<0 || viewport.x>1 || viewport.y<0 || viewport.y>1)continue;
                var state=entry.state;
                if(reviewingLot && lotDiagnostic.Refusal!=Urbanworks.Application.LotRefusal.None)
                    state=LotAnchorState.Occupied;
                bool active=state==LotAnchorState.Hover;
                bool confirmed=state==LotAnchorState.Anchored;
                bool muted=state==LotAnchorState.Short;
                bool conflict=state==LotAnchorState.Occupied;
                float height=view.orthographic?view.orthographicSize*2:
                    2*viewport.z*Mathf.Tan(view.fieldOfView*Mathf.Deg2Rad*.5f);
                float size=height*(active?29:confirmed?19:23)/Mathf.Max(1,view.pixelHeight);
                var halo=conflict?new Color32(229,72,77,255):muted?
                    new Color32(151,123,102,255):new Color32(255,138,61,255);
                lotAnchorProperties.SetColor("_Halo",halo);
                lotAnchorProperties.SetFloat("_Strength",active?1:confirmed?.5f:.72f);
                lotAnchorProperties.SetFloat("_Core",muted || conflict?0:active?.23f:.16f);
                lotAnchorProperties.SetFloat("_Ring",active || confirmed?1:0);
                Graphics.DrawMesh(lotAnchorQuad,Matrix4x4.TRS(position,view.transform.rotation,Vector3.one*size),
                    lotAnchorMaterial,0,view,0,lotAnchorProperties,ShadowCastingMode.Off,false);
            }
        }
    }
}
