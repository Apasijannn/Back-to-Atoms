#if UNITY_EDITOR
using System.Collections;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Urai.Tests
{
    // Exercises the intro, UI tour, and banana demo through the same actions available to players.
    // Step screenshots are saved in Logs/shots.
    public class TutorialTests
    {
        const string Scene="Assets/Scenes/Gameplay.unity";
        const string Menu="Assets/Scenes/MainMenu.unity";

        TutorialDirector director;
        GameSession session;
        ToolController tools;
        Interactions interactions;

        [UnityTest]
        public IEnumerator IntroTypingPlaysTicksWithoutPlayerInput()
        {
            Progress.ResetAll();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene,new LoadSceneParameters(LoadSceneMode.Single));
            var guide=Object.FindFirstObjectByType<TutorialDirector>();
            yield return Wait(() => guide.Step==1);
            var effects=Sfx.Instance.GetComponents<AudioSource>().First(s => !s.loop);
            yield return Wait(() => effects.isPlaying,1.5f);
            Assert.IsTrue(effects.isPlaying,"Typing plays on the effects channel without a button press");
            yield return new WaitForSecondsRealtime(Sfx.Instance.click.length+.06f);
            yield return Wait(() => effects.isPlaying,.6f);
            Assert.IsTrue(effects.isPlaying,"Typing plays another tick as more letters appear");
            guide.introNext.onClick.Invoke();
            yield return new WaitForSecondsRealtime(.3f);
            Assert.IsFalse(effects.isPlaying,"Completing the line stops the ticks");
            guide.skip.onClick.Invoke();
            Progress.ResetAll();
        }

        [UnityTest,Timeout(400000)]
        public IEnumerator TutorialRunsFromStartToFinish()
        {
            Progress.ResetAll();
            Progress.WarningSeen=false;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Menu,new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var menu=Object.FindFirstObjectByType<MainMenuController>();
            Assert.IsFalse(menu.warning.gameObject.activeSelf);
            Assert.AreEqual("Start Game",menu.playLabel.text);
            menu.play.onClick.Invoke();
            Assert.IsTrue(menu.warning.gameObject.activeSelf);
            menu.warningOk.onClick.Invoke();
            yield return PlayThrough(false);
        }

        [UnityTest,Timeout(400000)]
        public IEnumerator SettingsReplaysTutorialWithCarbonAlreadyCollected()
        {
            Progress.ResetAll();
            Progress.WarningSeen=true;
            Progress.TutorialDone=true;
            Progress.Add("C");
            Progress.Add("H");
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Menu,new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var menu=Object.FindFirstObjectByType<MainMenuController>();
            Assert.AreEqual("Continue",menu.playLabel.text);
            menu.settings.onClick.Invoke();
            Assert.IsTrue(menu.settingsPanel.overlay.gameObject.activeSelf);
            Assert.AreEqual("Replay tutorial",menu.settingsPanel.tutorial.GetComponentInChildren<TMPro.TMP_Text>().text);
            menu.settingsPanel.tutorial.onClick.Invoke();
            yield return PlayThrough(true);
            Assert.IsTrue(Progress.Has("H"));
            Progress.ResetAll();
        }

        IEnumerator PlayThrough(bool carbonAlreadyCollected)
        {
            yield return Wait(() => SceneManager.GetActiveScene().path==Scene && Object.FindFirstObjectByType<TutorialDirector>());
            Assert.AreEqual(Scene,SceneManager.GetActiveScene().path);
            yield return new WaitForSeconds(.6f);
            director=Object.FindFirstObjectByType<TutorialDirector>();
            session=director.session;
            tools=director.tools;
            interactions=director.interactions;
            Assert.IsFalse(Progress.ReplayTutorial);
            Assert.AreEqual("Discover the elements",session.hud.title.text);
            Assert.AreEqual(carbonAlreadyCollected ? "2/18 elements" : "0/18 elements",session.hud.counter.text);
            Assert.AreEqual("Banana",Catalog.Get("pisang").name);
            Assert.AreEqual("Carbon",Elements.Get("C").name);

            // 1. Introduction.
            for (int page=1;page<=3;page++)
            {
                yield return Wait(() => director.Step>=page);
                if (page==2)
                {
                    Assert.Less(director.introBody.maxVisibleCharacters,int.MaxValue,"The narration should begin typing");
                    director.introNext.onClick.Invoke();
                    yield return null;
                    Assert.AreEqual(page,director.Step,"A click during typing reveals the full line on the same page");
                    Assert.AreEqual(int.MaxValue,director.introBody.maxVisibleCharacters);
                }
                yield return new WaitForSeconds(.5f);
                yield return Wait(() => director.introBody.maxVisibleCharacters==int.MaxValue);
                Assert.AreEqual(TutorialDirector.Phase.Intro,director.Current);
                Shot($"a_intro_{page}");
                director.introNext.onClick.Invoke();
            }

            // 2. UI tour: click anywhere to continue.
            int tour=0;
            yield return Wait(() => director.Current==TutorialDirector.Phase.Tour);
            while (director.Current==TutorialDirector.Phase.Tour)
            {
                yield return Wait(() => director.WaitingClick || director.Current!=TutorialDirector.Phase.Tour);
                if (director.Current!=TutorialDirector.Phase.Tour) break;
                yield return new WaitForSeconds(.5f);
                yield return Wait(() => director.spotlight.body.maxVisibleCharacters==int.MaxValue);
                Debug.Log($"[tutorial] tour {tour+1}: {director.Heading} t={Time.realtimeSinceStartup:F1}");
                Assert.IsEmpty(director.spotlight.stepLabel.text);
                Assert.IsFalse(director.cards.Showing);
                // The periodic table preview is opened on purpose in the "Your periodic table" step.
                Assert.AreEqual(director.Heading=="Your periodic table",director.collection.overlay.gameObject.activeSelf);
                StringAssert.DoesNotContain("Check both clips",director.spotlight.body.text);
                if (tour==5)
                {
                    Assert.AreEqual("Periodic Table",director.Heading);
                    director.spotlight.Refresh();
                    var focus=director.spotlight.mask.material.GetVector("_FocusA");
                    Assert.Greater(focus.z,0f,"The clipboard must actually be lit");
                    var rect=director.spotlight.mask.rectTransform;
                    var center=RectTransformUtility.WorldToScreenPoint(null,rect.TransformPoint(rect.rect.min+new Vector2(focus.x,focus.y)));
                    var projected=SpotlightOverlay.ScreenRect(director.gameCamera,tools.periodicBoard.bounds).Value;
                    Assert.IsTrue(projected.Contains(center));
                }
                if (tour==6) Assert.IsTrue(session.hud.periodic.overlay.gameObject.activeSelf);
                if (director.Heading=="Trash bin")
                {
                    director.spotlight.Refresh();
                    Assert.Greater(director.spotlight.mask.material.GetVector("_FocusA").z,0f);
                    // The spotlight puts the heading in bold above the text.
                    StringAssert.EndsWith("\nDrag unwanted items into the bin to discard them.",director.spotlight.body.text);
                }
                Shot($"b_tour_{++tour:00}");
                int before=director.Step;
                director.spotlight.OnPointerClick(null);
                yield return Wait(() => director.Step>before || director.Current!=TutorialDirector.Phase.Tour);
            }
            Assert.AreEqual(11,tour,"The tour includes the trash bin spotlight.");
            Assert.IsFalse(session.hud.periodic.overlay.gameObject.activeSelf);

            // 3. Banana demo.
            yield return Click("c_demo_00");
            yield return Wait(() => Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Any(t => t.GetComponent<BoxOpener>()));
            var box=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).First(t => t.GetComponent<BoxOpener>());
            CollectionAssert.AreEqual(new[] { "pisang" },box.GetComponent<Openable>().contents);
            yield return Wait(() => !box.Busy);
            yield return Snap("c_demo_01_box");
            box.UseHand();

            yield return Wait(() => director.Heading=="Peel the banana");
            yield return Snap("c_demo_02_peel");
            interactions.Hand(Find("pisang"),Vector3.zero);

            yield return Wait(() => director.Heading=="Pick up the Blowtorch");
            yield return Snap("c_demo_03_torch_button");
            tools.ToggleTool(ToolType.Torch);

            yield return Wait(() => director.Heading=="Char the peel");
            yield return Snap("c_demo_04_burn");
            var peel=Find("kulit_pisang");
            for (int frame=0;frame<600 && peel && !interactions.Heat(peel,peel.Table.Bounds.center,1f/30f);frame++) yield return null;

            Assert.IsNotNull(Find("daging_pisang"));
            director.spotlight.Refresh();
            Assert.Zero(director.spotlight.mask.material.GetVector("_FocusA").z,
                "The peel spotlight closes after charring without moving to the banana flesh.");
            yield return Wait(() => director.Heading=="Return to Hand");
            yield return Snap("c_demo_05_release");
            tools.ReleaseTool();

            yield return Wait(() => director.Heading=="Bring out the Blender");
            yield return Snap("c_demo_06_blender_button");
            tools.ToggleBlender();

            // Mode bebas: blender ikut kursor, lalu ditaruh dengan klik di meja.
            yield return Wait(() => director.Heading=="Place the Blender");
            Assert.IsTrue(tools.CarryingBlender,"The Blender follows the cursor until it is placed");
            // Di tes, mouse diam di pojok layar. Blender dibawa dulu ke titik kosong di meja, lalu ditaruh di sana.
            var spot=new Vector3(-3.4f,tools.Blender.transform.position.y,1.2f);
            tools.Blender.MoveBy(spot-tools.Blender.transform.position);
            Vector2 place=director.gameCamera.WorldToScreenPoint(new Vector3(spot.x,0f,spot.z));
            tools.HandlePointer(place,true,true,false,false);
            tools.HandlePointer(place,false,false,true,false);
            Assert.IsFalse(tools.CarryingBlender,"A click on the table puts the Blender down");

            yield return Wait(() => director.Heading=="Grind the charcoal");
            yield return Snap("c_demo_07_blend");
            var contents=tools.Blender.Contents;
            var charcoal=Find("arang_kulit");
            Assert.IsNull(contents.RejectReason(charcoal.Table));
            Canvas.ForceUpdateCanvases();
            director.spotlight.Refresh();
            var camera=director.gameCamera;
            Vector2 from=camera.WorldToScreenPoint(charcoal.Table.MainBounds.center);
            Vector2 to=camera.WorldToScreenPoint(tools.Blender.glass.GetComponent<Renderer>().bounds.center);
            Vector2 between=Vector2.Lerp(from,to,.5f);
            var mask=director.spotlight.mask;
            Assert.IsFalse(mask.Raycast(from,null),"The charcoal can be picked up in its spotlight");
            Assert.IsFalse(mask.Raycast(to,null),$"The blender jar has its own spotlight at {to} in viewport {camera.pixelRect}");
            Assert.IsTrue(mask.Raycast(between,null),"The gap between both spotlights is dimmed and blocks new clicks");
            tools.HandlePointer(from,true,true,false,false);
            var initial=charcoal.transform.position;
            tools.HandlePointer(between,false,true,false,true);
            Assert.AreNotEqual(initial,charcoal.transform.position,"Charcoal continues following a drag across the dimmed area");
            tools.HandlePointer(to,false,true,false,false);
            tools.HandlePointer(to,false,false,true,false);
            Assert.AreEqual(charcoal.Table,contents.Item,"Charcoal can be dropped into the blender from its own spotlight");
            yield return Wait(() => contents.CanTakeOut);
            yield return Wait(() => director.Heading=="Start the Blender");
            Assert.AreEqual("Start the Blender",director.Heading);
            yield return Snap("c_demo_07_power_button");
            Canvas.ForceUpdateCanvases();
            director.spotlight.Refresh();
            Vector2 power=camera.WorldToScreenPoint(tools.Blender.button.GetComponent<Renderer>().bounds.center);
            var buttonFocus=mask.material.GetVector("_FocusA");
            Assert.IsFalse(mask.Raycast(power,null),$"Power button {power} must accept the click: viewport={camera.pixelRect}, focus={buttonFocus}");
            Assert.IsTrue(mask.Raycast(to,null),"The jar is no longer highlighted");
            tools.HandlePointer(power,true,true,false,false);
            tools.HandlePointer(power,false,false,true,false);
            Assert.IsTrue(tools.Blender.IsOn);

            yield return Wait(() => director.cards.Showing || director.Heading=="Tutorial complete");
            if (carbonAlreadyCollected)
            {
                Assert.IsFalse(director.cards.Showing,"Carbon already in the collection should not open a new card");
            }
            else
            {
                Assert.IsTrue(director.cards.Showing);
                Assert.AreEqual("Banana → Banana peel → Banana peel charcoal → Carbon",director.cards.found.text);
                yield return Snap("c_demo_08_card");
                director.cards.close.onClick.Invoke();
            }

            yield return Wait(() => director.Heading=="Tutorial complete");
            Assert.AreEqual("Tutorial complete",director.Heading);
            Assert.IsFalse(director.Finished);
            yield return Click("c_demo_09_ready");
            yield return Wait(() => director.Finished);
            Assert.IsFalse(director.spotlight.gameObject.activeSelf);
            Assert.IsFalse(director.skip.gameObject.activeSelf);
            Assert.IsFalse(tools.Locked);
            Assert.IsFalse(session.tutorial);
            Assert.IsTrue(Progress.TutorialDone);
            Assert.IsTrue(Progress.Has("C"),"Carbon from the demo enters the collection");
            Assert.IsTrue(session.IsFound("C"),"Carbon from the demo counts toward the current Shipment 1");
            Assert.AreEqual(carbonAlreadyCollected ? "2/18 elements" : "1/18 elements",session.hud.counter.text);
            Assert.AreEqual(Scene,SceneManager.GetActiveScene().path);

            yield return Wait(() => Object.FindFirstObjectByType<BoxOpener>());
            var remainder=Object.FindFirstObjectByType<BoxOpener>().GetComponent<TableItem>();
            CollectionAssert.AreEqual(new[] { "segelas_es","garam" },remainder.GetComponent<Openable>().contents);
            yield return Wait(() => !remainder.Busy);
            remainder.UseHand();
            yield return Wait(() => session.ItemsOnTable().Any(item => item.id=="garam"));
            Assert.IsNotNull(Find("segelas_es"));
            Assert.IsNotNull(Find("garam"));
            yield return Wait(() => !Find("segelas_es").Table.Busy && !Find("garam").Table.Busy);
            var ice=Find("segelas_es");
            interactions.Knife(ice,Interactions.Rule(ice,ToolType.Knife),0f,ice.Table.Bounds.center);
            Assert.AreEqual("The knife can't cut the glass of ice.",tools.status.text);
            Assert.AreEqual("segelas_es",ice.id);

            yield return Wait(() => !remainder);
            session.TickIdle(GameSession.HintDelay,true);
            Assert.IsTrue(session.hud.hintCard.gameObject.activeSelf);
            Assert.IsNotEmpty(session.hud.hintText.text);
            Assert.IsTrue(session.ItemsOnTable().All(item => item.id!="pisang"));
            Assert.IsFalse(director.spotlight.gameObject.activeSelf);
            Shot("d_shipment_1_free_play");
            if (!carbonAlreadyCollected) Progress.ResetAll();
        }

        [UnityTest]
        public IEnumerator SkipStartsNormalDeliveryInSameScene()
        {
            Progress.ResetAll();
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return Wait(() => Object.FindFirstObjectByType<TutorialDirector>().Step>0);
            var guide=Object.FindFirstObjectByType<TutorialDirector>();
            guide.skip.onClick.Invoke();
            yield return Wait(() => Object.FindFirstObjectByType<BoxOpener>());
            var crate=Object.FindFirstObjectByType<BoxOpener>();
            Assert.IsNotNull(crate);
            CollectionAssert.AreEqual(Catalog.Packages[0],crate.GetComponent<Openable>().contents);
            Assert.AreEqual(Scene,SceneManager.GetActiveScene().path);
            Assert.IsFalse(guide.tools.Locked);
            Assert.IsFalse(guide.intro.gameObject.activeSelf);
            Assert.IsTrue(Progress.TutorialDone);
            Progress.ResetAll();
        }

        IEnumerator Click(string shot)
        {
            yield return Wait(() => director.WaitingClick);
            yield return new WaitForSeconds(.5f);
            yield return Wait(() => director.spotlight.body.maxVisibleCharacters==int.MaxValue);
            Shot(shot);
            director.spotlight.OnPointerClick(null);
        }

        IEnumerator Snap(string name)
        {
            yield return new WaitForSeconds(.5f);
            if (director.spotlight.gameObject.activeSelf)
                yield return Wait(() => director.spotlight.body.maxVisibleCharacters==int.MaxValue);
            Shot(name);
        }

        static void Shot(string name) => PackagePlaythroughTests.Shot("tutorial_"+name);

        Item Find(string id)
        {
            var item=session.ItemsOnTable().FirstOrDefault(i => i.id==id && i.transform.parent==interactions.itemsRoot);
            Assert.IsNotNull(item,id+" is missing from the table");
            return item;
        }

        static IEnumerator Wait(System.Func<bool> done,float timeout=15f)
        {
            for (float t=0f;t<timeout && !done();t+=Time.deltaTime) yield return null;
        }
    }
}
#endif
