using System;
using System.Collections.Generic;
using UnityEngine;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private readonly List<(Point Point,bool Frontage)> lotEditNodes=new List<(Point,bool)>();
        private readonly List<(Point Start,Point End)> lotEditSidewalks=new List<(Point,Point)>();
        private Sketchbook lotEditNetwork;
        private long lotEditRevision=-1;
        private LotChange lotRowHover;
        private Point lotRowHoverAt;
        private long lotRowHoverRoad,lotRowHoverRevision=-1;
        private float lotRowHoverFrontage,lotRowHoverDepth;
        private (Point Point,string Text)? lotRowFailure;

        private bool LotEditControlsVisible => lotMode && !lotDefinitionOpen &&
            (drawingLot || vertexDraft!=null || lotOperation==LotOperation.Row);

        private void RefreshLotEditControls()
        {
            if(lotEditNetwork==book && lotEditRevision==book.Revision)return;
            lotEditNetwork=book;
            lotEditRevision=book.Revision;
            lotEditNodes.Clear();
            lotEditSidewalks.Clear();
            var nodes=new HashSet<long>();
            var ends=new HashSet<Point>();
            var sections=new List<(Point left,Point right,double distance)>();
            for(int i=0;i<book.Count;i++)
            {
                var road=book[i];
                for(int j=0;j<road.NodeIds.Count;j++)
                    if(nodes.Add(road.NodeIds[j]))lotEditNodes.Add((road.Position(j),false));
                sections.Clear();
                book.Layout.Sections(road,sections);
                if(sections.Count<2)continue;
                AddSide(road.Id,true);
                AddSide(road.Id,false);
            }

            void AddSide(long id,bool left)
            {
                if(!book.Layout.HasOuterSidewalk(id,left))return;
                Point Edge(int i)=>left?sections[i].left:sections[i].right;
                int sample=1;
                double longest=0;
                for(int i=1;i<sections.Count;i++)
                {
                    double length=(Edge(i)-Edge(i-1)).Length;
                    if(length>longest){longest=length;sample=i;}
                }
                if(longest<=0 || !book.TrySnapLotVertex((Edge(sample-1)+Edge(sample))*.5,.001,
                    out _,out long road,out _,out var interval) || road!=id || !interval.LongEnough)return;
                if(ends.Add(interval.Start))lotEditNodes.Add((interval.Start,true));
                if(ends.Add(interval.End))lotEditNodes.Add((interval.End,true));
                for(int i=1;i<sections.Count;i++)lotEditSidewalks.Add((Edge(i-1),Edge(i)));
            }
        }

        private void DrawLotEditControls()
        {
            if(!LotEditControlsVisible)return;
            RefreshLotEditControls();
            var cursor=WorldCursor();
            int nearest=-1;
            float distance=13*13;
            for(int i=0;i<lotEditNodes.Count;i++)
            {
                var item=lotEditNodes[i];
                if(item.Frontage && !magnet && lotOperation!=LotOperation.Row)continue;
                float delta=(ScreenPoint(item.Point)-cursor).sqrMagnitude;
                if(delta<distance){distance=delta;nearest=i;}
            }
            for(int i=0;i<lotEditNodes.Count;i++)
            {
                var item=lotEditNodes[i];
                if(item.Frontage && !magnet && lotOperation!=LotOperation.Row)continue;
                if(HasSurveyFrontageDisc(item.Point) || lotGhostVisible && SameMarkerPoint(item.Point,lotCursor))continue;
                var pixel=ScreenPoint(item.Point);
                if(pixel.x<0 || pixel.x>Screen.width || pixel.y<0 || pixel.y>Screen.height)continue;
                DrawSurveyDisc(item.Point,item.Frontage?FrontageDisc:RoadDisc,
                    i==nearest?LotAnchorState.Hover:LotAnchorState.Idle);
            }
        }

        private void DrawRowPreview()
        {
            if(lotOperation!=LotOperation.Row || reviewingLot || lotDefinitionOpen)return;
            RefreshLotEditControls();
            foreach(var side in lotEditSidewalks)
                Stroke(ScreenPoint(side.Start),ScreenPoint(side.End),new Color(.13f,.83f,.93f,.66f),2);
            lotAnchors.Clear();
            var cursor=WorldCursor();
            if(cameraButton>=0 || cursor.x<0 || cursor.x>=Screen.width || cursor.y<0 || cursor.y>=Screen.height ||
                OverHud(cursor) || !magnet)return;
            var edge=LotPointer(cursor,out long road,out double station);
            if(road==0)return;
            if(road!=lotRowHoverRoad || !edge.Equals(lotRowHoverAt) || book.Revision!=lotRowHoverRevision ||
                lotRowFrontage.value!=lotRowHoverFrontage || lotRowDepth.value!=lotRowHoverDepth)
            {
                lotRowHoverAt=edge;
                lotRowHoverRoad=road;
                lotRowHoverRevision=book.Revision;
                lotRowHoverFrontage=lotRowFrontage.value;
                lotRowHoverDepth=lotRowDepth.value;
                lotRowHover=PreviewLotRowAt(road,edge,1,out _);
            }
            DrawSurveyDisc(edge,FrontageDisc,LotAnchorState.Hover,snap:true);
            if(lotRowHover!=null)
                DrawLotRing(lotRowHover.Added[0].Boundary.Vertices,LotNeon,2,true);
            DimensionPill(ScreenPoint(edge),"Sidewalk · "+LotMeters(station),new Vector2(14,-26));
        }

        private LotChange PreviewLotRowAt(long road,Point edge,int count,out LotDiagnostic diagnostic)=>
            book.PreviewLotRow(road,edge,lotRowFrontage.value,lotRowDepth.value,count,out diagnostic);

        private (Point Point,string Text) LocateRowFailure(long road,Point start,LotDiagnostic refusal)
        {
            int count=lotRowCount.value;
            Point point=refusal.Location??start;
            if(count<1 || count>64)return (point,"Choose 1–64 lots.");
            int accepted=0,rejected=count;
            LotChange prefix=null;
            while(rejected-accepted>1)
            {
                int length=accepted+(rejected-accepted)/2;
                var attempt=PreviewLotRowAt(road,start,length,out _);
                if(attempt==null)
                    rejected=length;
                else
                {
                    prefix=attempt;
                    accepted=length;
                }
            }
            PreviewLotRowAt(road,start,rejected,out refusal);
            if(refusal.Location is Point location)point=location;
            else if(prefix!=null)
            {
                var vertices=prefix.Added[accepted-1].Boundary.Vertices;
                double farthest=-1;
                foreach(var vertex in vertices)
                    if(book.TrySnapLotVertex(vertex,.002,out var supported,out long id,out _) && id==road &&
                        (supported-start).Length>farthest)
                    {
                        farthest=(supported-start).Length;
                        point=supported;
                    }
            }
            string reason=accepted>0 && refusal.Refusal==LotRefusal.InvalidFrontage?
                "Not enough eligible sidewalk for the next lot.":DescribeLotRefusal();
            return (point,"Lot "+(accepted+1)+" · "+reason);
        }
    }
}
