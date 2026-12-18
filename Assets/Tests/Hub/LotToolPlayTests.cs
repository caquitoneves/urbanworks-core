using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.LowLevel;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.UIElements.TestFramework;
using Urbanworks.Application;
using Urbanworks.Domain;
using Object = UnityEngine.Object;

namespace Urbanworks.Client.Tests
{
    public class LotToolPlayTests : RuntimeUITestFixture
    {
        private const string Profile = "local-mao-dupla";
        private const BindingFlags Private = BindingFlags.Instance | BindingFlags.NonPublic;
        private SketchView lab;
        private VisualElement hud;
        private Sketchbook Book => Get<Sketchbook>("book");
        private string Evidence => Environment.GetEnvironmentVariable("URBANWORKS_U087_EVIDENCE");

        [UnityTest]
        public IEnumerator L1_CameraNavigationPreservesLotAndRoadDrafts()
        {
            if(SystemInfo.graphicsDeviceType==UnityEngine.Rendering.GraphicsDeviceType.Null)
            {
                // The batch player can deliver physical-pointer state inconsistently. Exercise the
                // same camera gesture API directly here; the graphical run tests input dispatch.
                Call("BeginLots");
                Set("drawingLot",true);
                var draft=Get<List<Point>>("lotDraft");
                draft.Add(new Point(-70,4));
                var start=new Vector2(200,200);
                var finish=start+new Vector2(43,18);
                var kind=typeof(SketchView).GetNestedType("WorldEvent",BindingFlags.NonPublic);
                var down=Activator.CreateInstance(kind);
                kind.GetField("type").SetValue(down,EventType.MouseDown);
                kind.GetField("button").SetValue(down,1);
                kind.GetField("alt").SetValue(down,true);
                float yaw=Get<float>("yaw");
                Assert.That(Call("CameraGesture",down,start,false),Is.True);
                Call("UpdateCameraGesture",finish,true,false);
                Call("UpdateCameraGesture",finish,false,true);
                Assert.That(Get<float>("yaw"),Is.Not.EqualTo(yaw));
                Assert.That(Get<Camera>("view").orthographic,Is.False);
                Assert.That(Get<int>("cameraButton"),Is.EqualTo(-1));
                Assert.That(Get<bool>("drawingLot"),Is.True);
                Assert.That(draft,Has.Count.EqualTo(1));
                yield break;
            }
            var mouse=InputSystem.AddDevice<Mouse>();
            var keyboard=InputSystem.AddDevice<Keyboard>();
            try
            {
                Call("BeginLots");
                yield return Click("+");
                yield return Click("Multifamily");
                Assert.That(Get<LotType>("activeLotType"),Is.EqualTo(LotType.Multifamily));
                var selectedTypeFocus=Get<Vector3>("focus");
                var territory=Book.SaveTerritory();
                yield return Gesture(0,false);
                Assert.That(Get<Vector3>("focus"),Is.Not.EqualTo(selectedTypeFocus));
                Assert.That(Get<LotType>("activeLotType"),Is.EqualTo(LotType.Multifamily));
                Assert.That(Book.SaveTerritory(),Is.EqualTo(territory));
                Assert.That(Get<List<Point>>("lotDraft"),Is.Empty);
                Assert.That(Get<bool>("lotDefinitionOpen"),Is.False);
                yield return Click("+");
                Set("drawingLot",true);
                var draft=Get<List<Point>>("lotDraft");
                draft.Add(new Point(-70,4));
                yield return Gesture(1,true);
                Assert.That(Get<float>("yaw"),Is.Not.Zero);
                Assert.That(draft.Count,Is.EqualTo(1));
                var focus=Get<Vector3>("focus");
                yield return Gesture(2,false);
                Assert.That(Get<Vector3>("focus"),Is.Not.EqualTo(focus));
                yield return Zoom();
                Assert.That(draft.Count,Is.EqualTo(1));
                yield return Gesture(1,false);
                Assert.That(Get<bool>("drawingLot"),Is.False,"Plain RMB cancels a lot draft.");
                float yaw=Get<float>("yaw");
                yield return Gesture(1,false);
                Assert.That(Get<float>("yaw"),Is.Not.EqualTo(yaw),"Plain RMB orbits in idle lot mode.");

                foreach(bool curved in new[]{false,true})
                {
                    Call("BeginRoadMode",curved);
                    Set("clicks",1);
                    Set("start",new Point(-70,7));
                    yaw=Get<float>("yaw");
                    yield return Gesture(1,true);
                    Assert.That(Get<float>("yaw"),Is.Not.EqualTo(yaw));
                    yield return Zoom();
                    Assert.That(Get<int>("clicks"),Is.EqualTo(1));
                    yield return Gesture(1,false);
                    Assert.That(Get<int>("clicks"),Is.Zero);
                }

                Call("BeginCircle");
                yaw=Get<float>("yaw");
                yield return Gesture(1,false);
                Assert.That(Get<float>("yaw"),Is.Not.EqualTo(yaw));
                yield return Zoom();
                Assert.That(Get<bool>("ringTool"),Is.True);
                Call("StopDrawing");
                Set("multi",true);
                yield return Zoom();
                Set("multi",false);
                yield return Zoom();
            }
            finally
            {
                InputSystem.RemoveDevice(mouse);
                InputSystem.RemoveDevice(keyboard);
            }

            IEnumerator Gesture(int button,bool alt)
            {
                var origin=new Vector2(Screen.width*.47f,Screen.height*.53f);
                var end=origin+new Vector2(43,18);
                InputSystem.QueueStateEvent(keyboard,alt?new KeyboardState(Key.LeftAlt):new KeyboardState());
                InputSystem.QueueStateEvent(mouse,new MouseState{position=origin});
                yield return null;
                InputSystem.QueueStateEvent(mouse,new MouseState{position=origin,buttons=(ushort)(1<<button)});
                yield return null;
                InputSystem.QueueStateEvent(mouse,new MouseState{position=end,buttons=(ushort)(1<<button)});
                yield return null;
                InputSystem.QueueStateEvent(mouse,new MouseState{position=end});
                InputSystem.QueueStateEvent(keyboard,new KeyboardState());
                yield return null;
                yield return null;
            }

            IEnumerator Zoom()
            {
                var camera=Get<Camera>("view");
                float size=camera.orthographicSize;
                InputSystem.QueueStateEvent(mouse,new MouseState
                    {position=new Vector2(Screen.width*.47f,Screen.height*.53f),scroll=new Vector2(0,1)});
                yield return null;
                yield return null;
                Assert.That(camera.orthographicSize,Is.LessThan(size));
            }
        }

        [UnityTest]
        public IEnumerator L1_CurvedSidewalkFitReproducesPartialFrontage()
        {
            var city=NewCity();
            var road=AddRoad(city,new Point(-80,0),new Point(80,0));
            AddRoad(city,new Point(-80,0),new Point(0,90));
            AddRoad(city,new Point(0,90),new Point(80,0));
            var triangle=Polygon(new Point(-43.7,6),new Point(43.7,6),new Point(0,57));
            AddLot(city,triangle,new LotFrontage(0,0,triangle.EdgeLength(0),road));
            Assert.That(city.Commit(city.Reshape(road,new Point(0,-1.0311),out var why,out _)),Is.True,why);
            Load(city);
            SelectLot(1);
            Aim(0,19,53);
            var before=Book.SaveTerritory();
            var partial=Book.Lots.Assessment(1);
            Assert.That(partial.State,Is.EqualTo(LotAssessmentState.ValidWithLostFrontages));
            Assert.That(partial.ConfirmedFrontageLength,Is.EqualTo(68.1).Within(.05));
            Assert.That(triangle.EdgeLength(0),Is.EqualTo(87.4).Within(.00001));
            yield return Capture("L1-lot-before-work");
            Aim(0,19,142);
            yield return Capture("L1-lot-before-wide");
            Aim(0,19,53);
            yield return Click("Fit edge 1 to sidewalk");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(before));
            Assert.That(Get<LotChange>("lotProposal").Assessments[0].After.State,Is.EqualTo(LotAssessmentState.Valid));
            yield return Capture("L1-lot-preview-work");
            yield return Click("Confirm");
            var after=Book.Lots.Assessment(1);
            Assert.That(after.ConfirmedFrontageLength,Is.EqualTo(87.406).Within(.02));
            Assert.That(after.IntrusionArea,Is.Zero);
            Assert.That(Book.Lots.All.Single().Boundary.Count,Is.GreaterThan(3));
            yield return Capture("L1-lot-after-work");
            Aim(0,19,142);
            yield return Capture("L1-lot-after-wide");
            var saved=Book.SaveTerritory();
            Assert.That(Sketchbook.OpenTerritory(saved,Get<Dictionary<string,Band[]>>("sections")).SaveTerritory(),
                Is.EqualTo(saved));
            var drawn=Sketchbook.OpenTerritory(before,Get<Dictionary<string,Band[]>>("sections"));
            Assert.That(drawn.Commit(drawn.DeleteLot(1,out _)),Is.True);
            Assert.That(drawn.TrySnapLotVertex(triangle.Vertices[0],.5,out var a,out _,out _),Is.True);
            Assert.That(drawn.TrySnapLotVertex(triangle.Vertices[1],.5,out var b,out _,out _),Is.True);
            var shape=Polygon(a,b,triangle.Vertices[2]);
            var snaps=new Dictionary<Point,long>{{a,road},{b,road}};
            Assert.That(drawn.PreviewDrawnLot(shape,snaps,out _).Added[0].Boundary.Count,Is.EqualTo(3));
            Assert.That(drawn.PreviewSidewalkEdge(road,a,b).Count,Is.GreaterThan(2));
            var curved=drawn.PreviewDrawnLot(shape,snaps,true,out _);
            Assert.That(curved.Added[0].Boundary.Count,Is.GreaterThan(3));
            Assert.That(curved.Assessments[0].After.State,Is.EqualTo(LotAssessmentState.Valid));
            Assert.That(drawn.Commit(curved),Is.True);
            WriteLotFixture("curva-follow-road",drawn);
            if(!string.IsNullOrEmpty(Evidence))
            {
                var fitted=Book.SaveTerritory();
                Load(drawn);
                SelectLot(drawn.Lots.All.Single().Id);
                Aim(0,19,53);
                yield return Capture("M11-follow-road-work");
                Aim(0,19,142);
                yield return Capture("M11-follow-road-wide");
                lab.OpenNetwork(fitted);
            }
            var mouse=Mouse.current??InputSystem.AddDevice<Mouse>();
            Call("BeginRoadMode",false);
            Aim(0,19,53);
            Point target=Book.Road(road).Path.At(.5);
            yield return AimAtRoad();
            yield return Capture("L1-road-after-work");
            Aim(0,19,142);
            yield return AimAtRoad();
            yield return Capture("L1-road-after-wide");

            IEnumerator AimAtRoad()
            {
                var pixel=(Vector2)Call("ScreenPoint",target);
                InputSystem.QueueDeltaStateEvent(mouse.position,new Vector2(pixel.x,Screen.height-pixel.y));
                yield return new WaitForSecondsRealtime(.25f);
            }
        }

        [UnityTest]
        public IEnumerator M11_CompleteLotConfigurationAndCorePainting()
        {
            var city=NewCity();
            var road=AddRoad(city,new Point(-80,0),new Point(100,0));
            Load(city);
            Call("BeginLots");
            Aim(0,11,60);
            yield return Click("+");
            Assert.That(hud.Q("lot-catalog").Q<Button>().resolvedStyle.display,Is.EqualTo(DisplayStyle.Flex));
            yield return CaptureAtBothZooms("M11-catalog");
            yield return Click("+");
            yield return Click("Row along road");
            yield return Click("+");
            Assert.That(hud.Q("lot-row-hint").resolvedStyle.display,Is.EqualTo(DisplayStyle.Flex));
            Assert.That(hud.Q("lot-row-hint").worldBound.Overlaps(hud.Q("lot-catalog").worldBound),Is.False);
            yield return Capture("M11-catalog-row-hint");
            yield return Click("+");
            if(!string.IsNullOrEmpty(Evidence))
            {
                var cursor=(Vector2)Call("ScreenPoint",new Point(-52,6));
                var mouse=Mouse.current??InputSystem.AddDevice<Mouse>();
                InputSystem.QueueDeltaStateEvent(mouse.position,new Vector2(cursor.x,Screen.height-cursor.y));
                yield return Capture("M11-row-first-ghost");
            }
            Tap(new Point(-52,6));
            var row=Get<LotChange>("lotProposal");
            Assert.That(row,Is.Not.Null);
            Assert.That(row.Added.Count,Is.EqualTo(3));
            yield return null;
            Assert.That(Get<Label>("lotDetails").text,Is.EqualTo("3 lots proposed"));
            yield return CaptureAtBothZooms("M11-row-preview");
            yield return Click("Confirm");
            Assert.That(Book.Lots.Count,Is.EqualTo(3));
            WriteLotFixture("row-along-road",Book);

            Assert.That(Get<bool>("lotDefinitionOpen"),Is.True);
            Assert.That(hud.Q("lot-definition").resolvedStyle.display,Is.EqualTo(DisplayStyle.Flex));
            yield return CaptureAtBothZooms("M11-define-lot");
            yield return Click("Confirm parameters");
            Assert.That(Book.Lots.All.First().Definition.IsLocked,Is.True);
            WriteLotFixture("lote-construido",Book);
            yield return Click("Define lot");
            Assert.That(hud.Q("lot-definition").Q<Slider>().enabledSelf,Is.False);
            Assert.That(hud.Q("lot-parameters-lock"),Is.Not.Null);
            Assert.That(hud.Q<Toggle>("Show building").value,Is.False);
            yield return CaptureAtBothZooms("M11-locked-lot");
            yield return Click("Close");

            var saved=Book.SaveTerritory();
            Assert.That(LotDefinition.TryCreate(LotType.SingleFamily,LotLifecycle.PreConstruction,12,.40,LotParking.Side,out var definition));
            var paint=Book.PreviewPaintLots(definition,Rectangle(-32,5,-10,40),0,out var paintDiagnostic);
            Assert.That(paint,Is.Not.Null,paintDiagnostic.Refusal.ToString());
            Assert.That(Book.SaveTerritory(),Is.EqualTo(saved));
            Assert.That(paint.Added.Count,Is.EqualTo(3));
            Assert.That(Book.Commit(paint),Is.True);
            Assert.That(Book.Lots.Count,Is.EqualTo(4));
            WriteLotFixture("lote-pintado",Book);
            var painted=Book.SaveTerritory();
            Assert.That(Book.CanUndo,Is.True);
            Book.Undo();
            var original=Sketchbook.OpenTerritory(saved,Get<Dictionary<string,Band[]>>("sections"));
            Assert.That(Book.Lots.All.Select(lot=>(lot.Id,lot.Definition)),
                Is.EqualTo(original.Lots.All.Select(lot=>(lot.Id,lot.Definition))));
            Assert.That(Book.Lots.NextLotId,Is.GreaterThan(original.Lots.NextLotId));
            Assert.That(Book.CanRedo,Is.True);
            Book.Redo();
            Assert.That(Book.SaveTerritory(),Is.EqualTo(painted));
            lab.OpenNetwork(painted);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(painted));
            Assert.That(Book.Road(road),Is.Not.Null);

            IEnumerator CaptureAtBothZooms(string name)
            {
                if(string.IsNullOrEmpty(Evidence))yield break;
                Aim(0,11,60);
                yield return Capture(name+"-work");
                Aim(0,11,142);
                yield return Capture(name+"-wide");
                Aim(0,11,60);
            }
        }

        [UnityTest]
        public IEnumerator M11_ConfirmLotThenLockParameters()
        {
            var city=NewCity();
            AddRoad(city,new Point(-90,0),new Point(100,0));
            Load(city);
            Call("BeginLots");
            Aim(0,12,48);
            Assert.That(hud.Q("lot-panel"),Is.Null);
            Assert.That(hud.Q("lot-status").resolvedStyle.display,Is.EqualTo(DisplayStyle.None));
            var toolbar=hud.Q("lot-tools").ElementAt(0);
            Assert.That(toolbar.Children().Select(button=>button.name),Is.EqualTo(new[]{
                "+","","","","Draw lot","Rectangle","Row along road","Delete",
                "Snap to road edge","Show setbacks","Follow road","Define lot"}));
            Assert.That(toolbar.Query<Label>().ToList(),Has.All.Matches<Label>(label=>string.IsNullOrEmpty(label.text)));
            yield return Capture("Lot-v5-glyph-toolbar");
            yield return Click("Draw lot");
            Tap(new Point(-26,6));
            Tap(new Point(18,6));
            Tap(new Point(18,30));
            Tap(new Point(-26,30));
            yield return Click("Review");
            var proposal=Get<LotChange>("lotProposal");
            Assert.That(Book.Lots.Count,Is.Zero);
            Assert.That(Get<bool>("lotDefinitionOpen"),Is.False);
            Assert.That(proposal.Assessments[0].After.State,Is.EqualTo(LotAssessmentState.Valid));
            yield return Capture("Lot-intelligence-A-frontage-area");
            yield return Click("Confirm lot");
            var lot=Book.Lots.All.Single();
            Assert.That(Book.Lots.Assessment(lot.Id),Is.SameAs(proposal.Assessments[0].After));
            Assert.That(lot.Definition.IsLocked,Is.False);
            Assert.That(hud.Q("lot-status").Q<Label>().text,Does.Contain("Valid frontage"));
            yield return Capture("Lot-v5-selection-card");
            Assert.That(Get<bool>("lotDefinitionOpen"),Is.True);
            var panel=hud.Q("lot-definition");
            var labels=panel.Query<Label>().ToList();
            Assert.That(labels.Any(l=>l.text=="Pre-construction · parameters pending"));
            Assert.That(labels.Any(l=>l.text=="After confirming, parameters are locked."));
            yield return Capture("Lot-intelligence-A-parameters-pending");
            var territorial=Book.SaveTerritory();
            yield return Click("Confirm parameters");
            Assert.That(Book.Lots.All.Single().Definition.IsLocked,Is.True);
            Assert.That(Book.Lots.All.Single().Boundary.Vertices,Is.EqualTo(lot.Boundary.Vertices));
            yield return Click("Define lot");
            var toggle=panel.Q<Toggle>("Show building");
            Assert.That(toggle.value,Is.False);
            Get<Camera>("view").orthographic=false;
            Set("pitch",56f);
            Call("PositionCamera");
            yield return Capture("Lot-intelligence-C-building-off");
            if(!string.IsNullOrEmpty(Evidence))
                Assert.That(hud.Q("lot-tools").worldBound.Overlaps(hud.Q("lot-definition").worldBound),Is.False);
            toggle.value=true;
            Assert.That(Get<bool>("lotShowBuilding"),Is.True);
            yield return Capture("Lot-intelligence-C-building-on");
            Book.Undo();
            Assert.That(Book.SaveTerritory(),Is.EqualTo(territorial));
        }

        [UnityTest]
        public IEnumerator M11_ObsoleteDrawingAndParameterReviewPreserveIntent()
        {
            var city=NewCity();
            AddRoad(city,new Point(-90,0),new Point(105,0));
            Load(city);
            Call("BeginLots");
            Aim(0,12,50);
            yield return Click("Draw lot");
            // Keep the entire gesture to the right of the lot HUD in the headless viewport.
            Tap(new Point(0,6));
            Tap(new Point(43,6));
            Tap(new Point(43,28));
            Tap(new Point(0,28));
            yield return Click("Review");
            var proposal=Get<LotChange>("lotProposal");
            var draft=Get<List<Point>>("lotDraft").ToArray();
            Assert.That(proposal,Is.Not.Null);
            Assert.That(proposal.Assessments[0].After.State,Is.EqualTo(LotAssessmentState.Valid));
            AddLot(Book,Rectangle(63,22,82,37));
            var afterRevision=Book.SaveTerritory();
            yield return Click("Confirm lot");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(afterRevision));
            Assert.That(Get<LotChange>("lotProposal"),Is.SameAs(proposal));
            Assert.That(Get<List<Point>>("lotDraft"),Is.EqualTo(draft));
            Assert.That(Get<Label>("lotDetails").text,Is.EqualTo("Proposal outdated"));
            yield return Capture("Lot-intelligence-risk1-obsolete-drawing");
            yield return Click("Recalculate preview");
            Assert.That(Get<LotChange>("lotProposal"),Is.Not.SameAs(proposal));
            Assert.That(Book.SaveTerritory(),Is.EqualTo(afterRevision));
            yield return Click("Confirm lot");
            long configured=Get<long>("selectedLot");

            Assert.That(Get<bool>("lotDefinitionOpen"),Is.True);
            var panel=hud.Q("lot-definition");
            panel.Q<Slider>().value=17;
            AddLot(Book,Rectangle(-79,24,-63,41));
            afterRevision=Book.SaveTerritory();
            yield return Click("Confirm parameters");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(afterRevision));
            Assert.That(Get<bool>("lotDefinitionOpen"),Is.True);
            Assert.That(panel.Q<Slider>().value,Is.EqualTo(17));
            Assert.That(panel.Query<Label>().ToList().Any(x=>x.text=="Proposal outdated"));
            yield return Capture("Lot-intelligence-risk1-obsolete-parameters");
            yield return Click("lot-definition-recalculate");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(afterRevision));
            Assert.That(panel.Query<Label>().ToList().Any(x=>x.text=="Preview recalculated. Review before confirming."),
                string.Join(" | ",panel.Query<Label>().ToList().Select(x=>x.text)));
            yield return Click("Confirm parameters");
            Assert.That(Book.Lots.TryGet(configured,out var locked),Is.True);
            Assert.That(locked.Definition.IsLocked,Is.True);
            Assert.That(locked.Definition.MaxHeight,Is.EqualTo(17));
            Assert.That(Get<bool>("lotDefinitionOpen"),Is.False);
        }

        [UnityTest]
        public IEnumerator M11_RefusalsRetainDraftAndDefinitionPanel()
        {
            var city=NewCity();
            var road=AddRoad(city,new Point(-90,0),new Point(100,0));
            AddLot(city,Rectangle(-20,6,20,10),new LotFrontage(0,0,40,road));
            Load(city);
            Call("BeginLots");
            Aim(0,12,47);
            yield return Click("Draw lot");
            Tap(new Point(-31,8));
            Tap(new Point(3,8));
            Tap(new Point(3,24));
            Tap(new Point(-31,24));
            var before=Book.SaveTerritory();
            yield return Click("Review");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(before));
            Assert.That(Get<List<Point>>("lotDraft"),Has.Count.EqualTo(4));
            Assert.That(Get<Label>("lotDetails").text,Is.EqualTo("Overlap with lot 0001"));
            yield return Capture("Lot-intelligence-refusal-overlap");
            yield return Click("Edit draft");
            Assert.That(Get<List<Point>>("lotDraft"),Has.Count.EqualTo(4));
            yield return Click("Remove last point");
            Assert.That(Get<List<Point>>("lotDraft"),Has.Count.EqualTo(3));
            var type=typeof(SketchView).GetNestedType("WorldEvent",BindingFlags.NonPublic);
            var escape=Activator.CreateInstance(type);
            type.GetField("type").SetValue(escape,EventType.KeyDown);
            type.GetField("keyCode").SetValue(escape,KeyCode.Escape);
            Set("consumedFrame",-1);
            Call("ProcessWorld",escape,Vector2.zero);
            Assert.That(Get<List<Point>>("lotDraft"),Is.Empty);

            SelectLot(1);
            yield return Click("Define lot");
            yield return Click("Confirm parameters");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(before));
            Assert.That(Get<bool>("lotDefinitionOpen"),Is.True);
            Assert.That(hud.Q("lot-definition").Query<Label>().ToList().Any(
                x=>x.text.Contains("no buildable area",StringComparison.Ordinal)));
            yield return Capture("Lot-intelligence-refusal-parameters");
        }

        [UnityTest]
        public IEnumerator M11_SidewalkEligibilityAndShortSplitKeepC2Rules()
        {
            var city=NewCity();
            AddRoad(city,new Point(-90,-30),new Point(100,-30),"alley",5);
            var road=AddRoad(city,new Point(-90,0),new Point(100,0));
            AddLot(city,Rectangle(-20,6,24,29),new LotFrontage(0,0,44,road));
            Load(city);
            SelectLot(1);
            Aim(0,-4,57);
            var edge=new Point(-12,-27.5);
            var pixel=(Vector2)Call("ScreenPoint",edge);
            var mouse=Mouse.current??InputSystem.AddDevice<Mouse>();
            InputSystem.QueueDeltaStateEvent(mouse.position,new Vector2(pixel.x,Screen.height-pixel.y));
            yield return null;
            var args=new object[]{pixel,0L,0d};
            Assert.That(((Point)Call("LotPointer",args)-edge).Length,Is.LessThan(.01));
            Assert.That(args[1],Is.EqualTo(0L));
            Assert.That(Get<IList>("lotAnchors").Count,Is.Zero);
            yield return Capture("Lot-intelligence-risk2-no-eligible-sidewalk");

            var split=Book.PreviewLotCut(1,new Point(-15.8,5),new Point(-15.8,31),out _);
            Assert.That(split,Is.Not.Null);
            var shortFront=split.Assessments.Select(delta=>delta.After).Single(
                assessment=>assessment?.State==LotAssessmentState.NoValidFrontage);
            Assert.That(shortFront.ConfirmedFrontageLength,Is.EqualTo(4.2).Within(.001));
            Assert.That((string)Call("DescribeShortFrontage",shortFront),
                Is.EqualTo("Frontage too short · 4.2 m of 5.0 m required"));
            Assert.That(Book.Commit(split),Is.True);
            Assert.That(Book.Lots.Count,Is.EqualTo(2));
            Assert.That(Book.Lots.Assessment(shortFront.LotId).State,Is.EqualTo(LotAssessmentState.NoValidFrontage));
            var bytes=Book.SaveTerritory();
            Assert.That(Sketchbook.OpenTerritory(bytes,Get<Dictionary<string,Band[]>>("sections")).SaveTerritory(),
                Is.EqualTo(bytes));
        }

        private void WriteLotFixture(string name,Sketchbook book)
        {
            var directory=Environment.GetEnvironmentVariable("URBANWORKS_M11_FIXTURES");
            if(string.IsNullOrEmpty(directory))return;
            Directory.CreateDirectory(directory);
            File.WriteAllBytes(Path.Combine(directory,name+".uws"),book.SaveTerritory());
        }

        [UnitySetUp]
        public IEnumerator OpenLab()
        {
            lab=Object.FindAnyObjectByType<SketchView>();
            if(!lab)lab=new GameObject("Lot tests").AddComponent<SketchView>();
            yield return null;
            var doc=lab.GetComponentInChildren<UIDocument>();
            Assert.IsNotNull(doc);
            SetUIContent(doc);
            hud=doc.rootVisualElement.Q("hud");
            Call("EndMove");
            Call("LeaveLots");
            Call("StopDrawing");
            lab.OpenNetwork(NewCity().SaveTerritory());
            Aim(-72,0,145);
            yield return new WaitForSecondsRealtime(.4f);
        }

        [UnityTest]
        public IEnumerator B01_DrawAndEditThreeShapes()
        {
            var city=NewCity();
            AddRoad(city,new Point(-50,0),new Point(125,0));
            Load(city);
            if (!hud.Q("infrastructure").ClassListContains("on")) yield return Click("infrastructure");
            yield return Click("lots");
            var shapes=new[]
            {
                new[]{new Point(-25,7),new Point(-2,7),new Point(-12,29)},
                new[]{new Point(6,7),new Point(32,7),new Point(32,18),new Point(19,18),new Point(19,35),new Point(6,35)},
                new[]{new Point(42,7),new Point(104,7),new Point(104,16),new Point(42,16)}
            };
            for(int i=0;i<shapes.Length;i++)
            {
                yield return Click("Draw lot","Desenhar lote");
                if(i==0)
                {
                    var pixel=(Vector2)Call("ScreenPoint",new Point(-50,6));
                    var mouse=Mouse.current??InputSystem.AddDevice<Mouse>();
                    InputSystem.QueueDeltaStateEvent(mouse.position,new Vector2(pixel.x,Screen.height-pixel.y));
                    yield return null;
                    var args=new object[]{pixel,0L,0d};
                    var snapped=(Point)Call("LotPointer",args);
                    Assert.That((snapped-new Point(-50,6)).Length,Is.LessThan(.01));
                    Assert.That(Get<IList>("lotAnchors").Count,Is.EqualTo(2));
                    yield return Capture("B-01-ancoras-viarias");
                }
                foreach(var p in shapes[i]) Tap(p);
                Assert.That(Get<List<Point>>("lotDraft").Count,Is.EqualTo(shapes[i].Length));
                Assert.That(Book.Lots.Count,Is.EqualTo(i));
                yield return Click("Review","Revisar");
                var planned=Get<LotChange>("lotProposal");
                Assert.IsNotNull(planned,Get<LotDiagnostic>("lotDiagnostic").Refusal.ToString());
                Assert.That(planned.Assessments[0].After.State,Is.EqualTo(LotAssessmentState.Valid));
                Assert.That(planned.Assessments[0].After.ConfirmedFrontageLength,Is.GreaterThan(0));
                if(i==0)yield return Capture("B-01-previa-triangular");
                yield return Click("Confirm lot");
                Assert.That(Book.Lots.Assessment(planned.Added[0].Id),Is.SameAs(planned.Assessments[0].After));
                Assert.That(Get<bool>("lotDefinitionOpen"),Is.True);
                yield return Click("Cancel");
            }
            Assert.That(Book.Lots.All.Select(x=>x.Boundary.Count),Is.EqualTo(new[]{3,6,4}));
            var triangle=Book.Lots.All.First();
            var old=triangle.Boundary.Vertices.Single(v=>v.Z>20);
            Tap(new Point(-13,13));
            World(EventType.MouseDown,old);
            World(EventType.MouseDrag,new Point(old.X,old.Z+4));
            Assert.IsNull(Get<LotChange>("lotProposal"),"drag has no territory proposal");
            World(EventType.MouseUp,new Point(old.X,old.Z+4));
            Assert.IsNotNull(Get<LotChange>("lotProposal"));
            Assert.That(Book.Lots.All.First().Boundary.Vertices.Contains(old),Is.True);
            yield return Click("Confirm","Confirmar");
            Assert.That(Book.Lots.All.First().Boundary.Vertices.Contains(old),Is.False);
            yield return Capture("B-01-tres-lotes-confirmados");
            var editedVertex=Book.Lots.All.First().Boundary.Vertices.Single(v=>v.Z>20);
            World(EventType.MouseDown,editedVertex);
            World(EventType.MouseUp,editedVertex+new Point(0,4));
            Assert.IsNotNull(Get<LotChange>("lotProposal"));
            Book.Undo();
            var revised=Book.SaveTerritory();
            yield return Click("Confirm","Confirmar");
            Assert.That(Get<LotDiagnostic>("lotDiagnostic").Refusal,Is.EqualTo(LotRefusal.StaleProposal));
            Assert.That(Book.SaveTerritory(),Is.EqualTo(revised));
            Call("ClearLotDraft");
            Measure();
        }

        [UnityTest]
        public IEnumerator B02_CornerRoadSplit()
        {
            var city=NewCity();
            AddRoad(city,new Point(-55,-20),new Point(100,-20));
            AddRoad(city,new Point(-33,-20),new Point(-33,65));
            long side=city.FindAxis(new Point(-33,20),.1,false,out _).Id;
            long bottom=city.FindAxis(new Point(0,-20),.1,false,out _).Id;
            var boundary=Polygon(new Point(-27,-3),new Point(-16,-14),new Point(48,-14),
                new Point(48,31),new Point(-27,31));
            AddLot(city,boundary,new LotFrontage(1,0,64,bottom),new LotFrontage(4,0,34,side));
            Load(city);
            var cross=RoadProposal(Book,new Point(14,-55),new Point(14,-20),out var reason,out _);
            Assert.IsNotNull(cross,reason);
            var evaluated=cross.LotAssessments.Single(x=>x.LotId==1).After;
            Assert.That(evaluated.Frontages.Single(x=>x.Reference.EdgeIndex==1).Lineage.Select(x=>x.RoadId).Distinct().Count(),Is.EqualTo(2));
            Assert.That(evaluated.Frontages.Single(x=>x.Reference.EdgeIndex==4).Supports.Any(s=>s.RoadId==side && s.HasContact),Is.True);
            ShowRoadProposal(cross);
            yield return Capture("B-02-cruzamento-previa");
            Assert.That(Book.Commit(cross),Is.True);
            Call("EndMove");
            SelectLot(1);
            Assert.That(Book.Lots.All.Single().Boundary.Vertices,Is.EqualTo(boundary.Vertices));
            yield return Capture("B-02-esquina-confirmada");
        }

        [UnityTest]
        public IEnumerator B03_AvenueWithThreeLots()
        {
            var city=NewCity();
            const string avenue="avenida-canteiro";
            double width=Get<Dictionary<string,Band[]>>("sections")[avenue].Sum(x=>x.width);
            double curb=width/2;
            long main=AddRoad(city,new Point(-50,0),new Point(110,0),avenue,width);
            long other=AddRoad(city,new Point(12,38),new Point(52,38));
            AddLot(city,Rectangle(-28,curb,-3,30),new LotFrontage(0,0,25,main));
            AddLot(city,Rectangle(18,curb+.4,43,32),new LotFrontage(0,0,25,main),new LotFrontage(2,0,25,other));
            AddLot(city,Rectangle(59,curb+.43,84,30),new LotFrontage(0,0,25,main));
            Load(city);
            SelectLot(3);
            yield return Capture("B-03-antes");
            Call("LeaveLots");
            var before=Book.SaveTerritory();
            var moved=Book.MoveGroup(new[]{main},Array.Empty<long>(),new Point(0,-.3),out var reason,out _);
            Assert.IsNotNull(moved,reason);
            Assert.That(moved.LotAssessments.Select(x=>x.After.State),Is.EqualTo(new[]{
                LotAssessmentState.Valid,LotAssessmentState.ValidWithLostFrontages,LotAssessmentState.NoValidFrontage}));
            ShowRoadProposal(moved);
            yield return Capture("B-03-previa");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(before));
            Assert.That(Book.Commit(moved),Is.True);
            Call("EndMove");
            SelectLot(3);
            Assert.That(Book.Lots.Assessment(3).BuildableRegion,Is.Null);
            yield return Capture("B-03-confirmada");
            Call("UndoNetwork",false);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator B04_IntrusionAndOverlapRefused()
        {
            var city=NewCity();
            AddLot(city,Rectangle(15,4,52,30));
            Load(city);
            var before=Book.SaveTerritory();
            Assert.IsNull(RoadProposal(Book,new Point(-30,13),new Point(83,13),out _,out var intrusion));
            Assert.That(intrusion?.LotId,Is.EqualTo(1));
            Assert.That(intrusion?.Area,Is.GreaterThan(.5));
            Set("diagnostic",intrusion);
            yield return Capture("B-04-veto-viario");
            Call("BeginLots");
            yield return Click("Draw lot","Desenhar lote");
            foreach(var p in new[]{new Point(35,12),new Point(68,12),new Point(68,32),new Point(35,32)})Tap(p);
            Assert.That(Get<List<Point>>("lotDraft").Count,Is.EqualTo(4));
            yield return Click("Review","Revisar");
            Assert.That(Get<LotDiagnostic>("lotDiagnostic").OtherLotId,Is.EqualTo(1));
            yield return Capture("B-04-lote-conflitante");
            Assert.That(Book.SaveTerritory(),Is.EqualTo(before));
        }

        [UnityTest]
        public IEnumerator B05_B06_B07_FrontageHistoryAndReopening()
        {
            var city=NewCity();
            long road=AddRoad(city,new Point(-15,0),new Point(104,0));
            AddLot(city,Rectangle(15,6,85,25),new LotFrontage(0,0,70,road));
            Load(city);
            var lost=Book.RemoveRoad(road,out var reason);
            Assert.That(Book.Commit(lost),Is.True,reason);
            Call("Bake");
            SelectLot(1);
            Assert.That(Book.Lots.Assessment(1).State,Is.EqualTo(LotAssessmentState.NoValidFrontage));
            yield return Capture("B-05-perdida");
            long replacement=AddRoad(Book,new Point(34,0),new Point(63,0));
            Call("Bake");
            var withCandidate=Book.SaveTerritory();
            var candidate=Book.Lots.Assessment(1).Candidates.Single();
            Assert.That(candidate.RoadId,Is.EqualTo(replacement));
            Assert.That(Book.Lots.Assessment(1).Frontages.Single().Lineage.Single().RoadId,Is.EqualTo(road));
            yield return Capture("B-05-candidata");
            yield return Click("Accept road #"+replacement+" · edge 1 · "+Metres(candidate.Start)+"–"+Metres(candidate.End),
                "Aceitar via #"+replacement+" · aresta 1 · "+Metres(candidate.Start)+"–"+Metres(candidate.End));
            Assert.IsNotNull(Get<LotChange>("lotProposal"));
            Assert.That(Book.SaveTerritory(),Is.EqualTo(withCandidate));
            yield return Click("Confirm","Confirmar");
            var accepted=Book.SaveTerritory();
            var vertex=Book.Lots.All.Single().Boundary.Vertices[2];
            World(EventType.MouseDown,vertex);
            World(EventType.MouseUp,vertex+new Point(0,5));
            Assert.IsNotNull(Get<LotChange>("lotProposal"));
            yield return Click("Confirm","Confirmar");
            var edited=Book.SaveTerritory();
            Call("UndoNetwork",false);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(accepted));
            Call("UndoNetwork",false);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(withCandidate));
            Call("UndoNetwork",false);
            // The ID allocator is monotonic across Undo of road creation.
            Assert.That(Book.Count,Is.Zero);
            Assert.That(Book.Lots.Assessment(1).State,Is.EqualTo(LotAssessmentState.NoValidFrontage));
            Call("UndoNetwork",true);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(withCandidate));
            Call("UndoNetwork",true);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(accepted));
            SelectLot(1);
            yield return Capture("B-05-aceita-B-06-restaurada");
            Call("UndoNetwork",true);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(edited));
            long ambiguous=AddAmbiguousLot(Book);
            edited=Book.SaveTerritory();
            var canonical=Book.Lots.Assessment(1).Frontages.Single().Lineage.ToArray();
            if (!string.IsNullOrEmpty(Evidence))
            {
                var path=Path.Combine(Evidence,"B-07-territorio.uws");
                lab.SaveTerritoryFile(path);
                Assert.That(File.ReadAllBytes(path),Is.EqualTo(edited));
                lab.OpenNetwork(File.ReadAllBytes(path));
            }
            else lab.OpenNetwork(edited);
            Assert.That(Book.SaveTerritory(),Is.EqualTo(edited));
            Assert.That(Book.Lots.Assessment(1).Frontages.Single().Lineage.ToArray(),Is.EqualTo(canonical));
            Assert.That(Book.Lots.Assessment(ambiguous).Frontages.Single().Lineage.Count(x=>x.Ambiguous),Is.EqualTo(2));
            SelectLot(ambiguous);
            yield return Capture("B-07-reaberta");
        }

        private static long AddAmbiguousLot(Sketchbook book)
        {
            long via=AddRoad(book,new Point(0,-43),new Point(95,-43));
            var original=Rectangle(30,-37,50,-20);
            long lot=book.Lots.NextLotId;
            AddLot(book,original,new LotFrontage(0,0,20,via));
            var split=book.SplitLot(lot,new[]{Rectangle(30,-37,39.9996,-20),Rectangle(40.0004,-37,50,-20)},out _);
            Assert.That(book.Commit(split),Is.True);
            Assert.That(book.Commit(book.Split(via,new Point(40,-43),out _)),Is.True);
            var union=book.MergeLots(split.Added.Select(x=>x.Id).ToArray(),original,out _);
            Assert.That(book.Commit(union),Is.True);
            return union.Added[0].Id;
        }

        private void Measure()
        {
            if(string.IsNullOrEmpty(Evidence))return;
            var valid=Rectangle(42,-15,92,-6);
            var occupied=Rectangle(-20,8,-8,15);
            var city=Book;
            var road=city[0].Id;
            var snaps=new Dictionary<Point,long>{{new Point(42,-6),road},{new Point(92,-6),road}};
            var before=city.SaveTerritory();
            Directory.CreateDirectory(Evidence);
            using var output=new StreamWriter(Path.Combine(Evidence,"previa.csv"));
            output.WriteLine("scenario,sample,ticks,ticks_per_second,allocated_bytes,initial_lots");
            Sample("valid",city,valid,snaps,false);
            Sample("overlap",city,occupied,new Dictionary<Point,long>(),true);
            Assert.That(city.SaveTerritory(),Is.EqualTo(before),"measurement discards every proposal");

            void Sample(string name,Sketchbook book,LotPolygon lot,Dictionary<Point,long> marks,bool refused)
            {
                for(int i=-10;i<80;i++)
                {
                    long allocated=GC.GetAllocatedBytesForCurrentThread();
                    long begin=System.Diagnostics.Stopwatch.GetTimestamp();
                    var change=book.PreviewDrawnLot(lot,marks,out var diagnostic);
                    long ticks=System.Diagnostics.Stopwatch.GetTimestamp()-begin;
                    allocated=GC.GetAllocatedBytesForCurrentThread()-allocated;
                    Assert.That(change==null,Is.EqualTo(refused));
                    if(refused)Assert.That(diagnostic.Refusal,Is.EqualTo(LotRefusal.Overlap));
                    if(i>=0)output.WriteLine($"{name},{i+1},{ticks},{System.Diagnostics.Stopwatch.Frequency},{allocated},{book.Lots.Count}");
                }
            }
        }

        private IEnumerator Capture(string name)
        {
            yield return new WaitForSecondsRealtime(.16f);
            if(string.IsNullOrEmpty(Evidence))yield break;
            Directory.CreateDirectory(Evidence);
            var path=Path.Combine(Evidence,name+".png");
            // The evidence project enables Unity's built-in capture module. The
            // regular PlayMode suite does not require it.
            var capture=Type.GetType("UnityEngine.ScreenCapture, UnityEngine.ScreenCaptureModule");
            Assert.IsNotNull(capture,"Enable the built-in Screen Capture module in the evidence project.");
            capture.GetMethod("CaptureScreenshot",new[]{typeof(string),typeof(int)}).Invoke(null,new object[]{path,1});
            float limit=Time.realtimeSinceStartup+4;
            while(!File.Exists(path) && Time.realtimeSinceStartup<limit)yield return null;
            Assert.That(File.Exists(path),Is.True,"Play capture "+name);
        }

        private IEnumerator Click(string english,string portuguese=null)
        {
            yield return new WaitForSecondsRealtime(.12f);
            var pointer=(RuntimePanelSimulator)simulate;
            for(int i=0;i<18;i++)pointer.FrameUpdate(.02);
            var button=hud.Q(english) ?? (portuguese==null?null:hud.Q(portuguese));
            Assert.IsNotNull(button,english);
            var hit=hud.panel.Pick(button.worldBound.center);
            Assert.That(hit==button || hit!=null && button.Contains(hit),Is.True,english+" hit "+hit?.name);
            pointer.Click(button);
            yield return new WaitForSecondsRealtime(.22f);
            pointer.FrameUpdate();
        }

        private string Metres(double value)=>(string)Call("Meters",value);
        private void Aim(float x,float z,float size)
        {
            var camera=Get<Camera>("view");
            camera.orthographic=true;
            camera.orthographicSize=size;
            Set("focus",new Vector3(x,0,z));
            Set("yaw",0f);
            Call("PositionCamera");
        }
        private void SelectLot(long id)
        {
            Call("BeginLots");
            Set("selectedLot",id);
        }
        private void ShowRoadProposal(Sketchbook.Change change)
        {
            Set("proposal",change);
            Set("frozen",true);
            Call("RenderProposal");
        }
        private void Load(Sketchbook city)=>lab.OpenNetwork(city.SaveTerritory());
        private Sketchbook NewCity()=>new Sketchbook(Get<Dictionary<string,Band[]>>("sections"));
        private void Tap(Point point)
        {
            World(EventType.MouseDown,point);
            if(Get<int>("cameraButton")==0)
                Call("UpdateCameraGesture",(Vector2)Call("ScreenPoint",point),false,true);
            else World(EventType.MouseUp,point);
        }
        private void World(EventType type,Point point)
        {
            var pixel=(Vector2)Call("ScreenPoint",point);
            var kind=typeof(SketchView).GetNestedType("WorldEvent",BindingFlags.NonPublic);
            var evt=Activator.CreateInstance(kind);
            kind.GetField("type").SetValue(evt,type);
            kind.GetField("mousePosition").SetValue(evt,pixel);
            Set("consumedFrame",-1);
            Call("ProcessWorld",evt,pixel);
        }
        private T Get<T>(string name)=>(T)typeof(SketchView).GetField(name,Private).GetValue(lab);
        private void Set(string name,object value)=>typeof(SketchView).GetField(name,Private).SetValue(lab,value);
        private object Call(string name,params object[] args)=>
            typeof(SketchView).GetMethod(name,Private|BindingFlags.Static).Invoke(lab,args);

        private static Sketchbook.Change RoadProposal(Sketchbook book,Point a,Point b,out string why,
            out SpatialDiagnostic? diagnostic,string profile=Profile,double width=12)
        {
            Assert.That(Alignment.TryCreate(a,(a+b)*.5,b,width,out var axis,out why),Is.True,why);
            return book.Propose(profile,axis,out why,out diagnostic);
        }
        private static long AddRoad(Sketchbook book,Point a,Point b,string profile=Profile,double width=12)
        {
            var proposal=RoadProposal(book,a,b,out var why,out _,profile,width);
            Assert.That(book.Commit(proposal),Is.True,why);
            return proposal.After[0].Id;
        }
        private static LotPolygon Polygon(params Point[] points)
        {
            Assert.That(LotPolygon.TryCreate(points,out var lot,out var fault,out _),Is.True,fault.ToString());
            return lot;
        }
        private static LotPolygon Rectangle(double x,double z,double right,double top)=>
            Polygon(new Point(x,z),new Point(right,z),new Point(right,top),new Point(x,top));
        private static void AddLot(Sketchbook book,LotPolygon polygon,params LotFrontage[] frontages)
        {
            var change=book.CreateLot(polygon,frontages,out var diagnostic);
            Assert.That(book.Commit(change),Is.True,diagnostic.Refusal+" "+diagnostic.Area);
        }
    }
}
