using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Tutorial di scene sendiri, dibuka saat pemain pertama kali menekan Mulai main.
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

    [Header("Panel pengenalan")]
    public CanvasGroup intro;
    public TMP_Text introBody;
    public TMP_Text introPage;
    public Button introNext;
    public TMP_Text introNextLabel;

    [Header("Tombol lewati, selalu ada di kanan bawah")]
    public Button skip;

    [Header("Panel selesai")]
    public CanvasGroup finish;
    public TMP_Text finishBody;
    public Button finishPlay;
    public Button finishMenu;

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
        ("Selamat datang di Back to Atoms!",
         "Di lab ini, kita memakai alat untuk menemukan <b>unsur kimia</b> di dalam benda sehari-hari."),
        ("Tujuanmu",
         "Temukan <b>6 unsur</b> di setiap kiriman untuk melengkapi koleksi <b>18 unsur</b>. Kamu bisa mencoba semua alat sesukamu, tanpa batas waktu."),
        ("Cara belajar",
         "Kenali alat dan panel di meja lab, lalu urai <b>sebuah pisang</b> untuk menemukan karbon, unsur pertamamu."),
    };

    void Awake() => cameraSize=gameCamera.orthographicSize;

    void Start()
    {
        introNext.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); Advance(); });
        skip.onClick.AddListener(() => Leave(Progress.GameplayScene));
        finishPlay.onClick.AddListener(() => Leave(Progress.GameplayScene));
        finishMenu.onClick.AddListener(() => Leave(Progress.MenuScene));
        spotlight.Clicked+=() => { if (waitingClick) Advance(); };
        finish.gameObject.SetActive(false);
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
        hud.title.text="Tutorial";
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
            introNextLabel.text=i==IntroPages.Length-1 ? "Mulai tur · Klik / Spasi / Enter" : "Klik / Spasi / Enter";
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
        yield return Show(Rect(tools.knifeButton.transform.parent),"Toolbar alat",
            "Klik alat atau tekan <b>1–4</b> untuk membawanya ke rak kanan meja.");
        yield return Show(Rect(tools.knifeButton),"Pisau  ·  1","Klik barang untuk <b>memotong</b> atau membuka bungkusnya.");
        yield return Show(Rect(tools.torchButton),"Blowtorch  ·  2","<b>Tahan klik</b> pada barang untuk memanaskannya: gosong, meleleh, atau menguap.");
        yield return Show(Rect(tools.blenderButton),"Blender  ·  3","Seret barang ke dalam blender, lalu tekan tombolnya untuk <b>menghaluskan</b>.");
        yield return Show(Rect(tools.batteryButton),"Baterai Setrum  ·  4","Klik cairan atau lelehan untuk <b>memisahkannya</b>. Capit − dan + memberi hasil berbeda.");
        yield return Show(Rect(hud.cleanButton),"Bersihkan","Menghapus sisa yang tidak bisa diolah lagi, seperti abu dan fragmen.");
        yield return Show(Rect(hud.title.transform.parent),"Unsur target",
            "Unsur yang dicari di kiriman ini. Kotaknya berwarna saat unsur ditemukan. Di tutorial ini kita cari <b>C, H, dan O</b>.");

        // Tabel periodik: panel koleksi dibuka sebentar.
        yield return Show(Rect(hud.collectionButton),"Koleksi","Tombol ini membuka tabel unsur milikmu.");
        collection.Open();
        tools.Locked=true;
        yield return new WaitForSeconds(.3f);
        yield return Show(collection.card,"Tabel unsur",
            "Ada 18 unsur. Klik unsur berwarna untuk membuka kartunya.");
        collection.overlay.gameObject.SetActive(false);

        // Contoh kartu unsur.
        var sample=Elements.Get("O");
        cards.Show(sample);
        var badge=cards.badge.transform.parent.gameObject;
        badge.SetActive(false);
        cards.note.text=cards.note.text.Replace("₂","<sub>2</sub>");
        tools.Locked=true;
        yield return new WaitForSeconds(.3f);
        yield return Show(cards.card,"Kartu unsur",
            "Lihat nomor atom, golongan, dan asal unsur di kartu ini.");
        cards.overlay.gameObject.SetActive(false);
        badge.SetActive(true);

        yield return Show(Rect(hud.hintButton),"Petunjuk","Bingung? Tombol <b>?</b> menyarankan alat dan barang berikutnya.");
        yield return Show(Rect(hud.pauseButton),"Menu","Jeda, ulangi kiriman, pengaturan suara, atau kembali ke menu utama.");
        yield return Show(Rect(tools.status.transform.parent),"Pesan alat","Cara memakai alat yang sedang kamu pegang selalu tampil di sini.");
        spotlight.Hide();
    }

    // ---------- 3. Demo: karbon dari pisang ----------
    IEnumerator Demo()
    {
        Current=Phase.Demo;
        yield return Show(null,"Saatnya mencoba!",
            "Ikuti sorotan untuk mengurai <b>pisang</b> dan menemukan <b>karbon (C)</b>.");
        tools.Locked=false;

        var box=session.Deliver(new[] { "pisang" },new Vector3(1.4f,0f,.6f),1f,false);
        yield return new WaitForSeconds(.6f);
        Guide(() => box ? World(box.Bounds) : null,"Buka kiriman","<b>Klik</b> kardus. Tanpa alat, kamu memakai Tangan.");
        yield return Until(() => Find("pisang"));
        yield return new WaitForSeconds(1.2f);

        Guide(() => World(Find("pisang")),"Kupas pisang","<b>Klik</b> pisang dengan Tangan untuk mengupasnya. Kamu juga bisa <b>menyeret</b> barang ke mana saja.");
        yield return Until(() => Find("kulit_pisang"),Ensure("pisang"));
        yield return new WaitForSeconds(1f);

        Guide(() => UiRect(tools.torchButton),"Ambil Blowtorch","Klik tombol <b>Blowtorch</b> atau tekan <b>2</b>.");
        yield return Until(() => tools.ActiveType==ToolType.Torch);

        Guide(() => World(Find("kulit_pisang") ?? Find("daging_pisang")),"Bakar kulitnya",
            "<b>Tahan klik</b> pada kulit pisang sampai gosong menjadi arang. Panasnya tetap tersimpan kalau klik dilepas.");
        yield return Until(() => FindAny("arang_kulit","arang_daging","arang_pisang"),Ensure("kulit_pisang","daging_pisang","arang_kulit","arang_daging"));

        Guide(null,"Kembali ke Tangan","Taruh alatnya: <b>klik kanan</b> atau tekan <b>Esc</b>.",false);
        yield return Until(() => tools.ActiveType==ToolType.Hand);

        Guide(() => UiRect(tools.blenderButton),"Panggil Blender","Klik tombol <b>Blender</b> atau tekan <b>3</b>.");
        yield return Until(() => tools.Blender);
        yield return new WaitForSeconds(.4f);

        tools.KeepDraggingOverUi=true;
        Guide(() => World(FindAny("arang_kulit","arang_daging","arang_pisang")),"Haluskan arangnya",
            "<b>Seret</b> arang ke gelas blender, lalu <b>klik tombol</b> di badannya.",
            secondTarget: () => World(tools.Blender));
        yield return Until(() => announced.Contains("serbuk_arang"),Ensure("arang_kulit","arang_daging","arang_pisang"));
        tools.KeepDraggingOverUi=false;

        spotlight.Hide();
        yield return Until(() => cards.Showing,null,3f);
        skip.transform.SetAsLastSibling();
        yield return Until(() => !cards.Showing);
        tools.ReleaseTool();
        tools.Locked=true;
        yield return Show(Rect(hud.title.transform.parent),"Karbon ditemukan!",
            "Satu unsur selesai. Di kiriman asli, lanjutkan dengan barang lain sampai keenam unsurnya ketemu.\nKalau barang yang dibutuhkan habis, <b>kiriman ulang</b> datang sendiri.");
        spotlight.Hide();
    }

    void Finish()
    {
        Current=Phase.Done;
        Progress.TutorialDone=true;
        tools.Locked=true;
        finish.gameObject.SetActive(true);
        finish.transform.SetAsLastSibling();
        skip.gameObject.SetActive(false);
        Sfx.Play(Sfx.Kind.Discover);
        finish.alpha=0f;
        StartCoroutine(UiKit.Fade(finish,1f));
        finishBody.text="<size=135%><b>Tutorial selesai!</b></size>\nKarbon sudah masuk koleksi.\nDi Kiriman 1, temukan <b>C, H, O, Si, Na, dan Cl</b>\ndari pisang, es batu, dan garam kubus.";
        RevealLine(finishBody);
    }

    // ---------- Bantuan ----------
    // Tur: satu elemen disorot, lalu menunggu klik di mana saja.
    IEnumerator Show(RectTransform target,string heading,string text)
    {
        Step++;
        Heading=heading;
        string label=Current==Phase.Tour ? $"TUR LAYAR  ·  {Step-IntroPages.Length:00}/{TourStepCount}" : "";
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
    IEnumerator Until(Func<bool> done,Action ensure=null,float timeout=0f)
    {
        float time=0f,nextCheck=2f;
        while (!done())
        {
            time+=Time.deltaTime;
            if (timeout>0f && time>=timeout) yield break;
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
        tools.ShowMessage("Barang baru dikirim: "+item.Def.name);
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

    void Leave(int scene)
    {
        Sfx.Play(Sfx.Kind.Click);
        Progress.TutorialDone=true;
        Progress.SelectedPackage=0;
        SceneManager.LoadScene(scene);
    }
}
