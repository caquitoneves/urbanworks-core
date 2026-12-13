using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool multi,groupDown,boxSelect,groupReview;
        private Vector2 groupOrigin;
        private NetworkPick groupPick;
        private readonly HashSet<long> groupRoads=new HashSet<long>(),groupNodes=new HashSet<long>();
        private readonly HashSet<(long node,long arc)> groupArcs=new HashSet<(long,long)>();
        private int GroupCount=>groupArcs.Count+groupRoads.Count+groupNodes.Count;
        private void ClearGroup()
        {
            groupArcs.Clear();groupRoads.Clear();groupNodes.Clear();multi=groupDown=boxSelect=groupReview=false;
        }

        private void GroupInput(WorldEvent ev,bool blocked,Vector2 pixel)
        {
            if(ev.type==EventType.Repaint)
            {
                if(!displaced)
                {
                    foreach(var arc in groupArcs)HighlightArc(arc.node,arc.arc);
                    foreach(long id in groupRoads)
                    {
                        var road=book.Road(id);
                        if(road!=null)HighlightAxis(road,default);
                    }
                    foreach(long id in groupNodes)if(book.TryNode(id,out var p))Marker(p,24,Cyan);
                }
                if(groupDown && boxSelect)
                {
                    var color=GUI.color;GUI.color=new Color(.12f,.72f,1,.22f);
                    GUI.DrawTexture(Box(),Texture2D.whiteTexture);GUI.color=color;
                }
                if(displaced)
                {
                    DrawSpatialDiagnostic();
                    DimensionPill(pixel,proposal==null?LocalMessage(message):Meters((Project(pixel)-Project(groupOrigin)).Length),new Vector2(0,-32));
                }
            }
            Rect Box()=>Rect.MinMaxRect(Mathf.Min(groupOrigin.x,pixel.x),Mathf.Min(groupOrigin.y,pixel.y),
                Mathf.Max(groupOrigin.x,pixel.x),Mathf.Max(groupOrigin.y,pixel.y));
            if(!groupDown)
            {
                if(blocked || ev.type!=EventType.MouseDown || ev.button!=0)
                {CameraGesture(ev,pixel,blocked);return;}
                if(cameraButton>=0)return;
                groupDown=true;groupOrigin=pixel;
                groupPick=book.Pick(Project(pixel),PixelRadius(pixel,14));
                boxSelect=groupPick.IsEmpty;
                ev.Use();return;
            }
            if(ev.type==EventType.MouseDown && ev.button==1){EndMove();ev.Use();return;}
            if(ev.button!=0 || (ev.type!=EventType.MouseDrag && ev.type!=EventType.MouseUp))return;
            bool release=ev.type==EventType.MouseUp;
            ev.Use();
            if(blocked){if(release)EndMove();return;}
            if(groupPick.Kind==PickKind.Arc)
            {
                if(release)
                {
                    groupDown=false;
                    var keyArc=(groupPick.NodeId,groupPick.ArcId);
                    if(!groupArcs.Add(keyArc))groupArcs.Remove(keyArc);
                    actionNote=null;
                }
                return;
            }
            var set=groupPick.Kind==PickKind.Road?groupRoads:groupNodes;
            long key=groupPick.Kind==PickKind.Road?groupPick.RoadId:groupPick.NodeId;
            if(!displaced && (pixel-groupOrigin).sqrMagnitude<16)
            {
                if(release)
                {
                    groupDown=false;
                    if(boxSelect){groupArcs.Clear();groupNodes.Clear();groupRoads.Clear();}
                    else if(!set.Add(key))set.Remove(key);
                }
                return;
            }
            if(boxSelect)
            {
                if(!release)return;
                var rect=Box();
                foreach(var pair in book.Layout.Rings)
                {
                    var ring=pair.Value;
                    foreach(var arc in ring.Graph.Arcs.Values)
                        if(rect.Contains(ScreenPoint(ring.At(ring.Center.Value,arc.Start+arc.Sweep*.5,ring.Radius))))
                            groupArcs.Add((pair.Key,arc.Id));
                    foreach(var n in ring.Graph.Nodes)
                        if(rect.Contains(ScreenPoint(ring.At(ring.Center.Value,n.Value,ring.Radius))))groupNodes.Add(n.Key);
                }
                for(int i=0;i<book.Count;i++)
                {
                    var r=book[i];
                    bool inside=true;
                    foreach(var p in r.Path.Axis)if(!rect.Contains(ScreenPoint(p))){inside=false;break;}
                    if(inside)groupRoads.Add(r.Id);
                    else
                    {
                        if(rect.Contains(ScreenPoint(r.Path.Start)))groupNodes.Add(r.StartId);
                        if(rect.Contains(ScreenPoint(r.Path.End)))groupNodes.Add(r.EndId);
                    }
                }
                groupDown=false;return;
            }
            if(groupArcs.Count!=0){if(release)groupDown=false;return;}
            if(!set.Contains(key))set.Add(key);
            displaced=true;
            proposal=book.MoveGroup(groupRoads,groupNodes,Project(pixel)-Project(groupOrigin),out message,out diagnostic);
            RenderProposal();
            if(!release)return;
            groupDown=false;
            if(proposal==null)EndMove();
            else groupReview=frozen=true;
        }
    }
}
