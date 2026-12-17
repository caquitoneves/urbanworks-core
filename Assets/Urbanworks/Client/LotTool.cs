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
        private long selectedLot, hoverLot;
        private int lotVertex = -1;
        private Point lotCursor;
        private LotChange lotProposal;
        private LotDiagnostic lotDiagnostic;
        private Point[] vertexDraft;
        private LotPolygonFault draftFault;
        private readonly List<Point> lotDraft = new List<Point>();
        private readonly Dictionary<Point, long> lotSnaps = new Dictionary<Point, long>();
        private VisualElement lotPanel, lotCandidates, reviewLotButton, confirmLotButton, cancelLotButton, createLotButton;
        private VisualElement lotFill;
        private Label lotTitle, lotDetails;
        private LotAssessment listedAssessment;
        private long listedRevision;

        private bool LotBusy => drawingLot || lotPressed || reviewingLot;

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
            selectedLot = hoverLot = 0;
        }

        private void ClearLotDraft()
        {
            drawingLot = lotPressed = reviewingLot = false;
            lotVertex = -1;
            vertexDraft = null;
            lotProposal = null;
            lotDiagnostic = default;
            draftFault = LotPolygonFault.None;
            lotDraft.Clear();
            lotSnaps.Clear();
            lotAnchors.Clear();
        }

        private Point LotPointer(Vector2 pixel, out long road, out double station)
        {
            var point = Project(pixel);
            road = 0;
            station = 0;
            lotAnchors.Clear();
            if (!magnet || !book.TrySnapLotVertex(point,PixelRadius(pixel,13),out var snap,out road,out station,out var interval))
                return point;
            if (!interval.Exists)return snap;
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
                            LotMeters(interval.Length)+" / minimum "+LotMeters(interval.MinimumLength):
                            state==LotAnchorState.Occupied?"Occupied":LotMeters(at),new Vector2(0,-23));
                }
                lotAnchors.Add((position,at,state));
            }
        }

        private void LotInput(WorldEvent ev, Vector2 pixel, bool blocked)
        {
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
            if (reviewingLot) return;

            if(ev.type==EventType.Repaint && blocked)lotAnchors.Clear();
            if (ev.type == EventType.Repaint && !blocked)
            {
                if (drawingLot || vertexDraft != null)
                {
                    lotCursor = LotPointer(pixel, out long road, out double station);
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
                    if (road != 0 && !HasHighlightedLotAnchor)
                        DimensionPill(ScreenPoint(lotCursor), LotMeters(station), new Vector2(0,-20));
                    if (lotDraft.Count != 0)
                        DimensionPill(ScreenPoint(lotCursor), LotMeters((lotCursor-lotDraft[lotDraft.Count-1]).Length),
                            new Vector2(0,23));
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
                if (!drawingLot && book.Lots.TryGet(selectedLot, out var lot))
                {
                    var vertices = lot.Boundary.Vertices;
                    for (int i=0;i<vertices.Count;i++)
                    {
                        if ((ScreenPoint(vertices[i])-pixel).sqrMagnitude > 121) continue;
                        lotVertex=i;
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
                selectedLot=book.PickLot(Project(pixel))?.Id ?? 0;
                return;
            }
            if (lotDraft.Count>=3 && (ScreenPoint(lotDraft[0])-pixel).sqrMagnitude<=144) ReviewLot();
            else
            {
                var vertex = LotPointer(pixel, out long road, out _);
                lotDraft.Add(vertex);
                if (road!=0)lotSnaps[vertex]=road;
            }
        }

        private void ReviewLot()
        {
            if (!drawingLot || reviewingLot) return;
            if (LotPolygon.TryCreate(lotDraft,out var boundary,out var fault,out _))
                lotProposal=book.PreviewDrawnLot(boundary,lotSnaps,out lotDiagnostic);
            else lotDiagnostic=new LotDiagnostic(LotRefusal.InvalidBoundary,fault:fault);
            reviewingLot=true;
        }

        private void ConfirmLot()
        {
            if (lotProposal==null)return;
            if (!book.Commit(lotProposal))
            {
                lotProposal=null;
                lotDiagnostic=new LotDiagnostic(LotRefusal.StaleProposal,selectedLot);
                return;
            }
            selectedLot=lotProposal.Added[0].Id;
            ClearLotDraft();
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
            lotPanel.Add(controls);
            Command(controls,"snap","Snap to road edge",()=>magnet=!magnet,()=>magnet);
            createLotButton=Command(controls,null,"Draw lot",()=>{
                ClearLotDraft(); selectedLot=0; drawingLot=true;
            });
            reviewLotButton=Command(controls,null,"Review",ReviewLot);
            confirmLotButton=Command(controls,null,"Confirm",ConfirmLot);
            cancelLotButton=Command(controls,null,"Cancel",ClearLotDraft);
            var list=new ScrollView();
            list.style.maxHeight=148;
            lotPanel.Add(list);
            lotCandidates=list;
            listedAssessment=null;
        }

        private void SyncLotHud()
        {
            if (lotPanel==null)return;
            Visible(lotPanel,lotMode && !frozen);
            Visible(lotFill,lotMode && (selectedLot!=0 || lotProposal!=null));
            if (lotMode && (selectedLot!=0 || lotProposal!=null))lotFill.MarkDirtyRepaint();
            if (!lotMode || frozen)return;
            Visible(createLotButton,!LotBusy);
            Visible(reviewLotButton,drawingLot && !reviewingLot && lotDraft.Count>=3);
            Visible(confirmLotButton,reviewingLot && lotProposal!=null);
            Visible(cancelLotButton,LotBusy);
            var current=book.Lots.Assessment(selectedLot);
            book.Lots.TryGet(selectedLot,out var lot);
            var pending=lotProposal?.Assessments[0].After;
            lotTitle.text=reviewingLot?"Lot preview":selectedLot==0?"Lots":"Lot #"+selectedLot;
            lotDetails.text=reviewingLot?(pending==null?DescribeLotRefusal():DescribeLot(lotProposal.Added[0],pending)):
                drawingLot?"Click vertices. Click the first vertex or Review to close.":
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
                LotAssessmentState.ValidWithLostFrontages => "Partial frontage loss",
                LotAssessmentState.Inconclusive => "Inconclusive support",
                LotAssessmentState.NoValidFrontage => "No valid frontage",
                _ => "Assessment pending"
            };
            var area=result.BuildableRegion;
            return state+"\nArea: "+LotNumber(lot.Boundary.Area,"#,0")+" m² · "+
                "Frontage: "+LotMeters(result.ConfirmedFrontageLength)+"\nBuildable area: "+
                (area==null?"unavailable":area.IsEmpty?"empty after setbacks":LotNumber(area.Area,"#,0")+" m²");
        }

        private string DescribeLotRefusal() => lotDiagnostic.Refusal switch
        {
            LotRefusal.Overlap => "Overlaps lot #"+lotDiagnostic.OtherLotId,
            LotRefusal.RoadIntrusion => "Overlaps road: "+LotNumber(lotDiagnostic.Area,"#,0.##")+" m²",
            LotRefusal.StaleFrontage => "Candidate changed. Select it again.",
            LotRefusal.StaleProposal => "The city changed. Review the lot again.",
            LotRefusal.InvalidFrontage => "The edge cannot be fitted to eligible sidewalk frontage.",
            _ => "Invalid polygon: "+lotDiagnostic.Fault
        };

        private static string LotNumber(double value,string format)=>value.ToString(format,CultureInfo.GetCultureInfo("en-US"));
        private static string LotMeters(double value)=>LotNumber(value,"#,0.#")+" m";
    }
}
