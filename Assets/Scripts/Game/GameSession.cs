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
    [Tooltip("Leave empty to use the shipment selected in the menu. Set for test scenes.")]
    public bool sandbox;
    [Tooltip("Force the tutorial when the preview scene opens directly.")]
    public bool tutorial;

    public int Package { get; private set; }

    readonly HashSet<string> found=new HashSet<string>();
    readonly List<string> targets=new List<string>();
    readonly HashSet<string> pending=new HashSet<string>();
    Coroutine check;
    TableItem firstBox;
    bool completed;
    bool bananaDelivered;
    Item hintItem;
    string hintItemId;
    ToolType hintTool;

    void Start()
    {
        Package=tutorial ? 0 : Mathf.Clamp(Progress.SelectedPackage,0,Catalog.Packages.Length-1);
        foreach (var info in Elements.OfPackage(Package)) targets.Add(info.symbol);
        var guide=GetComponent<TutorialDirector>();
        tutorial=guide && !sandbox && Package==0 && (tutorial || Progress.ReplayTutorial || !Progress.TutorialDone);
        if (tutorial) Progress.ReplayTutorial=false;
        Item.Announced+=OnAnnounced;
        Item.Removed+=OnRemoved;
        if (hud) hud.Setup(this,Package,targets);
        if (guide) guide.enabled=tutorial;
        if (sandbox) SpawnSandbox();
        else if (tutorial) guide.Begin();
        else StartCoroutine(FirstDelivery(Catalog.Packages[Package]));
    }

    void OnDestroy()
    {
        Item.Announced-=OnAnnounced;
        Item.Removed-=OnRemoved;
    }

    public bool IsFound(string symbol) => found.Contains(symbol);

    // ---------- Kardus ----------
    IEnumerator FirstDelivery(string[] contents)
    {
        yield return new WaitForSeconds(.35f);
        firstBox=Deliver(contents,new Vector3(0f,0f,.4f),1f,false);
        tools.ShowMessage("Shipment arrived! Click the box to open it.");
    }

    public TableItem DeliverTutorialBanana()
    {
        bananaDelivered=true;
        firstBox=Deliver(new[] { "pisang" },new Vector3(1.4f,0f,.6f),1f,false);
        return firstBox;
    }

    public void ContinueAfterTutorial()
    {
        tutorial=false;
        Progress.TutorialDone=true;
        var contents=Catalog.Packages[Package];
        if (bananaDelivered) contents=System.Array.FindAll(contents,id => id!="pisang");
        StartCoroutine(FirstDelivery(contents));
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
        if (target)
        {
            hintItem=null;
            if (hud) hud.MarkFound(symbol,item.transform.position);
        }
        if (!Progress.Has(symbol))
        {
            Progress.Add(symbol);
            if (cards) cards.Enqueue(info,string.IsNullOrEmpty(item.ProcessHistory) ? null : item.ProcessPath(info.name));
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
        tools.ShowMessage("Replacement shipment: "+string.Join(", ",names));
        Deliver(send.ToArray(),new Vector3(-1.5f,0f,2.6f),.7f,true);
    }

    // ---------- Petunjuk ----------
    // Petunjuk hanya muncul saat diminta (DESIGN_SYSTEM 1: hint disembunyikan dulu).
    public string Hint()
    {
        if (firstBox && firstBox.GetComponent<Openable>().CanOpen)
            return "Hint: Click the box to open it.";
        var open=targets.FindAll(t => !found.Contains(t));
        if (open.Count==0) return "You've found every element in this shipment!";
        Item best=null;
        var bestTool=ToolType.Hand;
        Outcome bestOutcome=null;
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
                bool previousTarget=item==hintItem && item.id==hintItemId && tool==hintTool;
                if (score==0 || score<bestScore || (score==bestScore && !previousTarget)) continue;
                bestScore=score;
                best=item;
                bestTool=tool;
                bestOutcome=rule;
            }
        }
        if (!best)
        {
            hintItem=null;
            return pending.Count>0 ? "Hint: Wait for a replacement shipment." : "Hint: Try other tools on the items on the table.";
        }
        string name=best.Def.name.ToLowerInvariant();
        bool direct=best==hintItem && best.id==hintItemId && bestTool==hintTool;
        hintItem=best;
        hintItemId=best.id;
        hintTool=bestTool;
        if (!direct)
        {
            string clue=bestOutcome.change switch
            {
                Change.Open => $"What might be inside the {name}?",
                Change.Thaw => "What happens to ice when it gets warm?",
                Change.Boil => $"Where does the water go if the {name} gets hot enough?",
                Change.Melt => $"Could the {name} change from a solid to a liquid?",
                Change.Char => $"What would be left if the {name} got much hotter?",
                _ => bestTool switch
                {
                    ToolType.Knife => $"What could you expose by cutting into the {name}?",
                    ToolType.Torch => $"How might the {name} respond to heat?",
                    ToolType.Blender => $"What could you make from the {name} by grinding it down?",
                    ToolType.Battery => $"How might the {name} react to electricity?",
                    _ => $"Take a closer look at the {name}.",
                },
            };
            return "Hint: "+clue;
        }
        return bestTool switch
        {
            ToolType.Hand => $"Hint: Click the {name} with the Hand.",
            ToolType.Knife => $"Hint: Use the Knife to cut the {name}.",
            ToolType.Torch => $"Hint: Use the Blowtorch to heat the {name}.",
            ToolType.Blender => $"Hint: Put the {name} in the Blender.",
            _ => $"Hint: Use the Battery on the {name}.",
        };
    }

    public event System.Action HintShown;
    public event System.Action Cleaned;

    public void ShowHint()
    {
        HintShown?.Invoke();
        Sfx.Play(Sfx.Kind.Chime,.5f);
        string hint=Hint();
        if (!hud || !hud.ShowHint(hint)) tools.ShowMessage(hint);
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
        tools.ShowMessage(count>0 ? $"Items cleared: {count}" : "Nothing to clean up");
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
        SceneManager.LoadScene(index==Progress.TutorialScene ? Progress.GameplayScene : index);
    }

    public void NextPackage()
    {
        if (Package+1>=Catalog.Packages.Length)
        {
            ToMenu();
            return;
        }
        Progress.SelectedPackage=Package+1;
        int index=SceneManager.GetActiveScene().buildIndex;
        SceneManager.LoadScene(index==Progress.TutorialScene ? Progress.GameplayScene : index);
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
                tools.ShowMessage($"Shipment {i+1} contents placed on the table");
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
