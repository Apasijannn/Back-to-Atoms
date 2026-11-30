using System.Collections.Generic;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace Urai.Tests
{
    public class LogicTests
    {
        LevelDef level;
        RecipeBook book;
        Reachability reach;

        [SetUp] public void Setup()
        {
            level=GameData.LoadLevel(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/level1.json"));
            book=new RecipeBook(level,GameData.LoadTrashRules(AssetDatabase.LoadAssetAtPath<TextAsset>("Assets/Data/trash_rules.json")));
            reach=new Reachability(level);
        }

        [Test] public void RecipeLookupIgnoresOrder()
        {
            Assert.AreEqual("air_garam",book.Find("garam","air").@out[0]);
            Assert.AreEqual("air_garam",book.Find("air","garam").@out[0]);
        }

        [Test] public void Scenario3_KnifeOnSaltDoesNothing()
        {
            var result=book.Resolve("garam","knife");
            Assert.IsFalse(result.consumeTarget);
            Assert.IsFalse(result.hasEffect);
            CollectionAssert.IsEmpty(result.outputs);
        }

        [Test] public void GameplaySceneHasDataAndPlaceholderLibrary()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity");
            var flow=Object.FindFirstObjectByType<LevelFlow>();
            Assert.IsNotNull(flow);
            Assert.IsNotNull(flow.level1Json);
            Assert.IsNotNull(flow.trashJson);
            Assert.IsNotNull(flow.table.visuals);
            Assert.GreaterOrEqual(flow.table.visuals.items.Length,level.items.Length);
            Assert.IsNotNull(flow.hud.discoveryText);
            Assert.IsNotNull(flow.boxes.boxPrefab);
        }

        [Test] public void GameplayPresentationUsesLowerCameraAndAnchoredHud()
        {
            EditorSceneManager.OpenScene("Assets/Scenes/Gameplay.unity");
            var camera=Object.FindFirstObjectByType<Camera>();
            Assert.IsTrue(camera.orthographic);
            Assert.That(camera.transform.eulerAngles.x,Is.InRange(36f,40f));
            Assert.That(camera.orthographicSize,Is.InRange(5f,5.2f));
            var canvas=Object.FindFirstObjectByType<Canvas>();
            Assert.AreEqual(1f,canvas.transform.Find("Panel status").GetComponent<RectTransform>().anchorMax.y);
            Assert.AreEqual(0f,canvas.transform.Find("Rak alat").GetComponent<RectTransform>().anchorMin.y);
            var item=AssetDatabase.LoadAssetAtPath<GameObject>("Assets/Prefabs/pisang.prefab").GetComponent<ItemView>();
            Assert.Greater(item.label.transform.localScale.x,.3f);
        }

        [Test] public void Scenario4_TorchOnBananaPeelMakesAsh()
        {
            var result=book.Resolve("kulit_pisang","torch");
            Assert.IsTrue(result.consumeTarget);
            CollectionAssert.AreEqual(new[]{"trash_abu"},result.outputs);
        }

        [Test] public void Scenario5_BananaAndSaltMakeDirtyMixture()
        {
            var result=book.Resolve("pisang","garam");
            Assert.IsTrue(result.consumeTarget && result.consumeOther);
            CollectionAssert.AreEqual(new[]{"trash_campuran"},result.outputs);
        }

        [Test] public void ElementTrackerRecordsOnlyTargets()
        {
            var tracker=new ElementTracker(level,false);
            Assert.IsFalse(tracker.Observe(new ItemDef { id="x",element="He" }));
            Assert.IsTrue(tracker.Observe(level.Item("serbuk_arang")));
            Assert.IsFalse(tracker.Observe(level.Item("serbuk_arang")));
            Assert.IsTrue(tracker.Has("C"));
            Assert.IsFalse(tracker.Has("He"));
            PlayerPrefs.DeleteKey("urai_found_1_C");
        }

        [Test] public void Scenario6_BurningBothBananasMakesCAndClUnreachable()
        {
            var stock=Initial();
            Apply(stock,"pisang","torch"); Apply(stock,"pisang","torch");
            var missing=reach.Unreachable(stock,new HashSet<string>());
            CollectionAssert.AreEquivalent(new[]{"C","Cl"},missing);
            Assert.AreEqual("gula",level.BoxFor("C").items[0].id);
            Assert.AreEqual("air_laut",level.BoxFor("Cl").items[0].id);
            Assert.AreEqual("daun",level.BoxFor("Cl").items[1].id);
        }

        [Test] public void Scenario1_AllBox1RoutesRemainReachableAndFindFiveElements()
        {
            var stock=Initial();
            var found=new HashSet<string>();
            string[] actions={
                "pisang knife","daging_pisang torch","arang_pisang blender",
                "es_batu torch","segelas_air battery","gelembung_banyak torch",
                "air torch","uap_air battery","gelembung_sedikit torch",
                "garam torch","garam_leleh battery","butiran_logam_lunak knife","irisan_logam air",
                "garam air","air_garam battery","gas_hijau_pucat pisang"
            };
            foreach(var action in actions)
            {
                var pair=action.Split(' ');
                Apply(stock,pair[0],pair[1]);
                foreach(var entry in stock)
                    if(entry.Value>0)
                    {
                        var item=level.Item(entry.Key);
                        if(item!=null && !string.IsNullOrEmpty(item.element)) found.Add(item.element);
                    }
                CollectionAssert.IsEmpty(reach.Unreachable(stock,found),"Buntu setelah: "+action);
            }
            CollectionAssert.AreEquivalent(level.targets,found);
        }

        Dictionary<string,int> Initial()
        {
            var stock=new Dictionary<string,int>();
            foreach(var entry in level.box1) stock[entry.id]=entry.count;
            return stock;
        }
        void Apply(Dictionary<string,int> stock,string a,string b)
        {
            Assert.Greater(stock.GetValueOrDefault(a),0,"Barang tidak ada: "+a);
            var result=book.Resolve(a,b);
            if(result.consumeTarget) stock[a]--;
            if(result.consumeOther)
            {
                Assert.Greater(stock.GetValueOrDefault(b),0,"Barang kedua tidak ada: "+b);
                stock[b]--;
            }
            if(result.outputs!=null)
                foreach(var output in result.outputs)
                    stock[output]=stock.GetValueOrDefault(output)+1;
        }
    }
}
