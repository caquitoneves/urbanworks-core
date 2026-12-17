using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private enum LotAnchorState { Idle, Hover, Short, Occupied, Anchored }
        private readonly List<(Point point,double station,LotAnchorState state,Point tangent)> lotAnchors =
            new List<(Point point,double station,LotAnchorState state,Point tangent)>(2);
        private readonly List<(Point point,Point tangent,LotAnchorState state)> roadAnchorVisuals =
            new List<(Point point,Point tangent,LotAnchorState state)>(4);
        private Mesh lotAnchorQuad;
        private Material lotAnchorMaterial;
        private MaterialPropertyBlock lotAnchorProperties;

        private bool HasHighlightedLotAnchor =>
            lotAnchors.Exists(anchor=>anchor.state==LotAnchorState.Hover);

        private void QueueRoadAnchor(Point point,Alignment axis,bool active)
        {
            if(axis==null || lotMode || ringTool || activeRim!=0)return;
            var state=active?LotAnchorState.Hover:LotAnchorState.Idle;
            var visual=(point,axis.TangentAt(axis.Project(point)),state);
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
            if(orbitMode || ringTool || (lotMode? !magnet || lotAnchors.Count==0:roadAnchorVisuals.Count==0))return;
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

            if(!lotMode)
            {
                foreach(var entry in roadAnchorVisuals)
                    DrawAnchor(entry.point,entry.tangent,entry.state,new Color32(34,211,238,255));
                return;
            }
            foreach(var entry in lotAnchors)
            {
                var state=entry.state;
                if(reviewingLot && lotDiagnostic.Refusal!=Urbanworks.Application.LotRefusal.None)
                    state=LotAnchorState.Occupied;
                DrawAnchor(entry.point,entry.tangent,state,new Color32(255,138,61,255));
            }
        }

        private static readonly Quaternion HorizontalHalo = Quaternion.Euler(90,0,0);

        private void DrawAnchor(Point point,Point tangent,LotAnchorState state,Color idleHalo)
        {
            const float elevation=1.05f;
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
            float size=Mathf.Clamp(pixel*(active?25:confirmed?18:22),1.4f,3.2f);
            Color halo=idleHalo;
            if(conflict)halo=new Color32(229,72,77,255);
            else if(muted)halo=new Color32(151,123,102,255);
            lotAnchorProperties.SetColor("_Halo",halo);
            lotAnchorProperties.SetFloat("_Strength",active?1:confirmed?.48f:.66f);
            lotAnchorProperties.SetFloat("_Ring",active || confirmed?1:0);
            Draw(0,center,HorizontalHalo,Vector3.one*size);
            if(muted || conflict)return;

            var along=new Vector3((float)tangent.X,0,(float)tangent.Z).normalized;
            if(along.sqrMagnitude==0)return;
            var rotation=Quaternion.LookRotation(Vector3.Cross(along,Vector3.up),Vector3.up);
            Draw(1,center,rotation,new Vector3(1.35f,1.8f,1));

            var right=view.transform.right;
            right.y=0;
            if(right.sqrMagnitude>0)
            {
                var tetherRotation=Quaternion.LookRotation(Vector3.Cross(right.normalized,Vector3.up),Vector3.up);
                Draw(2,root+Vector3.up*(elevation*.5f),tetherRotation,new Vector3(Mathf.Max(.12f,pixel*2),elevation,1));
            }
        }

        private void Draw(float shape,Vector3 center,Quaternion rotation,Vector3 scale)
        {
            lotAnchorProperties.SetFloat("_Shape",shape);
            Graphics.DrawMesh(lotAnchorQuad,Matrix4x4.TRS(center,rotation,scale),lotAnchorMaterial,0,
                view,0,lotAnchorProperties,ShadowCastingMode.Off,false);
        }
    }
}
