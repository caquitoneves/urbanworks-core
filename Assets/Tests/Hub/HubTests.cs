using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using UnityEngine.UIElements;
using UnityEngine.UIElements.TestFramework;

namespace Urbanworks.Client.Tests
{
    public class HubTests : RuntimeUITestFixture
    {
        private VisualElement hud;
        private RuntimePanelSimulator pointer;
        private VisualElement Get(string name) => hud.Q(name) ?? throw new AssertionException(name);
        private IEnumerator Click(string name)
        {
            for(int i=0;i<24;i++)pointer.FrameUpdate(.02);
            var button=Get(name);
            var hit=hud.panel.Pick(button.worldBound.center);
            Debug.Log($"SIM {name} hit={hit?.name} mode={button.pickingMode} pos={button.worldBound} camera={Get("cameraOrb").worldBound.width}");
            pointer.Click(button);
            yield return new WaitForSecondsRealtime(.35f);
            pointer.FrameUpdate();
        }

        [UnityTest]
        public IEnumerator HubPointerAndLanguage()
        {
            var lab=Object.FindAnyObjectByType<SketchView>();
            if(!lab)lab=new GameObject("Hub test").AddComponent<SketchView>();
            yield return null;
            var doc=lab.GetComponentInChildren<UIDocument>();
            Assert.IsNotNull(doc);
            SetUIContent(doc);
            hud=doc.rootVisualElement.Q("hud");
            pointer=(RuntimePanelSimulator)simulate;
            yield return new WaitForSecondsRealtime(4.6f);
            var camera=Get("cameraOrb");
            Assert.IsFalse(camera.ClassListContains("open"),"intro");
            pointer.MouseMove(camera);
            yield return null;
            Assert.IsFalse(camera.ClassListContains("open"),"delay");
            yield return new WaitForSecondsRealtime(.25f);
            Assert.IsTrue(camera.ClassListContains("open"),"hover");
            pointer.MouseMove(hud.worldBound.center);
            yield return new WaitForSecondsRealtime(.15f);
            Assert.IsTrue(camera.ClassListContains("open"),"grace");
            yield return new WaitForSecondsRealtime(.4f);
            Assert.IsFalse(camera.ClassListContains("open"),"leave");
            yield return Click("settingsOrb");
            Assert.IsTrue(Get("settingsMenu").ClassListContains("shown"),"settings");
            string lang=Get("PT").ClassListContains("on")?"PT":"EN";
            yield return Click(lang=="PT"?"EN":"PT");
            yield return Click(lang);
            Assert.IsTrue(Get(lang).ClassListContains("on"),"language");
            yield return Click("settingsOrb");
            Assert.IsFalse(Get("settingsMenu").ClassListContains("shown"),"close after language");
            yield return Click("settingsOrb");
            Assert.IsTrue(Get("settingsMenu").ClassListContains("shown"),"reopen");
            yield return Click("settingsOrb");
            yield return Click("cameraOrb");
            Assert.IsTrue(camera.ClassListContains("open"),"camera");
            foreach(var id in new[]{"view-2d","view-3d","orbit"})
            {
                yield return Click(id);
                Assert.IsTrue(Get(id).ClassListContains("on"),id);
            }
            yield return Click("home");
            Assert.IsFalse(Get("orbit").ClassListContains("on"),"home");
            yield return Click("timeOrb");
            Assert.IsTrue(Get("timeOrb").ClassListContains("open"),"time");
            foreach(var speed in new[]{"1×","2×","3×","pause"})
            {
                yield return Click(speed);
                Assert.IsTrue(Get(speed).ClassListContains("on"),speed);
            }
            yield return Click("pause");
            Assert.IsTrue(Get("3×").ClassListContains("on"),"resume");
            yield return Click("1×");
            if(!Get("infrastructure").ClassListContains("on"))yield return Click("infrastructure");
            yield return Click("plus");
            Assert.IsTrue(Get("drawer").ClassListContains("shown"),"open catalog");
            yield return Click("family-2");
            Assert.AreEqual(DisplayStyle.None,Get("card-alley").resolvedStyle.display);
            Assert.AreEqual(DisplayStyle.Flex,Get("card-bike-collector").resolvedStyle.display);
            yield return Click("family-0");
            yield return Click("card-tree-lined-local");
            Assert.IsFalse(Get("drawer").ClassListContains("shown"),"close catalog");
            Assert.IsTrue(Get("quick-tree-lined-local").ClassListContains("on"),"active shortcut");
        }
    }
}
