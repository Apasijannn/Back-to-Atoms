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

        [UnityTest] public IEnumerator Package1() => Solve(0);
        [UnityTest] public IEnumerator Package2() => Solve(1);
        [UnityTest] public IEnumerator Package3() => Solve(2);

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
            menu.choose.onClick.Invoke();
            yield return new WaitForSeconds(.6f);
            Shot("menu_packages");
            menu.packagesClose.onClick.Invoke();
            Progress.Add("C");
            Progress.Add("H");
            menu.collection.onClick.Invoke();
            yield return new WaitForSeconds(.6f);
            Shot("menu_collection");
            menu.collectionPanel.Close();
            menu.settings.onClick.Invoke();
            yield return new WaitForSeconds(.6f);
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

            menu.choose.onClick.Invoke();
            yield return new WaitForSeconds(.35f);
            Assert.IsTrue(menu.packagesOverlay.gameObject.activeSelf);
            Assert.AreEqual(3,menu.packages.Length);
            foreach (var package in menu.packages)
            {
                var illustration=package.play.transform.parent.Find("icon_box").GetComponent<UnityEngine.UI.Image>();
                Assert.IsNotNull(illustration.sprite);
                Assert.IsTrue(package.play.interactable);
            }
            Shot("restyled_menu_shipments");
            menu.packagesClose.onClick.Invoke();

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
        public IEnumerator WorldClipboardOpensPeriodicTable()
        {
            int previousPackage=Progress.SelectedPackage;
            bool added=Progress.Found.Add("Mg");
            try
            {
                Progress.SelectedPackage=1;
                yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
                yield return null;
                var session=Object.FindFirstObjectByType<GameSession>();
                var tools=session.tools;
                var board=tools.periodicBoard;
                var panel=session.hud.periodic;
                Assert.IsTrue(board && panel);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf);
                Assert.AreEqual(18,panel.tiles.Length);
                Assert.IsNotNull(panel.card.Find("Orthographic clipboard").GetComponent<UnityEngine.UI.RawImage>().texture);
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
                tools.HandlePointer(point,false,false,true,false);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf,"A single click must not open the clipboard.");
                tools.HandlePointer(point,true,true,false,false);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf,"The second press should still allow a drag.");
                tools.HandlePointer(point,false,false,true,false);
                Assert.IsTrue(panel.overlay.gameObject.activeSelf,"A double click should open the clipboard.");
                Assert.IsTrue(tools.Locked);
                var magnesium=panel.tiles.Single(t => t.Info.symbol=="Mg");
                Assert.AreEqual(Elements.Get("Mg").color,magnesium.background.color);
                magnesium.button.onClick.Invoke();
                Assert.IsTrue(session.cards.Showing);
                session.cards.close.onClick.Invoke();
                Assert.IsTrue(tools.Locked,"Closing an element card should return to the open clipboard.");
                panel.Close();
                Assert.IsFalse(tools.Locked);
                Assert.IsFalse(panel.overlay.gameObject.activeSelf);
            }
            finally
            {
                Progress.SelectedPackage=previousPackage;
                if (added) Progress.Found.Remove("Mg");
            }
        }

        [UnityTest]
        public IEnumerator MatchboxStripsLandFlat()
        {
            int previousPackage=Progress.SelectedPackage;
            Progress.SelectedPackage=1;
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
            finally { Progress.SelectedPackage=previousPackage; }
        }

        [UnityTest]
        public IEnumerator EggKnifeStopsAtTwoHalves()
        {
            int previousPackage=Progress.SelectedPackage;
            Progress.SelectedPackage=1;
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
            finally { Progress.SelectedPackage=previousPackage; }
        }

        [UnityTest]
        public IEnumerator BananaSlicesKeepItemIdentity()
        {
            int previousPackage=Progress.SelectedPackage;
            Progress.SelectedPackage=1;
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
            finally { Progress.SelectedPackage=previousPackage; }
        }

        static void CutWithKnife(Interactions interactions,Item item)
        {
            var point=item.Table.Bounds.center;
            interactions.Knife(item,Catalog.Rule(item.Def,ToolType.Knife),point.x,point);
        }

        IEnumerator Solve(int package)
        {
            Progress.ResetAll();
            Progress.WarningSeen=true;
            Progress.TutorialDone=true;
            Progress.SelectedPackage=package;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(GameScene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(1.5f);
            var session=Object.FindFirstObjectByType<GameSession>();
            var interactions=Interactions.Instance;
            var tools=session.tools;
            Assert.AreEqual(package,session.Package);
            Shot($"p{package+1}_00_box");
            cardShots=0;

            // Open the delivery with the Hand.
            var box=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).First(t => t.GetComponent<BoxOpener>());
            box.UseHand();
            yield return new WaitForSeconds(3.2f);
            Shot($"p{package+1}_01_opened");
            Assert.AreEqual(Catalog.Packages[package].Length,session.ItemsOnTable().Count,"All items should come out of the box");

            var targets=Elements.OfPackage(package).Select(e => e.symbol).ToList();
            int step=0;
            for (;step<90 && targets.Any(t => !session.IsFound(t));step++)
            {
                CloseCards(session);
                var (item,tool,outcome)=Choose(session,targets);
                if (!item)
                {
                    // Menunggu kiriman ulang atau transisi yang belum selesai.
                    yield return new WaitForSeconds(1.5f);
                    continue;
                }
                var point=item.Table.Bounds.center+Vector3.up*.2f;
                Debug.Log($"[robot] p{package+1} step {step}: {item.id} + {tool} -> {outcome.change} | meja: {string.Join(",",session.ItemsOnTable().Select(i => i.id))}");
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
                            if (frame==30 && step<12) Shot($"p{package+1}_heat_{item.id}");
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
                        if (step<14) Shot($"p{package+1}_blend_{item.id}");
                        yield return WaitFor(() => contents.IsEmpty,8f);
                        break;
                }
                yield return new WaitForSeconds(1.3f);
                if (step%3==0) Shot($"p{package+1}_step{step:00}");
            }
            Shot($"p{package+1}_end");
            var missing=targets.Where(t => !session.IsFound(t)).ToList();
            Assert.IsEmpty(missing,$"Undiscovered elements after {step} moves: {string.Join(",",missing)}");
            yield return new WaitForSeconds(2.5f);
            CloseCards(session);
            yield return new WaitForSeconds(1.5f);
            Shot($"p{package+1}_complete");
            Assert.IsTrue(session.complete.overlay.gameObject.activeSelf,"The shipment completion panel should appear");
        }

        static int cardShots;

        static void CloseCards(GameSession session)
        {
            for (int i=0;i<10 && session.cards.Showing;i++)
            {
                // Nomor urut, bukan nomor frame, supaya gambar lama ditimpa dan tidak menumpuk tiap tes.
                if (i==0) Shot($"card_{session.Package+1}_{++cardShots:00}");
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
