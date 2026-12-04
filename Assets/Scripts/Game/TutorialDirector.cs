using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Panduan awal Kiriman 1. Sesudah demo pisang, sesi yang sama kembali ke permainan bebas.
// Alurnya mengikuti tutorial Cards Camera Action:
// 1. panel pengenalan di tengah layar,
// 2. tur UI: layar digelapkan dan satu elemen disorot bergantian, klik di mana saja untuk lanjut,
// 3. demo: menemukan karbon dari pisang. Lubang sorotan hanya terbuka di barang atau tombol yang harus dipakai.
public class TutorialDirector : MonoBehaviour
{
    public GameSession session;
    public ToolController tools;
    public Interactions interactions;
    public Hud hud;
    public CardPopup cards;
    public CollectionPanel collection;
    public Camera gameCamera;
    public SpotlightOverlay spotlight;

    [Header("Introduction panel")]
    public CanvasGroup intro;
    public TMP_Text introBody;
    public TMP_Text introPage;
    public Button introNext;
    public TMP_Text introNextLabel;

    [Header("Skip button (always at the bottom right)")]
    public Button skip;

    public enum Phase { Intro, Tour, Demo, Done }

    // Dipakai tes otomatis untuk mengetahui posisi tutorial.
    public Phase Current { get; private set; }
    public int Step { get; private set; }
    public string Heading { get; private set; }
    public bool WaitingClick => waitingClick;
    public bool Finished => Current==Phase.Done;

    bool waitingClick;
    bool clicked;
    Coroutine lineReveal;
    TMP_Text revealingLine;
    float cameraSize;
    readonly HashSet<string> announced=new HashSet<string>();
    const int TourStepCount=13;

    static readonly (string title,string body)[] IntroPages=
    {
        ("Welcome to Back to Atoms!",
         "Use the tools in this lab to discover the <b>chemical elements</b> inside everyday objects."),
        ("Your goal",
         "Find <b>6 elements</b> in each shipment to complete your collection of <b>18 elements</b>. Try any tool at your own pace. There's no time limit."),
        ("How to play",
         "In Shipment 1, we'll break down a <b>banana</b> together to find carbon. Then you can explore the other items."),
    };

    void Awake() => cameraSize=gameCamera.orthographicSize;

    public void Begin()
    {
        intro.GetComponentInParent<CanvasScaler>().screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
        skip.gameObject.SetActive(true);
        introNext.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); Advance(); });
        skip.onClick.AddListener(Skip);
        spotlight.Clicked+=() => { if (waitingClick) Advance(); };
        spotlight.Hide();
        Item.Announced+=OnAnnounced;
        StartCoroutine(Run());
    }

    void OnDestroy() { Item.Announced-=OnAnnounced; }

    void OnAnnounced(Item item) { if (item) announced.Add(item.id); }

    // Spasi atau Enter juga melanjutkan langkah yang menunggu klik.
    void Update()
    {
        RefreshCamera();
        if ((waitingClick || intro.gameObject.activeSelf) && (Input.GetKeyDown(KeyCode.Space) || Input.GetKeyDown(KeyCode.Return))) Advance();
    }

    public void RefreshCamera()
    {
        // Jaga rak alat kiri dan kanan tetap terlihat di jendela yang lebih sempit.
        float widthFit=cameraSize*(16f/9f)/Mathf.Max(.01f,gameCamera.aspect);
        gameCamera.orthographicSize=Mathf.Max(cameraSize,widthFit);
    }

    void Advance()
    {
        if (lineReveal==null) clicked=true;
        else CompleteLine();
    }

    void CompleteLine()
    {
        if (lineReveal==null) return;
        StopCoroutine(lineReveal);
        revealingLine.maxVisibleCharacters=int.MaxValue;
        lineReveal=null;
    }

    void RevealLine(TMP_Text label)
    {
        CompleteLine();
        label.maxVisibleCharacters=int.MaxValue;
        label.ForceMeshUpdate();
        int length=label.textInfo.characterCount;
        if (length==0) return;
        revealingLine=label;
        lineReveal=StartCoroutine(TypeLine(label,length));
    }

    IEnumerator TypeLine(TMP_Text label,int length)
    {
        float duration=Mathf.Clamp(length*.025f,.25f,2.7f);
        for (float elapsed=0f;elapsed<duration;elapsed+=Time.unscaledDeltaTime)
        {
            label.maxVisibleCharacters=Mathf.FloorToInt(length*elapsed/duration);
            yield return null;
        }
        label.maxVisibleCharacters=int.MaxValue;
        lineReveal=null;
    }

    IEnumerator Run()
    {
        tools.Locked=true;
        yield return null;
        yield return Intro();
        yield return Tour();
        yield return Demo();
        Finish();
    }

    // ---------- 1. Panel pengenalan ----------
    IEnumerator Intro()
    {
        Current=Phase.Intro;
        intro.gameObject.SetActive(true);
        intro.transform.SetAsLastSibling();
        skip.transform.SetAsLastSibling();
        intro.alpha=0f;
        StartCoroutine(UiKit.Fade(intro,1f));
        for (int i=0;i<IntroPages.Length;i++)
        {
            Step++;
            Heading=IntroPages[i].title;
            introBody.text=$"<size=135%><b>{IntroPages[i].title}</b></size>\n{IntroPages[i].body}";
            introPage.text=$"{i+1} / {IntroPages.Length}";
            introNextLabel.text=i==IntroPages.Length-1 ? "Start tour · Click / Space / Enter" : "Click / Space / Enter";
            clicked=false;
            RevealLine(introBody);
            yield return new WaitUntil(() => clicked);
        }
        intro.gameObject.SetActive(false);
    }

    // ---------- 2. Tur UI ----------
    IEnumerator Tour()
    {
        Current=Phase.Tour;
        yield return Show(Rect(tools.knifeButton.transform.parent),"Toolbar",
            "Click a tool or press <b>1–4</b> to bring it out on the right side of the table.");
        yield return Show(Rect(tools.knifeButton),"Knife  ·  1","Click an item to <b>cut</b> it or open its wrapper.");
        yield return Show(Rect(tools.torchButton),"Blowtorch  ·  2","<b>Click and hold</b> to heat an item until it chars, melts, or evaporates.");
        yield return Show(Rect(tools.blenderButton),"Blender  ·  3","Drag an item into the Blender, then press its button to <b>grind</b> the item.");
        yield return Show(Rect(tools.batteryButton),"Battery  ·  4","Click a liquid or melted material to <b>separate</b> it. The − and + clips give different results.");
        yield return Show(Rect(hud.cleanButton),"Clean up","Clears leftovers such as ash and fragments that you can't process any further.");
        yield return Show(Rect(hud.title.transform.parent),"Target elements",
            "Shipment 1 has six target elements. Each tile gains color when you find its element.");

        // Tabel periodik: panel koleksi dibuka sebentar.
        yield return Show(Rect(hud.collectionButton),"Collection","Click to open your element collection.");
        collection.Open();
        tools.Locked=true;
        yield return new WaitForSeconds(.3f);
        yield return Show(collection.card,"Periodic table",
            "There are 18 elements to collect. Click a colored tile to open its card.");
        collection.overlay.gameObject.SetActive(false);

        // Contoh kartu unsur.
        var sample=Elements.Get("O");
        cards.Show(sample);
        var badge=cards.badge.transform.parent.gameObject;
        badge.SetActive(false);
        cards.note.text=cards.note.text.Replace("₂","<sub>2</sub>");
        tools.Locked=true;
        yield return new WaitForSeconds(.3f);
        yield return Show(cards.card,"Element card",
            "The card shows the element's atomic number, group, and where you found it.");
        cards.overlay.gameObject.SetActive(false);
        badge.SetActive(true);

        yield return Show(Rect(hud.hintButton),"Hint","Stuck? The <b>?</b> button suggests a tool and an item to try.");
        yield return Show(Rect(hud.pauseButton),"Menu","Pause the game, restart the shipment, adjust the sound, or return to the main menu.");
        yield return Show(Rect(tools.status.transform.parent),"Tool status","Look here for instructions on using the tool you're holding.");
        spotlight.Hide();
    }

    // ---------- 3. Demo: karbon dari pisang ----------
    IEnumerator Demo()
    {
        Current=Phase.Demo;
        yield return Show(null,"Time to try it!",
            "Follow the highlights to break down the <b>banana</b> and discover <b>carbon (C)</b>.");
        tools.Locked=false;

        var box=session.DeliverTutorialBanana();
        yield return new WaitForSeconds(.6f);
        Guide(() => box ? World(box.Bounds) : null,"Open the shipment","<b>Click</b> the box to open it. You use the Hand when you aren't holding a tool.");
        yield return Until(() => Find("pisang"));
        yield return new WaitForSeconds(1.2f);

        Guide(() => World(Find("pisang")),"Peel the banana","<b>Click</b> the banana with the Hand to peel it. You can also <b>drag</b> items around the table.");
        yield return Until(() => Find("kulit_pisang"),Ensure("pisang"));
        yield return new WaitForSeconds(1f);

        Guide(() => UiRect(tools.torchButton),"Pick up the Blowtorch","Click the <b>Blowtorch</b> button or press <b>2</b>.");
        yield return Until(() => tools.ActiveType==ToolType.Torch);

        Guide(() => World(Find("kulit_pisang") ?? Find("daging_pisang")),"Char the peel",
            "<b>Click and hold</b> on the banana peel until it turns to charcoal. You can release and resume where you left off.");
        yield return Until(() => FindAny("arang_kulit","arang_daging","arang_pisang"),Ensure("kulit_pisang","daging_pisang","arang_kulit","arang_daging"));

        Guide(null,"Return to Hand","<b>Right-click</b> or press <b>Esc</b> to put down the tool.",false);
        yield return Until(() => tools.ActiveType==ToolType.Hand);

        Guide(() => UiRect(tools.blenderButton),"Bring out the Blender","Click the <b>Blender</b> button or press <b>3</b>.");
        yield return Until(() => tools.Blender);
        yield return new WaitForSeconds(.4f);

        tools.KeepDraggingOverUi=true;
        Guide(() => World(FindAny("arang_kulit","arang_daging","arang_pisang")),"Grind the charcoal",
            "<b>Drag</b> the charcoal into the Blender jar, then <b>click the button</b> on its base.",
            secondTarget: () => World(tools.Blender));
        yield return Until(() => announced.Contains("serbuk_arang"),Ensure("arang_kulit","arang_daging","arang_pisang"));
        tools.KeepDraggingOverUi=false;

        spotlight.Hide();
        skip.transform.SetAsLastSibling();
        yield return new WaitUntil(() => !cards.Showing);
    }

    void Finish()
    {
        Current=Phase.Done;
        waitingClick=false;
        CompleteLine();
        Item.Announced-=OnAnnounced;
        intro.gameObject.SetActive(false);
        spotlight.Hide();
        skip.gameObject.SetActive(false);
        tools.KeepDraggingOverUi=false;
        tools.Locked=cards.Showing;
        session.ContinueAfterTutorial();
    }

    // ---------- Bantuan ----------
    // Tur: satu elemen disorot, lalu menunggu klik di mana saja.
    IEnumerator Show(RectTransform target,string heading,string text)
    {
        Step++;
        Heading=heading;
        string label=Current==Phase.Tour ? $"UI TOUR  ·  {Step-IntroPages.Length:00}/{TourStepCount}" : "";
        spotlight.SetText(label,heading,text);
        if (target) spotlight.Show(target,true);
        else spotlight.Show(() => null,true);
        RevealLine(spotlight.body);
        skip.transform.SetAsLastSibling();
        Sfx.Play(Sfx.Kind.Chime,.35f);
        clicked=false;
        waitingClick=true;
        yield return new WaitForSeconds(.2f);
        clicked=false;
        yield return new WaitUntil(() => clicked);
        waitingClick=false;
        Sfx.Play(Sfx.Kind.Click,.6f);
    }

    // Demo: lubang sorotan terbuka di sasaran, dan pemain melakukan aksinya sendiri.
    void Guide(Func<Rect?> target,string heading,string text,bool hole=true,Func<Rect?> secondTarget=null)
    {
        Step++;
        Heading=heading;
        spotlight.SetText("",heading,text);
        if (hole)
        {
            spotlight.Show(target,false,secondTarget);
            RevealLine(spotlight.body);
        }
        else
        {
            CompleteLine();
            spotlight.Hide();
        }
        if (!hole) tools.ShowMessage(text.Replace("<b>","").Replace("</b>",""));
        skip.transform.SetAsLastSibling();
        Sfx.Play(Sfx.Kind.Chime,.35f);
    }

    // Menunggu syarat. Kalau barang yang dibutuhkan habis, barang baru dikirim.
    IEnumerator Until(Func<bool> done,Action ensure=null)
    {
        float time=0f,nextCheck=2f;
        while (!done())
        {
            time+=Time.deltaTime;
            if (ensure!=null && time>=nextCheck)
            {
                nextCheck=time+2f;
                ensure();
            }
            yield return null;
        }
        Sfx.Play(Sfx.Kind.Pop,.5f);
        yield return new WaitForSeconds(.35f);
    }

    Action Ensure(params string[] ids) => () =>
    {
        foreach (var id in ids) if (Find(id)) return;
        if (tools.Blender && !tools.Blender.Contents.IsEmpty) return;
        var item=interactions.Spawn(ids[0],new Vector3(0f,0f,-.6f));
        if (!item) return;
        item.transform.position=item.Table.FreeSpot(item.transform.position);
        item.Table.Appear(1f);
        tools.ShowMessage("Replacement delivered: "+item.Def.name);
    };

    Rect? UiRect(Component ui)
    {
        var canvas=ui.GetComponentInParent<Canvas>().rootCanvas;
        return SpotlightOverlay.ScreenRect(Rect(ui),canvas.renderMode==RenderMode.ScreenSpaceOverlay ? null : canvas.worldCamera);
    }

    Rect? World(Bounds bounds) => SpotlightOverlay.ScreenRect(gameCamera,bounds);
    Rect? World(Item item) => item ? World(item.Table.Bounds) : null;

    Rect? World(BlenderMachine blender)
    {
        if (!blender) return null;
        var bounds=new Bounds(blender.transform.position,Vector3.zero);
        foreach (var part in blender.GetComponentsInChildren<MeshRenderer>())
            if (!part.GetComponent<TMP_Text>()) bounds.Encapsulate(part.bounds);
        return World(bounds);
    }

    Item Find(string id)
    {
        foreach (var item in session.ItemsOnTable()) if (item.id==id && item.transform.parent==interactions.itemsRoot) return item;
        return null;
    }

    Item FindAny(params string[] ids)
    {
        foreach (var id in ids)
        {
            var item=Find(id);
            if (item) return item;
        }
        return null;
    }

    static RectTransform Rect(Component component) => component ? component.transform as RectTransform : null;

    void Skip()
    {
        Sfx.Play(Sfx.Kind.Click);
        CompleteLine();
        StopAllCoroutines();
        if (Current==Phase.Tour)
        {
            collection.overlay.gameObject.SetActive(false);
            cards.overlay.gameObject.SetActive(false);
            cards.badge.transform.parent.gameObject.SetActive(true);
        }
        Finish();
    }
}
