using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using UnityEngine.SceneManagement;

// One continuous collection. Dispatch more supplies only when the current workbench is exhausted.
public class GameSession : MonoBehaviour
{
    public ItemLibrary library;
    public ToolController tools;
    public Interactions interactions;
    public Hud hud;
    public CardPopup cards;
    public CompletePanel complete;
    [Tooltip("Enable only for developer test scenes.")]
    public bool sandbox;
    [Tooltip("Force the tutorial when the preview scene opens directly.")]
    public bool tutorial;

    int sandboxBatch;
    public int ShipmentNumber => shipmentNumber;

    public const float HintDelay=20f;
    const float ExhaustedHintDelay=5f;
    const int DeliverySize=3;
    readonly HashSet<string> found=new HashSet<string>();
    readonly HashSet<string> delivered=new HashSet<string>();
    readonly HashSet<string> shipmentElements=new HashSet<string>();
    readonly List<string> targets=new List<string>();
    TableItem firstBox;
    bool deliveryPending;
    bool completed;
    int shipmentNumber;
    bool bananaDelivered;
    float idleTime;
    float lastCursorMove=float.NegativeInfinity;
    Vector3 lastCursor;
    bool attemptedStep;
    bool exhaustedHint;
    Item hintItem;
    string hintItemId;
    ToolType hintTool;

    void Start()
    {
        foreach (var info in Elements.All)
        {
            targets.Add(info.symbol);
            if (Progress.Has(info.symbol)) found.Add(info.symbol);
        }
        var guide=GetComponent<TutorialDirector>();
        tutorial=guide && !sandbox && (tutorial || Progress.ReplayTutorial || !Progress.TutorialDone);
        if (tutorial) Progress.ReplayTutorial=false;
        Item.Announced+=OnAnnounced;
        tools.TableStep+=RecordStep;
        if (hud) hud.Setup(this,found.Count,targets.Count);
        if (guide) guide.enabled=tutorial;
        if (sandbox) SpawnSandbox();
        else if (tutorial) guide.Begin();
        else if (found.Count==targets.Count) StartCoroutine(Complete());
        else StartCoroutine(FirstDelivery(Catalog.Packages[0]));
    }

    void OnDestroy()
    {
        Item.Announced-=OnAnnounced;
        if (tools) tools.TableStep-=RecordStep;
    }

    public bool IsFound(string symbol) => found.Contains(symbol);

    // ---------- Kardus ----------
    IEnumerator FirstDelivery(string[] contents)
    {
        deliveryPending=true;
        yield return new WaitForSeconds(.35f);
        while (firstBox) yield return null;
        shipmentNumber=1;
        delivered.UnionWith(Catalog.Packages[0]);
        SetShipmentElements(Catalog.Packages[0]);
        firstBox=Deliver(contents,new Vector3(0f,0f,.4f),1f,false);
        deliveryPending=false;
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
        if (found.Count==targets.Count) { StartCoroutine(Complete()); return; }
        var contents=Catalog.Packages[0];
        if (bananaDelivered && firstBox && !firstBox.GetComponent<Openable>().Started)
        {
            firstBox.GetComponent<Openable>().contents=contents;
            delivered.UnionWith(contents);
            SetShipmentElements(contents);
            shipmentNumber=1;
            return;
        }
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
        RecordStep();
    }

    // ---------- Unsur ----------
    void OnAnnounced(Item item)
    {
        var def=item.Def;
        if (def==null) return;
        if (def.element!=null) Discover(def.element,item);
    }

    void Discover(string symbol,Item item)
    {
        var info=Elements.Get(symbol);
        if (info==null) return;
        bool target=targets.Contains(symbol) && found.Add(symbol);
        if (target)
        {
            exhaustedHint=false;
            RecordStep();
            if (hud) hud.MarkFound();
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
        yield return new WaitForSeconds(1.2f);
        while (cards && cards.Showing) yield return null;
        if (complete) complete.Show(this);
    }

    public List<Item> ItemsOnTable() => interactions.itemsRoot.GetComponentsInChildren<Item>()
        .Where(item => item.isActiveAndEnabled && !item.Leaving).ToList();

    void RecordStep()
    {
        attemptedStep=true;
        if (exhaustedHint) return;
        idleTime=0f;
        hintItem=null;
        if (hud) hud.HideHint();
    }

    // Activity is only required before a clue, not while a confirmed delivery is on its way.
    public void TickIdle(float seconds,bool cursorActive)
    {
        if (sandbox || tutorial || completed || deliveryPending || !attemptedStep ||
            tools.Locked || tools.TableInteractionActive || (cards && cards.Showing)) return;
        if (firstBox && firstBox.Busy) return;
        foreach (Transform child in interactions.itemsRoot)
            if (child.TryGetComponent<Item>(out var item) && !item.Leaving && item.Table.Busy) return;
        if (tools.Blender && tools.Blender.Running) return;
        if (!firstBox && (!tools.Blender || tools.Blender.Contents.IsEmpty) && shipmentElements.IsSubsetOf(found))
        {
            Dispatch();
            return;
        }
        if (!cursorActive && !exhaustedHint) return;
        idleTime+=seconds;
        if (idleTime<(exhaustedHint ? ExhaustedHintDelay : HintDelay)) return;
        idleTime=0f;

        string hint=Hint();
        if (hint!=null)
        {
            exhaustedHint=false;
            ShowHint(hint);
        }
        else if (!exhaustedHint)
        {
            exhaustedHint=true;
            ShowHint("Hint: Nothing here can reveal a new element. A new shipment arrives in 5 seconds.");
        }
        else
        {
            Dispatch();
        }
    }

    void Dispatch()
    {
        exhaustedHint=false;
        RecordStep();
        var present=ItemsOnTable();
        var keep=present.Where(item => item.Def!=null && !item.Def.fleeting &&
                item.Def.kind!=Kind.Sisa && item.Def.element==null)
            .OrderByDescending(item => Catalog.Packages.Any(batch => batch.Contains(item.id)))
            .Take(DeliverySize-1).ToHashSet();
        var open=targets.Where(symbol => !found.Contains(symbol)).ToHashSet();
        var pool=Catalog.Packages.SelectMany(batch => batch).Distinct().ToArray();
        var contents=new List<string>();
        for (int i=keep.Count;i<DeliverySize;i++)
        {
            // Prefer unused sources and cover different missing elements within a crate.
            string id=pool.Where(source => !contents.Contains(source))
                .OrderByDescending(source => Catalog.Reach(source).Overlaps(open))
                .ThenBy(source => delivered.Contains(source))
                .ThenByDescending(source => Catalog.Reach(source).Count(open.Contains))
                .First();
            contents.Add(id);
            open.ExceptWith(Catalog.Reach(id));
        }

        deliveryPending=true;
        foreach (var item in present)
            if (!keep.Contains(item)) item.Remove();
        delivered.UnionWith(contents);
        SetShipmentElements(contents.Concat(keep.Select(item => item.id)));
        firstBox=Deliver(contents.ToArray(),new Vector3(0f,0f,.4f),1f,false);
        shipmentNumber++;
        deliveryPending=false;
        tools.ShowMessage(keep.Count==0 ? "New shipment: 3 items." :
            $"New shipment: {keep.Count} carried over, {contents.Count} new.");
    }

    void SetShipmentElements(IEnumerable<string> sources)
    {
        shipmentElements.Clear();
        foreach (var source in sources) shipmentElements.UnionWith(Catalog.Reach(source));
    }

    // ---------- Petunjuk ----------
    // Return null only when no remaining element is reachable from the current items.
    public string Hint()
    {
        if (firstBox && firstBox.GetComponent<Openable>().CanOpen)
            return "Hint: Click the box to open it.";
        var open=targets.FindAll(t => !found.Contains(t));
        if (open.Count==0) return null;
        if (tools.Blender && !tools.Blender.Contents.IsEmpty)
            return tools.Blender.Contents.CanTakeOut
                ? "Hint: Start the Blender, or take its item out to try another tool."
                : "Hint: Finish the experiment in the Blender.";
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
                if (!rule.Transforms || (tool==ToolType.Blender && def.big)) continue;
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
            return null;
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

    void ShowHint(string hint)
    {
        HintShown?.Invoke();
        Sfx.Play(Sfx.Kind.Chime,.5f);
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

    public void ToMenu() => SceneManager.LoadScene(0);

    // Scene tes: tombol F1, F2, dan F3 memunculkan isi package 1, 2, dan 3.
    void Update()
    {
        if (!sandbox)
        {
            var cursor=Input.mousePosition;
            if (cursor!=lastCursor) lastCursorMove=Time.unscaledTime;
            lastCursor=cursor;
            TickIdle(Time.deltaTime,Application.isFocused && Time.unscaledTime-lastCursorMove<1f);
            return;
        }
        for (int i=0;i<Catalog.Packages.Length;i++)
            if (Input.GetKeyDown(KeyCode.F1+i))
            {
                sandboxBatch=i;
                SpawnSandbox();
                tools.ShowMessage($"Shipment {i+1} contents placed on the table");
            }
    }

    void SpawnSandbox()
    {
        var ids=Catalog.Packages[sandboxBatch];
        for (int i=0;i<ids.Length;i++)
        {
            float x=(i-(ids.Length-1)*.5f)*2.2f;
            var item=interactions.Spawn(ids[i],new Vector3(x,0f,0f));
            if (item) item.transform.position=item.Table.FreeSpot(item.transform.position);
        }
    }
}
