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
    // Menjalankan tutorial dari panel pengenalan, tur UI, sampai demo pisang, dengan aksi yang sama seperti pemain.
    // Screenshot tiap langkah disimpan di Logs/shots.
    public class TutorialTests
    {
        const string Scene="Assets/Scenes/Tutorial.unity";

        TutorialDirector director;
        GameSession session;
        ToolController tools;
        Interactions interactions;

        [UnityTest,Timeout(400000)]
        public IEnumerator TutorialRunsFromStartToFinish()
        {
            Progress.ResetAll();
            Progress.WarningSeen=true;
            yield return EditorSceneManager.LoadSceneAsyncInPlayMode(Scene,new LoadSceneParameters(LoadSceneMode.Single));
            yield return new WaitForSeconds(.6f);
            director=Object.FindFirstObjectByType<TutorialDirector>();
            session=director.session;
            tools=director.tools;
            interactions=director.interactions;

            // 1. Panel pengenalan.
            for (int page=1;page<=3;page++)
            {
                yield return Wait(() => director.Step>=page);
                if (page==2)
                {
                    Assert.Less(director.introBody.maxVisibleCharacters,int.MaxValue,"Narasi harus mulai dengan efek ketik");
                    director.introNext.onClick.Invoke();
                    yield return null;
                    Assert.AreEqual(page,director.Step,"Klik saat mengetik menampilkan kalimat penuh di halaman yang sama");
                    Assert.AreEqual(int.MaxValue,director.introBody.maxVisibleCharacters);
                }
                yield return new WaitForSeconds(.5f);
                yield return Wait(() => director.introBody.maxVisibleCharacters==int.MaxValue);
                Assert.AreEqual(TutorialDirector.Phase.Intro,director.Current);
                Shot($"a_intro_{page}");
                director.introNext.onClick.Invoke();
            }

            // 2. Tur UI: klik di mana saja untuk lanjut.
            int tour=0;
            yield return Wait(() => director.Current==TutorialDirector.Phase.Tour);
            while (director.Current==TutorialDirector.Phase.Tour)
            {
                yield return Wait(() => director.WaitingClick || director.Current!=TutorialDirector.Phase.Tour);
                if (director.Current!=TutorialDirector.Phase.Tour) break;
                yield return new WaitForSeconds(.5f);
                yield return Wait(() => director.spotlight.body.maxVisibleCharacters==int.MaxValue);
                Debug.Log($"[tutorial] tur {tour+1}: {director.Heading} t={Time.realtimeSinceStartup:F1}");
                Shot($"b_tour_{++tour:00}");
                int before=director.Step;
                director.spotlight.OnPointerClick(null);
                yield return Wait(() => director.Step>before || director.Current!=TutorialDirector.Phase.Tour);
            }
            Assert.GreaterOrEqual(tour,12,"Tur UI harus menyorot semua elemen");

            // 3. Demo pisang.
            yield return Click("c_demo_00");
            yield return Wait(() => Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).Any(t => t.GetComponent<BoxOpener>()));
            var box=Object.FindObjectsByType<TableItem>(FindObjectsSortMode.None).First(t => t.GetComponent<BoxOpener>());
            yield return Wait(() => !box.Busy);
            yield return Snap("c_demo_01_box");
            box.UseHand();

            yield return Wait(() => director.Heading=="Kupas pisang");
            yield return Snap("c_demo_02_peel");
            interactions.Hand(Find("pisang"),Vector3.zero);

            yield return Wait(() => director.Heading=="Ambil Blowtorch");
            yield return Snap("c_demo_03_torch_button");
            tools.ToggleTool(ToolType.Torch);

            yield return Wait(() => director.Heading=="Bakar kulitnya");
            yield return Snap("c_demo_04_burn");
            var peel=Find("kulit_pisang");
            for (int frame=0;frame<600 && peel && !interactions.Heat(peel,peel.Table.Bounds.center,1f/30f);frame++) yield return null;

            yield return Wait(() => director.Heading=="Kembali ke Tangan");
            yield return Snap("c_demo_05_release");
            tools.ReleaseTool();

            yield return Wait(() => director.Heading=="Panggil Blender");
            yield return Snap("c_demo_06_blender_button");
            tools.ToggleBlender();

            yield return Wait(() => director.Heading=="Haluskan arangnya");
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
            Assert.IsFalse(mask.Raycast(from,null),"Arang bisa diambil lewat sorotannya");
            Assert.IsFalse(mask.Raycast(to,null),$"Gelas blender punya sorotan sendiri pada {to} di viewport {camera.pixelRect}");
            Assert.IsTrue(mask.Raycast(between,null),"Ruang di antara kedua sorotan tetap redup dan menahan klik baru");
            tools.HandlePointer(from,true,true,false,false);
            var initial=charcoal.transform.position;
            tools.HandlePointer(between,false,true,false,true);
            Assert.AreNotEqual(initial,charcoal.transform.position,"Arang tetap mengikuti drag ketika pointer melewati area redup");
            tools.HandlePointer(to,false,true,false,false);
            tools.HandlePointer(to,false,false,true,false);
            Assert.AreEqual(charcoal.Table,contents.Item,"Arang dapat dilepas ke blender dari sorotan terpisah");
            yield return Wait(() => contents.CanTakeOut);
            tools.Blender.Toggle();

            yield return Wait(() => director.cards.Showing);
            yield return Snap("c_demo_08_card");
            director.cards.close.onClick.Invoke();

            yield return Wait(() => director.Heading=="Karbon ditemukan!");
            yield return Click("c_demo_09_found");

            yield return Wait(() => director.Finished);
            yield return new WaitForSeconds(1f);
            yield return Wait(() => director.finishBody.maxVisibleCharacters==int.MaxValue);
            Shot("d_finish");
            Assert.IsTrue(director.finish.gameObject.activeSelf,"Panel tutorial selesai harus muncul");
            Assert.IsTrue(Progress.TutorialDone);
            Assert.IsTrue(Progress.Has("C"),"Karbon dari demo masuk koleksi");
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
            Assert.IsNotNull(item,id+" tidak ada di meja");
            return item;
        }

        static IEnumerator Wait(System.Func<bool> done,float timeout=15f)
        {
            for (float t=0f;t<timeout && !done();t+=Time.deltaTime) yield return null;
        }
    }
}
#endif
