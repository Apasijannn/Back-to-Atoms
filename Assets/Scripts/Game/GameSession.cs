using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

// Alur satu package (DESIGN_SYSTEM 2.2 dan 2.3): kardus datang, unsur ditemukan, barang dikirim ulang kalau buntu.
public class GameSession : MonoBehaviour
{
    public ItemLibrary library;
    public ToolController tools;
    public Interactions interactions;
    public Hud hud;
    public CardPopup cards;
    public CompletePanel complete;
    [Tooltip("Kosongkan untuk memakai package dari menu. Isi untuk scene tes.")]
    public bool sandbox;
    [Tooltip("Mode tutorial: kardus, kirim ulang, dan panel selesai diatur oleh TutorialDirector.")]
    public bool tutorial;
    public string[] tutorialTargets={ "C","H","O" };

    public int Package { get; private set; }

    readonly HashSet<string> found=new HashSet<string>();
    readonly List<string> targets=new List<string>();
    readonly HashSet<string> pending=new HashSet<string>();
    Coroutine check;
    TableItem firstBox;
    bool completed;

    void Start()
    {
        Package=tutorial ? 0 : Mathf.Clamp(Progress.SelectedPackage,0,Catalog.Packages.Length-1);
        if (tutorial) targets.AddRange(tutorialTargets);
        else foreach (var info in Elements.OfPackage(Package)) targets.Add(info.symbol);
        Item.Announced+=OnAnnounced;
        Item.Removed+=OnRemoved;
        if (hud) hud.Setup(this,Package,targets);
        if (sandbox) SpawnSandbox();
        else if (!tutorial) StartCoroutine(FirstDelivery());
    }

    void OnDestroy()
    {
        Item.Announced-=OnAnnounced;
        Item.Removed-=OnRemoved;
    }

    public bool IsFound(string symbol) => found.Contains(symbol);

    // ---------- Kardus ----------
    IEnumerator FirstDelivery()
    {
        yield return new WaitForSeconds(.35f);
        firstBox=Deliver(Catalog.Packages[Package],new Vector3(0f,0f,.4f),1f,false);
        tools.ShowMessage("Kiriman datang! Klik kardus untuk membukanya.");
    }

    public TableItem Deliver(string[] contents,Vector3 spot,float scale,bool autoOpen)
    {
        var box=Instantiate(library.box,spot+Vector3.up*6f,Quaternion.Euler(0f,Random.Range(-8f,8f),0f),interactions.itemsRoot);
        box.transform.localScale*=scale;
        var openable=box.GetComponent<Openable>();
        openable.contents=contents;
        openable.Finished+=() => StartCoroutine(RemoveBox(box));
        StartCoroutine(DropBox(box,spot,autoOpen));
        return box;
    }

    IEnumerator DropBox(TableItem box,Vector3 spot,bool autoOpen)
    {
        box.Busy=true;
        var from=box.transform.position;
        var target=box.FreeSpot(spot);
        Sfx.Play(Sfx.Kind.Whoosh);
        for (float t=0f;t<1f;t+=Time.deltaTime/.45f)
        {
            box.transform.position=Vector3.Lerp(from,target,t*t);
            yield return null;
        }
        box.transform.position=target;
        Sfx.Play(Sfx.Kind.Soft);
        Effects.Dust(target,new Color(.85f,.78f,.66f),14);
        yield return box.StartCoroutine(Land(box));
        box.Busy=false;
        if (autoOpen)
        {
            yield return new WaitForSeconds(.25f);
            box.GetComponent<Openable>().Open();
        }
    }

    static IEnumerator Land(TableItem box)
    {
        for (float t=0f;t<1f;t+=Time.deltaTime/.3f)
        {
            float wave=Mathf.Sin(t*Mathf.PI)*(1f-t);
            box.Squash=new Vector3(1f+.15f*wave,1f-.2f*wave,1f+.15f*wave);
            yield return null;
        }
        box.Squash=Vector3.one;
    }

    // Kardus kosong mengecil, supaya meja tetap lega.
    IEnumerator RemoveBox(TableItem box)
    {
        yield return new WaitForSeconds(.9f);
        if (!box) yield break;
        box.Busy=true;
        yield return box.Resize(1f,0f,.35f);
        if (box==firstBox) firstBox=null;
        Destroy(box.gameObject);
        ScheduleCheck();
    }

    // ---------- Unsur ----------
    void OnAnnounced(Item item)
    {
        var def=item.Def;
        if (def==null) return;
        pending.Remove(item.id);
        if (def.element!=null) Discover(def.element,item);
        ScheduleCheck();
    }

    void OnRemoved(Item item) => ScheduleCheck();

    void Discover(string symbol,Item item)
    {
        var info=Elements.Get(symbol);
        if (info==null) return;
        bool target=targets.Contains(symbol) && found.Add(symbol);
        if (target && hud) hud.MarkFound(symbol,item.transform.position);
        if (!Progress.Has(symbol))
        {
            Progress.Add(symbol);
            if (cards) cards.Enqueue(info);
        }
        else
        {
            // Unsur yang sudah ada di koleksi hanya berkilau.
            Effects.Sparkle(item.Table.Bounds.center+Vector3.up*.3f,14);
            Sfx.Play(Sfx.Kind.Chime);
        }
        if (!completed && !tutorial && found.Count>=targets.Count && targets.Count>0) StartCoroutine(Complete());
    }

    IEnumerator Complete()
    {
        completed=true;
        Progress.SetDone(Package);
        yield return new WaitForSeconds(1.2f);
        while (cards && cards.Showing) yield return null;
        if (complete) complete.Show(this,Package);
    }

    // ---------- Kirim ulang ----------
    void ScheduleCheck()
    {
        if (sandbox || tutorial || !isActiveAndEnabled) return;
        if (check!=null) StopCoroutine(check);
        check=StartCoroutine(CheckLater());
    }

    IEnumerator CheckLater()
    {
        yield return new WaitForSeconds(1f);
        check=null;
        CheckResend();
    }

    public List<Item> ItemsOnTable()
    {
        var result=new List<Item>();
        foreach (var item in FindObjectsByType<Item>(FindObjectsSortMode.None))
            if (item.isActiveAndEnabled && !item.Leaving) result.Add(item);
        return result;
    }

    // Kalau unsur yang belum ditemukan tidak bisa didapat lagi, barang sumbernya dikirim ulang.
    public void CheckResend()
    {
        if (firstBox) return;
        var present=ItemsOnTable();
        var send=new List<string>();
        foreach (var symbol in targets)
        {
            if (found.Contains(symbol)) continue;
            bool reachable=present.Exists(item => Catalog.Reach(item.id).Contains(symbol));
            if (reachable) continue;
            string source=Catalog.ResendFor(symbol,Package);
            if (source==null || pending.Contains(source) || send.Contains(source)) continue;
            // Satu barang yang menjadi sumber beberapa unsur cukup dikirim sekali.
            if (send.Exists(other => Catalog.Reach(other).Contains(symbol))) continue;
            send.Add(source);
        }
        if (send.Count==0) return;
        foreach (var id in send) pending.Add(id);
        var names=send.ConvertAll(id => Catalog.Get(id).name);
        tools.ShowMessage("Kiriman ulang: "+string.Join(", ",names));
        Deliver(send.ToArray(),new Vector3(-1.5f,0f,2.6f),.7f,true);
    }

    // ---------- Petunjuk ----------
    // Petunjuk hanya muncul saat diminta (DESIGN_SYSTEM 1: hint disembunyikan dulu).
    public string Hint()
    {
        if (firstBox) return "Klik kardus untuk membukanya.";
        var open=targets.FindAll(t => !found.Contains(t));
        if (open.Count==0) return "Semua unsur di kiriman ini sudah ditemukan!";
        Item best=null;
        var bestTool=ToolType.Hand;
        int bestScore=0;
        var order=new[] { ToolType.Hand,ToolType.Knife,ToolType.Torch,ToolType.Blender,ToolType.Battery };
        foreach (var item in ItemsOnTable())
        {
            var def=item.Def;
            if (def==null || def.fleeting || item.Table.Busy || item.transform.parent!=interactions.itemsRoot) continue;
            foreach (var tool in order)
            {
                var rule=Catalog.Rule(def,tool);
                if (!rule.Transforms) continue;
                var reach=new HashSet<string>();
                foreach (var product in rule.Products()) reach.UnionWith(Catalog.Reach(product));
                int score=open.FindAll(reach.Contains).Count;
                if (score<=bestScore) continue;
                bestScore=score;
                best=item;
                bestTool=tool;
            }
        }
        if (!best) return pending.Count>0 ? "Tunggu kiriman ulang datang." : "Coba alat lain pada barang yang ada.";
        string name=best.Def.name.ToLowerInvariant();
        return bestTool switch
        {
            ToolType.Hand => $"Petunjuk: klik {name} dengan Tangan.",
            ToolType.Knife => $"Petunjuk: potong {name} dengan Pisau.",
            ToolType.Torch => $"Petunjuk: panaskan {name} dengan Blowtorch.",
            ToolType.Blender => $"Petunjuk: masukkan {name} ke Blender.",
            _ => $"Petunjuk: setrum {name} dengan Baterai Setrum.",
        };
    }

    public event System.Action HintShown;
    public event System.Action Cleaned;

    public void ShowHint()
    {
        HintShown?.Invoke();
        Sfx.Play(Sfx.Kind.Chime,.5f);
        tools.ShowMessage(Hint());
    }

    // ---------- Tombol ----------
    // Menghapus abu, fragmen, dan sisa yang tidak bisa dilanjutkan (keputusan terbuka #6).
    public void Clean()
    {
        int count=0;
        foreach (var item in ItemsOnTable())
        {
            if (item.Table.Busy || item.transform.parent!=interactions.itemsRoot) continue;
            if (Catalog.Reach(item.id).Count>0) continue;
            Effects.Dust(item.Table.Bounds.center,new Color(.75f,.72f,.7f),8);
            StartCoroutine(Shrink(item));
            count++;
        }
        Cleaned?.Invoke();
        Sfx.Play(count>0 ? Sfx.Kind.Whoosh : Sfx.Kind.Soft);
        tools.ShowMessage(count>0 ? $"{count} sisa dibersihkan" : "Tidak ada sisa yang perlu dibersihkan");
    }

    static IEnumerator Shrink(Item item)
    {
        item.Table.Busy=true;
        yield return item.Table.Resize(1f,0f,.3f);
        if (item) item.Remove();
    }

    public void Restart()
    {
        Progress.SelectedPackage=Package;
        int index=SceneManager.GetActiveScene().buildIndex;
        // Scene uji tidak ada di Build Settings, jadi mejanya dikosongkan saja.
        if (index<0)
        {
            foreach (Transform child in interactions.itemsRoot) Destroy(child.gameObject);
            SpawnSandbox();
            return;
        }
        SceneManager.LoadScene(index);
    }

    public void NextPackage()
    {
        if (Package+1>=Catalog.Packages.Length)
        {
            ToMenu();
            return;
        }
        Progress.SelectedPackage=Package+1;
        SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
    }

    public void ToMenu() => SceneManager.LoadScene(0);

    // Scene tes: tombol F1, F2, dan F3 memunculkan isi package 1, 2, dan 3.
    void Update()
    {
        if (!sandbox) return;
        for (int i=0;i<Catalog.Packages.Length;i++)
            if (Input.GetKeyDown(KeyCode.F1+i))
            {
                Package=i;
                SpawnSandbox();
                tools.ShowMessage($"Isi kiriman {i+1} dimunculkan");
            }
    }

    void SpawnSandbox()
    {
        var ids=Catalog.Packages[Package];
        for (int i=0;i<ids.Length;i++)
        {
            float x=(i-(ids.Length-1)*.5f)*2.2f;
            var item=interactions.Spawn(ids[i],new Vector3(x,0f,0f));
            if (item) item.transform.position=item.Table.FreeSpot(item.transform.position);
        }
    }
}
