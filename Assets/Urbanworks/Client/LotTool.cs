using System.Collections.Generic;
using System.Globalization;
using UnityEngine;
using UnityEngine.UIElements;
using Urbanworks.Application;
using Urbanworks.Domain;

namespace Urbanworks.Client
{
    public sealed partial class SketchView
    {
        private bool lotMode, drawingLot, lotPressed, reviewingLot;
        private bool followLotRoad, lotRectangle, showLotSetbacks=true, lotGhostVisible, lotCursorSnapped;
        private IReadOnlyList<Point> lotCurvePreview;
        private long selectedLot, hoverLot;
        private int lotVertex = -1;
        private int selectedLotVertex = -1;
        private long lastEdgeLot;
        private int lastLotEdge = -1;
        private float lastEdgeClick;
        private Point lotCursor;
        private LotChange lotProposal;
        private LotDiagnostic lotDiagnostic;
        private Point[] vertexDraft;
        private LotPolygonFault draftFault;
        private readonly List<Point> lotDraft = new List<Point>();
        private readonly Dictionary<Point, long> lotSnaps = new Dictionary<Point, long>();
        private VisualElement lotPanel, lotCandidates, reviewLotButton, confirmLotButton, cancelLotButton, createLotButton;
        private VisualElement recalculateLotButton;
        private VisualElement editLotDraftButton,removeLotDraftPointButton;
        private VisualElement lotRectangleButton;
        private VisualElement lotFill;
        private Label lotTitle, lotDetails;
        private LotAssessment listedAssessment;
        private long listedRevision;

        private bool LotBusy => drawingLot || lotPressed || reviewingLot || lotOperationStart.HasValue || lotDefinitionOpen;

        private void BeginLots()
        {
            StopDrawing();
            ClearGroup();
            ClearSelection();
            lotMode = true;
        }

        private void LeaveLots()
        {
            ClearLotDraft();
            lotMode = false;
            lotCatalogOpen=false;
            selectedLot = hoverLot = 0;
        }

        private void ClearLotDraft()
        {
            drawingLot = lotPressed = reviewingLot = false;
            lotVertex = -1;
            selectedLotVertex=-1;
            lastLotEdge=-1;
            vertexDraft = null;
            lotProposal = null;
            lotDiagnostic = default;
            draftFault = LotPolygonFault.None;
            lotDraft.Clear();
            lotSnaps.Clear();
            lotAnchors.Clear();
            lotRectangle=lotGhostVisible=lotCursorSnapped=false;
            lotCurvePreview=null;
            lotOperationStart=null;
            lotOperation=LotOperation.None;
            lotMergeSelection.Clear();
            lotDefinitionOpen=false;
            lotShowBuilding=false;
            lotDefinitionProposal=null;
        }

        private Point LotPointer(Vector2 pixel, out long road, out double station)
        {
            var point = Project(pixel);
            road = 0;
            station = 0;
            lotAnchors.Clear();
            if (!magnet || !book.TrySnapLotVertex(point,PixelRadius(pixel,13),out var snap,out road,out station,out var interval) ||
                !interval.Exists)
            {
                road=0;
                station=0;
                return point;
            }
            int active=-1;
            float nearest=13*13;
            AddAnchor(interval.Start,interval.StartStation);
            AddAnchor(interval.End,interval.EndStation);
            if(active<0)return snap;
            var anchor=lotAnchors[active];
            if(anchor.state==LotAnchorState.Occupied || anchor.state==LotAnchorState.Short)
            {
                road=0;
                station=0;
                return point;
            }
            station=anchor.station;
            return anchor.point;

            void AddAnchor(Point position,double at)
            {
                var state=book.LotAnchorOccupied(position,selectedLot)?LotAnchorState.Occupied:
                    !interval.LongEnough?LotAnchorState.Short:
                    lotSnaps.ContainsKey(position)?LotAnchorState.Anchored:LotAnchorState.Idle;
                float distance=(ScreenPoint(position)-pixel).sqrMagnitude;
                if(distance<nearest)
                {
                    if(active>=0)
                    {
                        var old=lotAnchors[active];
                        lotAnchors[active]=(old.point,old.station,
                            old.state==LotAnchorState.Hover?LotAnchorState.Idle:old.state);
                    }
                    nearest=distance;
                    active=lotAnchors.Count;
                    if(state==LotAnchorState.Idle)state=LotAnchorState.Hover;
                    if(Event.current?.type==EventType.Repaint)
                        DimensionPill(ScreenPoint(position),state==LotAnchorState.Short?
                            ShortFrontage(interval.Length,interval.MinimumLength):
                            state==LotAnchorState.Occupied?"Occupied":LotMeters(at),new Vector2(0,-23));
                }
                lotAnchors.Add((position,at,state));
            }
        }

        private void LotInput(WorldEvent ev, Vector2 pixel, bool blocked)
        {
            if(ev.type==EventType.Repaint)lotGhostVisible=false;
            if (cameraButton >= 0) return;
            if (ev.type == EventType.MouseDown && ev.button == 1 && !blocked && LotBusy)
            {
                ClearLotDraft();
                return;
            }
            if (ev.type == EventType.ScrollWheel || ev.type == EventType.MouseDown && ev.button != 0)
            {
                CameraGesture(ev, pixel, blocked);
                return;
            }
            if (reviewingLot || lotDefinitionOpen)return;
            if(lotOperation!=LotOperation.None)
            {
                LotOperationInput(ev,pixel,blocked);
                return;
            }

            if(ev.type==EventType.Repaint && blocked)lotAnchors.Clear();
            if (ev.type == EventType.Repaint && !blocked)
            {
                if (drawingLot || vertexDraft != null)
                {
                    lotCursor = LotPointer(pixel, out long road, out double station);
                    lotGhostVisible=true;
                    lotCursorSnapped=road!=0;
                    lotCurvePreview=null;
                    if(followLotRoad && !lotRectangle && lotDraft.Count!=0 && road!=0 &&
                        lotSnaps.TryGetValue(lotDraft[lotDraft.Count-1],out var lastRoad) && lastRoad==road)
                        lotCurvePreview=book.PreviewSidewalkEdge(road,lotDraft[lotDraft.Count-1],lotCursor);
                    if (vertexDraft != null)
                    {
                        vertexDraft[lotVertex] = lotCursor;
                        LotPolygon.TryCreate(vertexDraft, out _, out draftFault, out _);
                    }
                    else if (lotDraft.Count > 1)
                    {
                        var open = new List<Point>(lotDraft) { lotCursor };
                        LotPolygon.TryCreate(open, out _, out draftFault, out _);
                    }
                    if (lotDraft.Count != 0)
                    {
                        double length=(lotCursor-lotDraft[lotDraft.Count-1]).Length;
                        if(lotCurvePreview?.Count>2)
                        {
                            length=0;
                            for(int i=1;i<lotCurvePreview.Count;i++)length+=(lotCurvePreview[i]-lotCurvePreview[i-1]).Length;
                        }
                        string prefix=lotCurvePreview?.Count>2?"Curve · ":road!=0?"Snap · ":"";
                        DimensionPill(ScreenPoint(lotCursor),prefix+LotMeters(length),new Vector2(14,-26));
                    }
                    else if(road!=0 && !HasHighlightedLotAnchor)
                        DimensionPill(ScreenPoint(lotCursor),"Sidewalk · "+LotMeters(station),new Vector2(14,-26));
                }
                else
                {
                    hoverLot = book.PickLot(Project(pixel))?.Id ?? 0;
                    if(selectedLot!=0)LotPointer(pixel,out _,out _);
                    else lotAnchors.Clear();
                }
            }

            if (ev.type == EventType.MouseDown && ev.button == 0 && !blocked)
            {
                lotPressed = true;
                if (!drawingLot && book.Lots.TryGet(selectedLot, out var lot) && !lot.Definition.IsLocked)
                {
                    var vertices = lot.Boundary.Vertices;
                    for (int i=0;i<vertices.Count;i++)
                    {
                        if ((ScreenPoint(vertices[i])-pixel).sqrMagnitude > 121) continue;
                        lotVertex=i;
                        selectedLotVertex=i;
                        vertexDraft=new Point[vertices.Count];
                        for (int j=0;j<vertices.Count;j++) vertexDraft[j]=vertices[j];
                        break;
                    }
                }
            }
            if (ev.type != EventType.MouseUp || ev.button != 0 || !lotPressed) return;
            lotPressed = false;
            if (blocked)
            {
                vertexDraft=null;
                lotVertex=-1;
                return;
            }
            if (vertexDraft != null)
            {
                var to = LotPointer(pixel, out _, out _);
                vertexDraft[lotVertex] = to;
                var original = book.Lots.TryGet(selectedLot, out var lot) ? lot.Boundary.Vertices[lotVertex] : to;
                if ((to-original).Length > .001)
                {
                    lotProposal=book.MoveLotVertex(selectedLot,lotVertex,to,out lotDiagnostic);
                    reviewingLot=true;
                }
                else vertexDraft=null;
                lotVertex=-1;
                return;
            }
            if (!drawingLot)
            {
                if(!TryInsertLotVertex(pixel))
                {
                    selectedLot=book.PickLot(Project(pixel))?.Id ?? 0;
                    selectedLotVertex=-1;
                }
                return;
            }
            if(lotRectangle && lotDraft.Count==1)
            {
                var corner=LotPointer(pixel,out _,out _);
                var first=lotDraft[0];
                var corners=LotRectangle(first,corner);
                lotDraft.Clear();
                lotDraft.AddRange(corners);
                ReviewLot();
            }
            else if (lotDraft.Count>=3 && (ScreenPoint(lotDraft[0])-pixel).sqrMagnitude<=144) ReviewLot();
            else
            {
                var vertex = LotPointer(pixel, out long road, out _);
                lotDraft.Add(vertex);
                if (road!=0)lotSnaps[vertex]=road;
            }
        }

        private static Point[] LotRectangle(Point a,Point b) =>
            new[]{a,new Point(b.X,a.Z),b,new Point(a.X,b.Z)};

        private bool TryInsertLotVertex(Vector2 pixel)
        {
            if(!book.Lots.TryGet(selectedLot,out var lot))return false;
            var vertices=lot.Boundary.Vertices;
            int edge=-1;
            float nearest=81;
            double fraction=0;
            for(int i=0;i<vertices.Count;i++)
            {
                var start=ScreenPoint(vertices[i]);
                var vector=ScreenPoint(vertices[(i+1)%vertices.Count])-start;
                if(vector.sqrMagnitude<1)continue;
                float t=Mathf.Clamp01(Vector2.Dot(pixel-start,vector)/vector.sqrMagnitude);
                float distance=(pixel-(start+vector*t)).sqrMagnitude;
                if(distance>=nearest || t<=.01f || t>=.99f)continue;
                nearest=distance;
                edge=i;
                fraction=t;
            }
            if(edge<0)return false;
            if(lastEdgeLot==lot.Id && lastLotEdge==edge && Time.unscaledTime-lastEdgeClick<=.32f)
            {
                var ring=new List<Point>(vertices);
                var a=vertices[edge];
                ring.Insert(edge+1,a+(vertices[(edge+1)%vertices.Count]-a)*fraction);
                ReviewLotBoundary(lot.Id,ring);
                lastLotEdge=-1;
            }
            else
            {
                lastLotEdge=edge;
                lastEdgeLot=lot.Id;
                lastEdgeClick=Time.unscaledTime;
            }
            return true;
        }

        private bool RemoveSelectedLotVertex()
        {
            if(!lotMode || LotBusy || selectedLotVertex<0 || !book.Lots.TryGet(selectedLot,out var lot) ||
                selectedLotVertex>=lot.Boundary.Count)return false;
            var ring=new List<Point>(lot.Boundary.Vertices);
            ring.RemoveAt(selectedLotVertex);
            ReviewLotBoundary(lot.Id,ring);
            return true;
        }

        private void ReviewLotBoundary(long lotId,IReadOnlyList<Point> ring)
        {
            if(LotPolygon.TryCreate(ring,out var boundary,out var fault,out _))
                lotProposal=book.ReshapeLot(lotId,boundary,out lotDiagnostic);
            else lotDiagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,lotId,fault:fault);
            reviewingLot=true;
        }

        private void ReviewLot()
        {
            if (!drawingLot || reviewingLot) return;
            if (LotPolygon.TryCreate(lotDraft,out var boundary,out var fault,out _))
                lotProposal=book.PreviewDrawnLot(boundary,lotSnaps,followLotRoad && !lotRectangle,out lotDiagnostic);
            else lotDiagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,fault:fault);
            reviewingLot=true;
        }

        private void ConfirmLot()
        {
            if (lotProposal==null || lotDiagnostic.Refusal!=LotRefusal.None)return;
            if (!book.Commit(lotProposal))
            {
                lotDiagnostic=new LotDiagnostic(LotRefusal.StaleProposal,selectedLot);
                return;
            }
            selectedLot=lotProposal.Added.Count==0?0:lotProposal.Added[0].Id;
            ClearLotDraft();
        }

        private void RecalculateDrawnLot()
        {
            // The design keeps replay for the original drawing gesture only.
            // A failed re-evaluation retains the previously displayed outline.
            var previous=lotProposal;
            reviewingLot=false;
            ReviewLot();
            if(lotProposal==null)lotProposal=previous;
        }

        private void ResumeLotDraft()
        {
            reviewingLot=false;
            lotProposal=null;
            lotDiagnostic=default;
        }

        private void RemoveLastLotDraftPoint()
        {
            int last=lotDraft.Count-1;
            lotSnaps.Remove(lotDraft[last]);
            lotDraft.RemoveAt(last);
            lotCurvePreview=null;
            draftFault=LotPolygonFault.None;
        }

        private void BuildLotHud()
        {
            hud.Q("lot-panel")?.RemoveFromHierarchy();
            hud.Q("lot-fill")?.RemoveFromHierarchy();
            lotFill=new VisualElement{name="lot-fill",pickingMode=PickingMode.Ignore};
            lotFill.style.position=UnityEngine.UIElements.Position.Absolute;
            lotFill.style.left=lotFill.style.right=lotFill.style.top=lotFill.style.bottom=0;
            lotFill.generateVisualContent+=PaintLotFill;
            hud.Insert(0,lotFill);
            lotPanel=new VisualElement{name="lot-panel"};
            lotPanel.AddToClassList("glass");
            lotPanel.style.position=UnityEngine.UIElements.Position.Absolute;
            lotPanel.style.left=18;
            lotPanel.style.top=83;
            lotPanel.style.width=286;
            hud.Add(lotPanel);
            lotTitle=Text(lotPanel,"");
            lotTitle.style.unityFontStyleAndWeight=FontStyle.Bold;
            lotDetails=Text(lotPanel,"");
            lotDetails.style.whiteSpace=WhiteSpace.Normal;
            var controls=new VisualElement();
            controls.AddToClassList("row");
            controls.style.flexWrap=Wrap.Wrap;
            lotPanel.Add(controls);
            Command(controls,"snap","Snap to road edge",()=>magnet=!magnet,()=>magnet);
            createLotButton=Command(controls,null,"Draw lot",()=>{
                ClearLotDraft(); selectedLot=0; drawingLot=true;
            });
            lotRectangleButton=Command(controls,null,"Rectangle",()=>{
                ClearLotDraft(); selectedLot=0; drawingLot=lotRectangle=true;
            });
            reviewLotButton=Command(controls,null,"Review",ReviewLot);
            confirmLotButton=Command(controls,null,"Confirm",ConfirmLot);
            recalculateLotButton=Command(controls,null,"Recalculate preview",RecalculateDrawnLot);
            editLotDraftButton=Command(controls,null,"Edit draft",ResumeLotDraft);
            removeLotDraftPointButton=Command(controls,null,"Remove last point",RemoveLastLotDraftPoint,
                available:()=>drawingLot && !reviewingLot && lotDraft.Count>0);
            cancelLotButton=Command(controls,null,"Cancel",ClearLotDraft);
            var displayControls=new VisualElement();
            displayControls.AddToClassList("row");
            lotPanel.Add(displayControls);
            Command(displayControls,null,"Follow road",()=>followLotRoad=!followLotRoad,()=>followLotRoad);
            Command(displayControls,null,"Show setbacks",()=>showLotSetbacks=!showLotSetbacks,()=>showLotSetbacks);
            var list=new ScrollView();
            list.style.maxHeight=148;
            lotPanel.Add(list);
            lotCandidates=list;
            listedAssessment=null;
            BuildLotEditorHud();
        }

        private void SyncLotHud()
        {
            if (lotPanel==null)return;
            SyncLotEditorHud();
            Visible(lotPanel,lotMode && !frozen);
            Visible(lotFill,lotMode && book.Lots.Count!=0 || lotMode && lotProposal!=null);
            if (lotMode && (book.Lots.Count!=0 || lotProposal!=null))lotFill.MarkDirtyRepaint();
            if (!lotMode || frozen)return;
            Visible(createLotButton,!LotBusy);
            Visible(lotRectangleButton,!LotBusy);
            Visible(reviewLotButton,drawingLot && !reviewingLot && lotDraft.Count>=3);
            var confirmTitle=drawingLot?"Confirm lot":"Confirm";
            if(confirmLotButton.name!=confirmTitle)
            {
                confirmLotButton.name=confirmTitle;
                confirmLotButton.Q<Label>().text=confirmTitle;
            }
            Visible(confirmLotButton,reviewingLot && lotProposal!=null && lotDiagnostic.Refusal==LotRefusal.None);
            Visible(recalculateLotButton,drawingLot && reviewingLot && lotDiagnostic.Refusal==LotRefusal.StaleProposal);
            Visible(editLotDraftButton,drawingLot && reviewingLot && lotDiagnostic.Refusal!=LotRefusal.None);
            Visible(removeLotDraftPointButton,drawingLot && !reviewingLot && lotDraft.Count>0);
            Visible(cancelLotButton,LotBusy);
            var current=book.Lots.Assessment(selectedLot);
            book.Lots.TryGet(selectedLot,out var lot);
            var pending=lotProposal?.Added.Count==1?lotProposal.Assessments[0].After:null;
            if(pending==null && lotProposal?.Added.Count==1)
                foreach(var change in lotProposal.Assessments)
                    if(change.After?.LotId==lotProposal.Added[0].Id)pending=change.After;
            lotTitle.text=reviewingLot?"Lot preview":selectedLot==0?"Lots":"Lot #"+selectedLot;
            lotDetails.text=reviewingLot?(lotDiagnostic.Refusal!=LotRefusal.None || lotProposal==null?DescribeLotRefusal():pending==null?
                "Review · "+lotProposal.Removed.Count+" removed / "+lotProposal.Added.Count+" proposed":
                DescribeLot(lotProposal.Added[0],pending)):
                drawingLot?(lotRectangle?"Click two opposite corners.":"Click vertices. Click the first vertex or Review to close."):
                current==null?"Select a lot or draw a new one.":DescribeLot(lot,current)+"\nDrag a vertex to edit.";
            var assessment=LotBusy?null:current;
            if (ReferenceEquals(listedAssessment,assessment) && listedRevision==book.Revision)return;
            listedAssessment=assessment;
            listedRevision=book.Revision;
            lotCandidates.Clear();
            if (assessment==null){Visible(lotCandidates,false);return;}
            long revision=book.Revision;
            var offered=new HashSet<(int,long)>();
            foreach(var frontage in assessment.Frontages)
                foreach(var support in frontage.Supports)
                {
                    int edge=frontage.Reference.EdgeIndex;
                    long road=support.RoadId;
                    if(support.HasContact || support.Ambiguous || !offered.Add((edge,road)))continue;
                    Command(lotCandidates,null,"Fit edge "+(edge+1)+" to sidewalk",()=>{
                        lotProposal=book.PreviewFitLotFrontage(assessment.LotId,edge,road,revision,out lotDiagnostic);
                        reviewingLot=true;
                    });
                }
            foreach (var candidate in assessment.Candidates)
            {
                string title="Accept road #"+candidate.RoadId+
                    " · edge "+(candidate.EdgeIndex+1)+" · "+LotMeters(candidate.Start)+"–"+LotMeters(candidate.End);
                Command(lotCandidates,null,title,()=>{
                    lotProposal=book.AcceptLotFrontage(assessment.LotId,candidate,revision,out lotDiagnostic);
                    reviewingLot=true;
                });
            }
            Visible(lotCandidates,lotCandidates.contentContainer.childCount>0);
        }

        private string DescribeLot(Lot lot,LotAssessment result)
        {
            string state=result.State switch
            {
                LotAssessmentState.Valid => "Valid frontage",
                LotAssessmentState.ValidWithLostFrontages => DescribePartialFrontage(lot,result),
                LotAssessmentState.Inconclusive => "Inconclusive support",
                LotAssessmentState.NoValidFrontage => DescribeShortFrontage(result) ?? "No valid frontage",
                _ => "Assessment pending"
            };
            var area=result.BuildableRegion;
            return state+"\nArea: "+LotNumber(lot.Boundary.Area,"#,0")+" m² · "+
                "Frontage: "+LotMeters(result.ConfirmedFrontageLength)+"\nBuildable area: "+
                (area==null?"unavailable":area.IsEmpty?"empty after setbacks":LotNumber(area.Area,"#,0")+" m²");
        }

        private static string DescribePartialFrontage(Lot lot,LotAssessment result)
        {
            foreach(var frontage in result.Frontages)
            {
                double supported=0;
                bool lost=false;
                foreach(var support in frontage.Supports)
                {
                    if(support.HasContact && !support.Ambiguous)supported+=support.End-support.Start;
                    else if(!support.Ambiguous)lost=true;
                }
                if(lost)
                    return "Partial frontage loss · "+LotNumber(supported,"0.0")+" m supported of "+
                        LotNumber(lot.Boundary.EdgeLength(frontage.Reference.EdgeIndex),"0.0")+" m edge";
            }
            return "Partial frontage loss";
        }

        private static string DescribeShortFrontage(LotAssessment result)
        {
            // The assessment determines eligibility. These lengths only explain a short measured contact.
            double minimum=default(LotAnchorInterval).MinimumLength;
            double length=result.ConfirmedFrontageLength;
            return result.State==LotAssessmentState.NoValidFrontage && length>0 && length<minimum?
                ShortFrontage(length,minimum):null;
        }

        private static string ShortFrontage(double actual,double minimum)=>
            "Frontage too short · "+LotNumber(actual,"0.0")+" m of "+LotNumber(minimum,"0.0")+" m required";

        private string DescribeLotRefusal() => lotDiagnostic.Refusal switch
        {
            LotRefusal.Overlap => lotDiagnostic.OtherLotId==0?"Overlapping lots":
                "Overlap with lot "+LotNumber(lotDiagnostic.OtherLotId,"0000"),
            LotRefusal.RoadIntrusion => "Road overlaps lot · "+LotNumber(lotDiagnostic.Area,"#,0.##")+" m²",
            LotRefusal.StaleFrontage => "Candidate changed. Select it again.",
            LotRefusal.StaleProposal => "Proposal outdated",
            LotRefusal.InvalidFrontage => "The edge cannot be fitted to eligible sidewalk frontage.",
            LotRefusal.LockedLot => "Parameters locked",
            LotRefusal.InvalidDefinition => "This lot has no buildable area or the parameters are invalid.",
            LotRefusal.IncompatibleDefinitions => "These lots have different types or construction parameters.",
            LotRefusal.PiecesDoNotMatch => "The operation must produce simple lots with matching boundaries.",
            _ => "Invalid polygon: "+lotDiagnostic.Fault
        };

        private static string LotNumber(double value,string format)=>value.ToString(format,CultureInfo.GetCultureInfo("en-US"));
        private static string LotMeters(double value)=>LotNumber(value,"#,0.#")+" m";
    }
}
