using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private static Color LotNeon => new Color32(34,230,255,255);

        private void PaintLotFill(MeshGenerationContext context)
        {
            if(lotFill.panel==null)return;
            var painter=context.painter2D;
            foreach(var lot in book.Lots.All)
            {
                if(lotProposal!=null && IsBeingReplaced(lot.Id))continue;
                if(lot.Id==selectedLot)Fill(lot,new Color(.13f,.83f,.96f,.14f));
                else if(lot.Definition.Type!=LotType.Unassigned)Fill(lot,UseTint(lot,.14f));
            }
            if(lotProposal!=null)
                foreach(var lot in lotProposal.Added)
                    Fill(lot,lot.Definition.Type==LotType.Unassigned?new Color(.13f,.83f,.96f,.16f):UseTint(lot,.27f));
            PlanarRegion slabs=null;
            float roof=0;
            if(lotDefinitionOpen && lotShowBuilding && book.Lots.TryGet(selectedLot,out var configured) &&
                configured.Definition.IsLocked && book.Lots.Assessment(selectedLot)?.BuildableRegion is PlanarRegion region)
            {
                slabs=region;
                roof=(float)configured.Definition.MaxHeight;
                PaintLotBuilding(painter,region,configured.Definition.MaxHeight);
            }
            foreach(var lot in book.Lots.All)
                if(lot.Definition.Type!=LotType.Unassigned && (lotProposal==null || !IsBeingReplaced(lot.Id)))
                    PaintLotZoneCube(painter,lot,lot.Id==selectedLot?slabs:null,roof);
            if(lotProposal!=null)
                foreach(var lot in lotProposal.Added)
                    if(lot.Definition.Type!=LotType.Unassigned)
                        PaintLotZoneCube(painter,lot,null,0);

            bool IsBeingReplaced(long id)
            {
                foreach(var removed in lotProposal.Removed)if(removed.Id==id)return true;
                return false;
            }

            void Fill(Lot lot,Color tint)
            {
                var ring=lot.Boundary.Vertices;
                painter.fillColor=tint;
                painter.BeginPath();
                painter.MoveTo(RuntimePanelUtils.ScreenToPanel(lotFill.panel,ScreenPoint(ring[0])));
                for(int i=1;i<ring.Count;i++)
                    painter.LineTo(RuntimePanelUtils.ScreenToPanel(lotFill.panel,ScreenPoint(ring[i])));
                painter.ClosePath();
                painter.Fill();
            }

            static Color UseTint(Lot lot,float opacity)
            {
                var tint=LotTypeColor(lot.Definition.Type);
                tint.a=opacity;
                return tint;
            }
        }

        private void PaintLotBuilding(Painter2D painter,PlanarRegion region,double height)
        {
            // Presentation only: the Core supplies the footprint, including its holes.
            const float storey=3f, thickness=.2f;
            int floors=System.Math.Max(1,(int)(height/storey));
            for(int floor=1;floor<=floors;floor++)
            {
                float top=(float)System.Math.Min(height,floor*storey);
                float bottom=Mathf.Max(0,top-thickness);
                for(int i=0;i<region.PartCount;i++)
                {
                    var part=region[i];
                    var outer=part.Outer;
                    for(int j=0;j<outer.Count;j++)
                    {
                        var a=outer[j];
                        var b=outer[(j+1)%outer.Count];
                        painter.fillColor=new Color(.08f,.60f,.73f,.33f);
                        painter.BeginPath();
                        painter.MoveTo(ProjectFloor(a,bottom));
                        painter.LineTo(ProjectFloor(b,bottom));
                        painter.LineTo(ProjectFloor(b,top));
                        painter.LineTo(ProjectFloor(a,top));
                        painter.ClosePath();
                        painter.Fill();
                    }
                    painter.BeginPath();
                    Trace(outer);
                    for(int h=0;h<part.HoleCount;h++)Trace(part.Hole(h));
                    painter.fillColor=new Color(.13f,.90f,1,.43f);
                    painter.Fill(FillRule.OddEven);
                    painter.lineWidth=1.5f;
                    painter.strokeColor=new Color(.63f,.97f,1,.70f);
                    painter.Stroke();
                }

                void Trace(IReadOnlyList<Point> ring)
                {
                    painter.MoveTo(ProjectFloor(ring[0],top));
                    for(int j=1;j<ring.Count;j++)painter.LineTo(ProjectFloor(ring[j],top));
                    painter.ClosePath();
                }
            }

            Vector2 ProjectFloor(Point point,float elevation)
            {
                var screen=view.WorldToScreenPoint(new Vector3((float)point.X,GroundAt(point)+elevation,(float)point.Z));
                return RuntimePanelUtils.ScreenToPanel(lotFill.panel,new Vector2(screen.x,Screen.height-screen.y));
            }
        }

        private void DrawTerritory()
        {
            foreach (var lot in book.Lots.All)
            {
                bool selectedNow=lotMode && lot.Id==selectedLot;
                bool highlighted=selectedNow || lotMode && (lot.Id==hoverLot || lotMergeSelection.Contains(lot.Id));
                DrawLotRing(lot.Boundary.Vertices,selectedNow?LotNeon:highlighted?Cyan:new Color(.41f,.86f,.91f,.42f),
                    highlighted?2.6f:1.15f);
                if (!lotMode)continue;
                var assessment=book.Lots.Assessment(lot.Id);
                DrawFrontages(lot,assessment);
                if (!selectedNow || reviewingLot || vertexDraft!=null)continue;
                DrawBuildable(assessment);
                if(lot.Definition.IsLocked)continue;
                var vertices=lot.Boundary.Vertices;
                for(int i=0;i<vertices.Count;i++)
                    if(!HasSurveyFrontageDisc(vertices[i]))
                        DrawSurveyDisc(vertices[i],RoadDisc,selected:i==selectedLotVertex);
            }

            if (proposal!=null && !hideDraft && (!displaced || frozen))
                foreach(var delta in proposal.LotAssessments)
                    if (book.Lots.TryGet(delta.LotId,out var affected))
                    {
                        DrawLotRing(affected.Boundary.Vertices,Cyan,2,true);
                        DrawFrontages(affected,delta.After);
                    }
            if (diagnostic is SpatialDiagnostic roadFailure && roadFailure.Kind==SpatialDiagnosticKind.LotIntrusion &&
                book.Lots.TryGet(roadFailure.LotId,out var intruded))
            {
                DrawLotRing(intruded.Boundary.Vertices,Coral,3);
                DrawSurveyDisc(roadFailure.Location,RoadDisc,LotAnchorState.Occupied);
                DimensionPill(ScreenPoint(roadFailure.Location),L("Lot #","Lote #")+roadFailure.LotId+
                    " · "+LotNumber(roadFailure.Area,"#,0.##")+" m²",new Vector2(0,-25));
            }

            if (!lotMode)return;
            Point? lotIssue=lotDiagnostic.Location;
            if (lotDiagnostic.Refusal==LotRefusal.Overlap && book.Lots.TryGet(lotDiagnostic.OtherLotId,out var conflict))
            {
                DrawLotRing(conflict.Boundary.Vertices,Coral,3.5f);
                lotIssue ??=conflict.Boundary.Vertices[0];
            }
            if (lotDiagnostic.Location is Point location)DrawSurveyDisc(location,FrontageDisc,LotAnchorState.Occupied);
            if(lotIssue.HasValue)
                DimensionPill(ScreenPoint(lotIssue.Value),DescribeLotRefusal(),new Vector2(0,-25));
            if (lotProposal!=null)
            {
                if(lotProposal.Added.Count==0)
                    foreach(var removed in lotProposal.Removed)DrawLotRing(removed.Boundary.Vertices,Coral,2.5f,true);
                foreach(var proposed in lotProposal.Added)
                {
                    DrawLotRing(proposed.Boundary.Vertices,LotNeon,2.4f,true);
                    foreach(var change in lotProposal.Assessments)
                        if(change.After?.LotId==proposed.Id)
                        {
                            DrawFrontages(proposed,change.After);
                            DrawBuildable(change.After);
                            if(lotProposal.Kind==LotChangeKind.Split && DescribeShortFrontage(change.After) is string warning)
                                DimensionPill(ScreenPoint(proposed.Boundary.Vertices[0]),warning,new Vector2(0,-27));
                            break;
                        }
                    if(lotProposal.Added.Count==1)
                    {
                        var ring=proposed.Boundary.Vertices;
                        for(int i=0;i<ring.Count;i++)
                        {
                            var a=ScreenPoint(ring[i]);
                            var b=ScreenPoint(ring[(i+1)%ring.Count]);
                            if((b-a).sqrMagnitude>=900)
                                DimensionPill((a+b)*.5f,LotMeters(proposed.Boundary.EdgeLength(i)),new Vector2(0,-20));
                        }
                    }
                }
            }
            else if(lotOperationStart is Point start)
            {
                var end=Project(WorldCursor());
                if(lotOperation==LotOperation.Paint)DrawLotRing(LotRectangle(start,end),Cyan,2,true);
                if(lotOperation==LotOperation.Split)SoftRoadStroke(ScreenPoint(start),ScreenPoint(end),.85f,4);
            }
            else if (vertexDraft!=null)
                DrawLotRing(vertexDraft,reviewingLot || draftFault!=LotPolygonFault.None?Coral:Cyan,2,true);
            else if (lotDraft.Count>0)
            {
                var tint=reviewingLot || lotDraft.Count>2 && draftFault!=LotPolygonFault.None?Coral:Cyan;
                if(lotRectangle && lotDraft.Count==1 && lotGhostVisible)
                    DrawLotRing(LotRectangle(lotDraft[0],lotCursor),tint,2,true);
                else
                {
                    for (int i=1;i<lotDraft.Count;i++)Stroke(ScreenPoint(lotDraft[i-1]),ScreenPoint(lotDraft[i]),tint,2);
                    if(reviewingLot || lotGhostVisible)DrawLotRubberBand(tint);
                }
                DrawSurveyDisc(lotDraft[0],RoadDisc,LotAnchorState.Anchored);
            }
        }

        private void DrawLotRubberBand(Color tint)
        {
            var last=lotDraft[lotDraft.Count-1];
            if(!reviewingLot && lotCurvePreview?.Count>2)
            {
                for(int i=1;i<lotCurvePreview.Count;i++)
                    SoftRoadStroke(ScreenPoint(lotCurvePreview[i-1]),ScreenPoint(lotCurvePreview[i]),.92f,5);
                return;
            }
            Stroke(ScreenPoint(last),ScreenPoint(reviewingLot?lotDraft[0]:lotCursor),tint,2,true);
        }

        private void DrawLotRing(IReadOnlyList<Point> ring,Color color,float width,bool dashed=false)
        {
            for(int i=0,j=ring.Count-1;i<ring.Count;j=i++)
                Stroke(ScreenPoint(ring[j]),ScreenPoint(ring[i]),color,width,dashed);
        }

        private void DrawBuildable(LotAssessment result)
        {
            if (!showLotSetbacks || result.BuildableRegion==null)return;
            var region=result.BuildableRegion;
            var tint=LotNeon;
            tint.a=.68f;
            for (int i=0;i<region.PartCount;i++)
            {
                DrawLotRing(region[i].Outer,tint,1.8f,true);
                for (int j=0;j<region[i].HoleCount;j++)DrawLotRing(region[i].Hole(j),tint,1.8f,true);
            }
        }

        private void DrawFrontages(Lot lot, LotAssessment assessment)
        {
            var vertices=lot.Boundary.Vertices;
            var amber=new Color(1,.75f,.29f);
            var violet=new Color(.83f,.59f,1);
            foreach (var frontage in assessment.Frontages)
                foreach(var support in frontage.Supports)
                    DrawSpan(frontage.Reference.EdgeIndex,support.Start,support.End,
                        support.Ambiguous?violet:support.HasContact?Cyan:Coral,!support.HasContact,0);
            foreach(var candidate in assessment.Candidates)
                DrawSpan(candidate.EdgeIndex,candidate.Start,candidate.End,amber,true,5);

            void DrawSpan(int edge,double start,double end,Color color,bool dashed,float inset)
            {
                var a=vertices[edge];
                var d=(vertices[(edge+1)%vertices.Count]-a)*(1/lot.Boundary.EdgeLength(edge));
                var first=ScreenPoint(a+d*start);
                var last=ScreenPoint(a+d*end);
                var side=new Vector2(last.y-first.y,first.x-last.x).normalized*inset;
                Stroke(first+side,last+side,color,3.4f,dashed);
            }
        }
    }
}
