#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Framework;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;

namespace Urai.Tests
{
    // An automated player opens the delivery and uses tools to reach undiscovered elements
    // through the same game logic as player input. Screenshots are saved in Logs/shots.
    public class PackagePlaythroughTests
    {
        const string GameScene="Assets/Scenes/Gameplay.unity";
        const string MenuScene="Assets/Scenes/MainMenu.unity";
        static readonly ToolType[] Order={ ToolType.Battery,ToolType.Hand,ToolType.Knife,ToolType.Blender,ToolType.Torch };

        [UnityTest,Timeout(650000)] public IEnumerator DiscoverAllElements() => Solve();

        [UnityTest]
        public IEnumerator MainMenuOpens()
        {
            Progress.ResetAll();
            Progress.WarningSeen=false;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(MenuScene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(1.2f);
            Shot("menu_warning");
            var menu=Object.FindFirstObjectByType<MainMenuController>();
            menu.warningOk.onClick.Invoke();
            yield return new WaitForSeconds(.6f);
            Shot("menu_main");
            Progress.Add("C");
            Progress.Add("H");
            menu.collection.onClick.Invoke();
            yield return new WaitForSeconds(.6f);
            Assert.IsTrue(menu.collectionPanel.overlay.gameObject.activeSelf);
            Shot("menu_collection");
            menu.collectionPanel.Close();
            menu.settings.onClick.Invoke();
            yield return new WaitForSeconds(.6f);
            Assert.IsTrue(menu.settingsPanel.overlay.gameObject.activeSelf);
            Shot("menu_settings");
            Progress.ResetAll();
        }

        [UnityTest]
        public IEnumerator RestyledMainMenuOpens()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(MenuScene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(.7f);
            var menu=Object.FindFirstObjectByType<MainMenuController>();
            Assert.IsInstanceOf<UnityEngine.UI.Image>(menu.play.targetGraphic);
            Assert.IsNotNull(menu.warningCard.Find("Olive header"));
            Assert.IsNotNull(menu.warningCard.Find("icon_blender"));
            menu.warning.gameObject.SetActive(false);
            Shot("restyled_menu_main");

            Assert.IsNull(menu.mainPanel.Find("Judul dan navigasi/Pilih kiriman"));

            menu.settings.onClick.Invoke();
            yield return new WaitForSeconds(.35f);
            Assert.IsTrue(menu.settingsPanel.overlay.gameObject.activeSelf);
            Assert.AreEqual($"{Mathf.RoundToInt(Sfx.MusicVolume*100f)}%",menu.settingsPanel.musicPercent.text);
            Assert.AreEqual($"{Mathf.RoundToInt(Sfx.EffectVolume*100f)}%",menu.settingsPanel.effectsPercent.text);
            Shot("restyled_menu_settings");
            menu.settingsPanel.Close();
            Assert.IsFalse(menu.settingsPanel.overlay.gameObject.activeSelf);
        }

        [UnityTest]
        public IEnumerator ElementCardsOmitNotes()
        {
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(MenuScene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return null;
            var menu=Object.FindFirstObjectByType<MainMenuController>();
            var popup=menu.collectionPanel.cardPopup;
            var hydrogen=Elements.Get("H");
            popup.Show(hydrogen);
            Assert.IsTrue(popup.Showing);
            Assert.AreEqual("Hydrogen",popup.elementName.text);
            Assert.AreEqual(hydrogen.found,popup.found.text);
            Assert.IsNull(popup.card.Find("Catatan"));
            Assert.IsFalse(popup.card.GetComponentsInChildren<TMPro.TMP_Text>(true).Any(label => label.text.StartsWith("Note:")));
        }

        [UnityTest]
        public IEnumerator PeriodicBoardIsSolidForToolsAndBlender()
        {
            bool tutorialDone=Progress.TutorialDone;
            try
            {
                Progress.TutorialDone=true;
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
                var tools=Object.FindFirstObjectByType<GameSession>().tools;
                var board=tools.periodicBoard;
                var camera=tools.gameCamera;
                bool Overlaps(Bounds a,Bounds b) => a.min.x<b.max.x && a.max.x>b.min.x && a.min.z<b.max.z && a.max.z>b.min.z;

                // The board is dragged straight through the blender and stops at its side.
                tools.ShowBlender();
                yield return null;
                Physics.SyncTransforms();
                Assert.IsTrue(TableTool.Footprint(tools.Blender.transform,out var blender));
                Assert.IsFalse(Overlaps(board.bounds,blender));
                var start=(Vector2)camera.WorldToScreenPoint(board.bounds.center);
                var end=(Vector2)camera.WorldToScreenPoint(blender.center);
                tools.HandlePointer(start,true,true,false,false);
                for (int i=1;i<=30;i++)
                {
                    tools.HandlePointer(Vector2.Lerp(start,end,i/30f),false,true,false,false);
                    Physics.SyncTransforms();
                    Assert.IsFalse(Overlaps(board.bounds,blender),$"The board slid under the blender at step {i}.");
                }
                tools.HandlePointer(end,false,false,true,false);

                // A knife put down on the board lands beside it.
                var knife=tools.ShowTool(ToolType.Knife);
                yield return null;
                Physics.SyncTransforms();
                tools.HandlePointer(camera.WorldToScreenPoint(board.bounds.center),false,false,false,false);
                tools.ReleaseTool();
                yield return new WaitForSeconds(.6f);
                Physics.SyncTransforms();
                Assert.IsTrue(TableTool.Footprint(knife.transform,out var blade));
                Assert.IsFalse(Overlaps(board.bounds,blade),"A knife dropped on the board must land beside it.");

                // A knife that already lies partly on the board cannot let the board slide further under it.
                float Area(Bounds a,Bounds b) => Mathf.Max(0f,Mathf.Min(a.max.x,b.max.x)-Mathf.Max(a.min.x,b.min.x))*Mathf.Max(0f,Mathf.Min(a.max.z,b.max.z)-Mathf.Max(a.min.z,b.min.z));
                knife.SetRest(new Vector3(board.bounds.max.x+.3f,knife.RestPosition.y,board.bounds.center.z));
                yield return null;
                Physics.SyncTransforms();
                TableTool.Footprint(knife.transform,out blade);
                float covered=Area(board.bounds,blade);
                Assert.Greater(covered,0f);
                start=camera.WorldToScreenPoint(board.bounds.center);
                end=camera.WorldToScreenPoint(blade.center+(blade.center-board.bounds.center));
                tools.HandlePointer(start,true,true,false,false);
                for (int i=1;i<=30;i++)
                {
                    tools.HandlePointer(Vector2.Lerp(start,end,i/30f),false,true,false,false);
                    Physics.SyncTransforms();
                    Assert.LessOrEqual(Area(board.bounds,blade),covered+1e-4f,$"The board slid further under the knife at step {i}.");
                }
                tools.HandlePointer(end,false,false,true,false);
            }
            finally
            {
                Progress.TutorialDone=tutorialDone;
            }
        }

        [UnityTest]
        public IEnumerator WorldClipboardOpensPeriodicTable()
        {
            bool tutorialDone=Progress.TutorialDone;
            bool added=Progress.Found.Add("Mg");
            try
            {
                Progress.TutorialDone=true;
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
                var session=Object.FindFirstObjectByType<GameSession>();
                var tools=session.tools;
                var board=tools.periodicBoard;
                var panel=session.hud.periodic;
                Assert.IsTrue(board && panel);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf);
                Assert.AreEqual(18,panel.tiles.Length);
                Assert.IsNotNull(panel.card.Find("Panel").GetComponent<UnityEngine.UI.Image>().sprite,"The board uses panel_bg.png.");
                Assert.IsNull(panel.close,"The board has no close button. A click outside it closes the panel.");
                Assert.IsTrue(panel.tiles.All(t => t.background.sprite && t.background.sprite.name=="cell"));
                Assert.Less(board.bounds.size.y,.2f,"The physical clipboard must lie flat on the workbench.");

                Physics.SyncTransforms();
                var point=tools.gameCamera.WorldToScreenPoint(board.bounds.center);
                Assert.IsTrue(point.z>0f && tools.gameCamera.pixelRect.Contains(point),$"Clipboard {point} must be inside {tools.gameCamera.pixelRect}.");
                tools.HandlePointer(point,true,true,false,true);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf,"A click on a HUD control should not open the clipboard.");
                var initialPosition=board.transform.position;
                tools.HandlePointer(point,true,true,false,false);
                var end=(Vector2)point+new Vector2(-70f,30f);
                tools.HandlePointer(end,false,true,false,false);
                tools.HandlePointer(end,false,false,true,false);
                Assert.Greater(Vector3.Distance(initialPosition,board.transform.position),.1f,"A left drag should move the board.");
                Assert.IsFalse(panel.overlay.gameObject.activeSelf,"Dragging must not open the clipboard.");
                Physics.SyncTransforms();
                point=tools.gameCamera.WorldToScreenPoint(board.bounds.center);
                tools.HandlePointer(point,true,true,false,false);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf,"Pressing should still allow a drag.");
                tools.HandlePointer(point,false,false,true,false);
                Assert.IsTrue(panel.overlay.gameObject.activeSelf,"A single click should open the clipboard.");
                Assert.IsTrue(tools.Locked);
                var magnesium=panel.tiles.Single(t => t.Info.symbol=="Mg");
                Assert.AreEqual(Elements.Get("Mg").color,magnesium.background.color);
                magnesium.button.onClick.Invoke();
                Assert.IsTrue(session.cards.Showing);
                session.cards.close.onClick.Invoke();
                Assert.IsTrue(tools.Locked,"Closing an element card should return to the open clipboard.");
                yield return new WaitForSeconds(.4f);
                var events=UnityEngine.EventSystems.EventSystem.current;
                UnityEngine.EventSystems.PointerEventData ClickAt(Vector2 at)
                {
                    var data=new UnityEngine.EventSystems.PointerEventData(events) { position=at };
                    var hits=new List<UnityEngine.EventSystems.RaycastResult>();
                    events.RaycastAll(data,hits);
                    data.pointerPressRaycast=hits.FirstOrDefault();
                    UnityEngine.EventSystems.ExecuteEvents.ExecuteHierarchy(data.pointerPressRaycast.gameObject,data,UnityEngine.EventSystems.ExecuteEvents.pointerClickHandler);
                    return data;
                }
                var onBoard=ClickAt(RectTransformUtility.WorldToScreenPoint(null,panel.card.TransformPoint(new Vector3(-400f,-200f))));
                Assert.AreEqual("Panel",onBoard.pointerPressRaycast.gameObject.name);
                Assert.IsTrue(panel.overlay.gameObject.activeSelf,"A click on the board must keep the panel open.");
                var outside=ClickAt(new Vector2(8f,8f));
                Assert.AreEqual(panel.gameObject,outside.pointerPressRaycast.gameObject);
                Assert.IsFalse(tools.Locked);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf);
            }
            finally
            {
                Progress.TutorialDone=tutorialDone;
                if (added) Progress.Found.Remove("Mg");
            }
        }

        [UnityTest]
        public IEnumerator MatchboxStripsLandFlat()
        {
            bool tutorialDone=Progress.TutorialDone;
            Progress.TutorialDone=true;
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
                var interactions=Interactions.Instance;
                var sleeve=interactions.Spawn("bungkus_korek",new Vector3(-1.5f,0f,-1.5f));
                interactions.Knife(sleeve,Catalog.Rule(sleeve.Def,ToolType.Knife),sleeve.transform.position.x,sleeve.transform.position);
                var strips=interactions.itemsRoot.GetComponentsInChildren<Item>().Single(i => i.id=="kertas_gosok");
                yield return new WaitForSeconds(.75f);
                Assert.IsFalse(strips.Table.Busy);
                var bounds=strips.Table.Bounds;
                Assert.Less(bounds.size.y,.02f,"The wide faces of both strips should lie flat.");
                var mat=GameObject.Find("Alas potong").GetComponent<Renderer>();
                Assert.AreEqual(mat.bounds.max.y,bounds.min.y,.006f,"The strips should sit on top of the cutting mat.");
                Assert.Less(bounds.size.z,.51f,"The strips should land close together.");
                if (SystemInfo.graphicsDeviceType!=UnityEngine.Rendering.GraphicsDeviceType.Null) Shot("p2_striker_strips_flat");
            }
            finally { Progress.TutorialDone=tutorialDone; }
        }

        [UnityTest]
        public IEnumerator EggKnifeStopsAtTwoHalves()
        {
            bool tutorialDone=Progress.TutorialDone;
            Progress.TutorialDone=true;
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
                var interactions=Interactions.Instance;
                var egg=interactions.Spawn("telur_kupas",new Vector3(-1.5f,0f,-1.5f));
                CutWithKnife(interactions,egg);
                yield return new WaitForSeconds(.4f);
                var halves=interactions.itemsRoot.GetComponentsInChildren<Item>().Single(item => item.id=="telur_belah");
                Assert.AreSame(halves,halves.Table.Item);
                Assert.AreEqual("Halved egg",halves.Table.Item.Def.name);
                Assert.AreEqual(2,halves.transform.GetComponentsInChildren<Transform>().Count(part => part.name.StartsWith("Belahan ")));

                CutWithKnife(interactions,halves);
                Assert.AreEqual("This egg is already cut into halves.",Object.FindFirstObjectByType<ToolController>().status.text);
                yield return new WaitForSeconds(.4f);
                Assert.IsTrue(halves && !halves.Leaving,"A second knife hit must leave the two halves intact.");
                interactions.Hand(halves,halves.transform.position);
                yield return new WaitForSeconds(.9f);
                var parts=interactions.itemsRoot.GetComponentsInChildren<Item>();
                foreach (var id in new[] {"putih_telur","kuning_telur"})
                {
                    var pair=parts.Where(part => part.id==id).ToArray();
                    Assert.AreEqual(2,pair.Length,id);
                    foreach (var part in pair)
                    {
                        Assert.AreSame(part,part.Table.Item);
                        CutWithKnife(interactions,part);
                        Assert.IsFalse(part.Leaving,"Separated egg parts must not split again.");
                        StringAssert.Contains("can't be cut any further",Object.FindFirstObjectByType<ToolController>().status.text);
                    }
                }
            }
            finally { Progress.TutorialDone=tutorialDone; }
        }

        [UnityTest]
        public IEnumerator BananaSlicesKeepItemIdentity()
        {
            bool tutorialDone=Progress.TutorialDone;
            Progress.TutorialDone=true;
            try
            {
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
                var interactions=Interactions.Instance;
                foreach (var id in new[] {"daging_pisang","kulit_pisang"})
                {
                    var original=interactions.Spawn(id,new Vector3(-2f,0f,-2f));
                    CutWithKnife(interactions,original);
                    yield return new WaitForSeconds(.4f);
                    var pieces=interactions.itemsRoot.GetComponentsInChildren<Item>().Where(piece => piece.id==id).ToArray();
                    Assert.AreEqual(2,pieces.Length,id);
                    foreach (var piece in pieces)
                    {
                        Assert.AreSame(piece,piece.Table.Item,"Runtime slices must be recognized by table tools.");
                        Assert.AreEqual(Catalog.Get(id).name,piece.Table.Item.Def.name);
                        Assert.AreEqual(1,piece.GetComponent<Cuttable>().cutsLeft);
                    }
                }
            }
            finally { Progress.TutorialDone=tutorialDone; }
        }

        static void CutWithKnife(Interactions interactions,Item item)
        {
            var point=item.Table.Bounds.center;
            interactions.Knife(item,Catalog.Rule(item.Def,ToolType.Knife),point.x,point);
        }

        [UnityTest]
        public IEnumerator IdleHintAndNextCrate()
        {
            Progress.ResetAll();
            Progress.TutorialDone=true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
            var session=Object.FindFirstObjectByType<GameSession>();
            var tools=session.tools;
            int hints=0;
            session.HintShown+=() => hints++;
            yield return WaitFor(() => Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None)
                .Any(box => box.Opener && !box.Busy && box.CanOpen),5f);
            var first=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Single(box => box.Opener);
            Assert.AreEqual(3,first.GetComponent<Openable>().contents.Length);
            session.TickIdle(40f,true);
            Assert.AreEqual(0,hints,"No hint until the player interacts.");
            first.UseHand();
            yield return WaitFor(() => !first,7f);
            Assert.IsFalse(first);
            session.TickIdle(30f,false);
            session.TickIdle(19f,true);
            Assert.AreEqual(0,hints);
            tools.Locked=true;
            session.TickIdle(20f,true);
            tools.Locked=false;
            session.TickIdle(1f,true);
            Assert.AreEqual(1,hints);
            Assert.AreEqual(1,session.ShipmentNumber,"A valid route should produce a hint instead of a new crate.");

            // Nothing on the table can reveal a new element. After the full wait the next crate brings three new supplies,
            // and the leftovers are cleared instead of being packed back into the crate.
            foreach (var item in session.ItemsOnTable()) item.Remove();
            var leftovers=new[]
            {
                session.interactions.Spawn("batang_korek",new Vector3(-2f,0f,0f)),
                session.interactions.Spawn("batang_korek",new Vector3(0f,0f,0f)),
                session.interactions.Spawn("batang_korek",new Vector3(2f,0f,0f)),
            };
            yield return null;
            session.TickIdle(19f,true);
            Assert.AreEqual(1,session.ShipmentNumber,"An exhausted workbench still gets the full wait.");
            session.TickIdle(1f,true);
            Assert.AreEqual(2,session.ShipmentNumber,"The next crate arrives at the idle threshold.");
            foreach (var leftover in leftovers) Assert.IsTrue(!leftover || leftover.Leaving,"Leftovers that cannot reveal anything are cleared.");
            var next=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Single(box => box.Opener);
            Assert.AreEqual(3,next.GetComponent<Openable>().contents.Length,"The next crate always brings three new supplies.");
            yield return WaitFor(() => !next.Busy && next.CanOpen,5f);
            next.UseHand();
            yield return WaitFor(() => !next,7f);
            Assert.AreEqual(3,session.ItemsOnTable().Count);
            Progress.ResetAll();
        }

        [UnityTest]
        public IEnumerator CrateArrivesAfterTheLastReachableDiscovery()
        {
            Progress.ResetAll();
            Progress.TutorialDone=true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
            var session=Object.FindFirstObjectByType<GameSession>();
            yield return WaitFor(() => Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None)
                .Any(box => box.Opener && !box.Busy && box.CanOpen),5f);
            var first=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Single(box => box.Opener);
            first.UseHand();
            yield return WaitFor(() => !first,7f);
            foreach (var item in session.ItemsOnTable()) item.Remove();
            yield return null;
            // Charcoal powder reveals carbon and nothing else, so nothing on the table can reveal a new element afterwards.
            session.interactions.Spawn("serbuk_arang",new Vector3(0f,0f,-1f));
            yield return WaitFor(() => session.IsFound("C"),3f);
            yield return WaitFor(() => session.ItemsOnTable().All(item => !item.Table.Busy),3f);
            session.TickIdle(0f,false);
            Assert.AreEqual(1,session.ShipmentNumber,"The crate waits until the discovery card is closed.");
            CloseCards(session);
            session.TickIdle(0f,false);
            Assert.AreEqual(2,session.ShipmentNumber,"The next crate arrives right after the last reachable discovery.");
            var next=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Single(box => box.Opener);
            Assert.AreEqual(3,next.GetComponent<Openable>().contents.Length);
            Progress.ResetAll();
        }

        [UnityTest]
        public IEnumerator SavedDiscoveriesDoNotCompleteNewShipmentOnClick()
        {
            Progress.ResetAll();
            Progress.TutorialDone=true;
            foreach (var symbol in Catalog.Packages[0].SelectMany(Catalog.Reach).Distinct())
                Progress.Add(symbol);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
            var session=Object.FindFirstObjectByType<GameSession>();
            yield return WaitFor(() => Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None)
                .Any(box => box.Opener && !box.Busy && box.CanOpen),5f);
            var first=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Single(box => box.Opener);
            first.UseHand();
            yield return WaitFor(() => !first,7f);
            var salt=session.ItemsOnTable().Single(item => item.id=="garam");
            session.interactions.Hand(salt,salt.Table.Bounds.center);
            session.TickIdle(0f,false);
            Assert.AreEqual(1,session.ShipmentNumber);
            Assert.IsFalse(salt.Leaving);
            session.TickIdle(19f,true);
            Assert.AreEqual(1,session.ShipmentNumber);
            session.TickIdle(1f,true);
            Assert.AreEqual(2,session.ShipmentNumber);
            Progress.ResetAll();
        }

        [UnityTest]
        public IEnumerator CompletedShipmentDispatchesWithoutIdle()
        {
            Progress.ResetAll();
            Progress.TutorialDone=true;
            const string lastElement="C";
            foreach (var symbol in Catalog.Packages[0].SelectMany(Catalog.Reach).Distinct())
                if (symbol!=lastElement) Progress.Add(symbol);
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
            var session=Object.FindFirstObjectByType<GameSession>();
            yield return WaitFor(() => Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None)
                .Any(box => box.Opener && !box.Busy && box.CanOpen),5f);
            var first=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Single(box => box.Opener);
            first.UseHand();
            yield return WaitFor(() => !first,7f);
            session.TickIdle(0f,false);
            Assert.AreEqual(1,session.ShipmentNumber);

            var product=Catalog.All.First(def => def.element==lastElement);
            var item=session.interactions.Spawn(product.id,new Vector3(-2f,0f,0f));
            item.Announce();
            Assert.IsTrue(session.IsFound(lastElement));
            Assert.AreEqual(1,session.ShipmentNumber,"Wait for the discovery card.");
            session.cards.close.onClick.Invoke();
            session.TickIdle(0f,false);
            Assert.AreEqual(2,session.ShipmentNumber,"Dispatch immediately without pointer activity.");
            Progress.ResetAll();
        }

        IEnumerator Solve()
        {
            Progress.ResetAll();
            Progress.WarningSeen=true;
            Progress.TutorialDone=true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(1.5f);
            var session=Object.FindFirstObjectByType<GameSession>();
            var interactions=Interactions.Instance;
            var tools=session.tools;
            Assert.AreEqual(1,session.ShipmentNumber);
            Shot($"campaign_00_box");
            cardShots=0;

            // Open the delivery with the Hand.
            var box=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).First(t => t.GetComponent<BoxOpener>());
            box.UseHand();
            yield return new WaitForSeconds(3.2f);
            Shot($"campaign_01_opened");
            Assert.AreEqual(Catalog.Packages[0].Length,session.ItemsOnTable().Count,"All items should come out of the box");

            var targets=Elements.All.Select(e => e.symbol).ToList();
            int step=0;
            for (;step<150 && targets.Any(t => !session.IsFound(t));step++)
            {
                CloseCards(session);
                var (item,tool,outcome)=Choose(session,targets);
                if (!item)
                {
                    var next=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None)
                        .FirstOrDefault(table => table.Opener && !table.Busy && table.CanOpen);
                    if (next) next.UseHand();
                    else session.TickIdle(GameSession.HintDelay,true);
                    yield return new WaitForSeconds(1.5f);
                    continue;
                }
                var point=item.Table.Bounds.center+Vector3.up*.2f;
                Debug.Log($"[robot] wave {session.ShipmentNumber} step {step}: {item.id} + {tool} -> {outcome.change} | meja: {string.Join(",",session.ItemsOnTable().Select(i => i.id))}");
                switch (tool)
                {
                    case ToolType.Hand:
                        interactions.Hand(item,point);
                        break;
                    case ToolType.Knife:
                        interactions.Knife(item,outcome,item.Table.Bounds.center.x,point);
                        break;
                    case ToolType.Torch:
                        for (int frame=0;frame<400 && item && !interactions.Heat(item,point,Mathf.Max(Time.deltaTime,1f/30f));frame++)
                        {
                            if (frame==30 && step<12) Shot($"campaign_heat_{item.id}");
                            yield return null;
                        }
                        break;
                    case ToolType.Battery:
                        var rig=tools.ShowTool(ToolType.Battery).Battery;
                        yield return new WaitForSeconds(.3f);
                        yield return interactions.StartCoroutine(interactions.Zap(item,rig));
                        break;
                    case ToolType.Blender:
                        if (!tools.Blender) tools.ShowBlender();
                        yield return new WaitForSeconds(.3f);
                        var contents=tools.Blender.Contents;
                        Assert.IsNull(contents.RejectReason(item.Table),item.id+" was rejected by the blender");
                        contents.Insert(item.Table);
                        yield return WaitFor(() => contents.CanTakeOut,6f);
                        tools.Blender.Toggle();
                        yield return new WaitForSeconds(.9f);
                        if (step<14) Shot($"campaign_blend_{item.id}");
                        yield return WaitFor(() => contents.IsEmpty,8f);
                        break;
                }
                yield return new WaitForSeconds(1.3f);
                if (step%3==0) Shot($"campaign_step{step:00}");
            }
            Shot($"campaign_end");
            var missing=targets.Where(t => !session.IsFound(t)).ToList();
            Assert.IsEmpty(missing,$"Undiscovered elements after {step} moves: {string.Join(",",missing)}");
            yield return new WaitForSeconds(2.5f);
            CloseCards(session);
            yield return new WaitForSeconds(1.5f);
            Shot($"campaign_complete");
            Assert.IsTrue(session.complete.overlay.gameObject.activeSelf,"The shipment completion panel should appear");
        }

        static int cardShots;

        static void CloseCards(GameSession session)
        {
            for (int i=0;i<10 && session.cards.Showing;i++)
            {
                // Nomor urut, bukan nomor frame, supaya gambar lama ditimpa dan tidak menumpuk tiap tes.
                if (i==0) Shot($"card_{session.ShipmentNumber}_{++cardShots:00}");
                session.cards.close.onClick.Invoke();
            }
        }

        // Choose the item and tool that can reach the most undiscovered elements.
        static (Item,ToolType,Outcome) Choose(GameSession session,List<string> targets)
        {
            var open=targets.Where(t => !session.IsFound(t)).ToHashSet();
            Item best=null;
            ToolType bestTool=ToolType.Hand;
            Outcome bestOutcome=null;
            int bestScore=0;
            foreach (var item in session.ItemsOnTable())
            {
                var def=item.Def;
                if (def==null || def.fleeting || item.Table.Busy || item.transform.parent!=session.interactions.itemsRoot) continue;
                foreach (var tool in Order)
                {
                    var rule=Catalog.Rule(def,tool);
                    if (!rule.Transforms) continue;
                    var reach=new HashSet<string>();
                    foreach (var product in rule.Products()) reach.UnionWith(Catalog.Reach(product));
                    int score=reach.Count(open.Contains);
                    if (score<=bestScore) continue;
                    bestScore=score;
                    best=item;
                    bestTool=tool;
                    bestOutcome=rule;
                }
            }
            return (best,bestTool,bestOutcome);
        }

        static IEnumerator WaitFor(System.Func<bool> condition,float timeout)
        {
            for (float t=0f;t<timeout && !condition();t+=Time.deltaTime) yield return null;
        }

        // UI overlay dipindah ke kamera sebentar supaya ikut terekam.
        public static void Shot(string name)
        {
            var camera=Camera.main;
            if (!camera) return;
            Directory.CreateDirectory("Logs/shots");
            var canvases=Object.FindObjectsByType<Canvas>(FindObjectsSortMode.None).Where(c => c.isRootCanvas && c.renderMode==RenderMode.ScreenSpaceOverlay).ToList();
            foreach (var canvas in canvases)
            {
                canvas.renderMode=RenderMode.ScreenSpaceCamera;
                canvas.worldCamera=camera;
                canvas.planeDistance=1f;
            }
            var target=new RenderTexture(1600,900,24,RenderTextureFormat.ARGB32) { antiAliasing=4 };
            var previous=camera.targetTexture;
            camera.targetTexture=target;
            var tutorial=Object.FindFirstObjectByType<TutorialDirector>();
            if (tutorial && tutorial.isActiveAndEnabled) tutorial.RefreshCamera();
            Canvas.ForceUpdateCanvases();
            // Sorotan tutorial dihitung ulang untuk ukuran gambar ini.
            foreach (var spot in Object.FindObjectsByType<SpotlightOverlay>(FindObjectsSortMode.None)) spot.Refresh();
            Canvas.ForceUpdateCanvases();
            camera.Render();
            RenderTexture.active=target;
            var texture=new Texture2D(1600,900,TextureFormat.RGB24,false);
            texture.ReadPixels(new Rect(0,0,1600,900),0,0);
            texture.Apply();
            RenderTexture.active=null;
            camera.targetTexture=previous;
            if (tutorial && tutorial.isActiveAndEnabled) tutorial.RefreshCamera();
            File.WriteAllBytes($"Logs/shots/{name}.png",texture.EncodeToPNG());
            Object.Destroy(texture);
            target.Release();
            foreach (var canvas in canvases) canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        }
    }
}
#endif
