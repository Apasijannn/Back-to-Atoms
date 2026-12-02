using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu utama: Main, Pilih kiriman, Koleksi, Pengaturan, dan Keluar.
public class MainMenuController : MonoBehaviour
{
    [System.Serializable]
    public class PackageCard
    {
        public Button play;
        public TMP_Text title;
        public TMP_Text progress;
        public TMP_Text items;
        public ElementTile[] tiles;
    }

    public RectTransform mainPanel;
    public Button play;
    public TMP_Text playLabel;
    public Button choose;
    public Button collection;
    public Button settings;
    public Button quit;
    public CanvasGroup packagesOverlay;
    public RectTransform packagesCard;
    public Button packagesClose;
    public PackageCard[] packages;
    public CollectionPanel collectionPanel;
    public SettingsPanel settingsPanel;
    public CanvasGroup warning;
    public RectTransform warningCard;
    public Button warningOk;
    public int gameplayScene=1;

    void Start()
    {
        play.onClick.AddListener(() => Load(Progress.NextPackage()));
        choose.onClick.AddListener(OpenPackages);
        collection.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); collectionPanel.Open(); });
        settings.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); settingsPanel.Open(); });
        quit.onClick.AddListener(Application.Quit);
        quit.gameObject.SetActive(Application.platform!=RuntimePlatform.WebGLPlayer);
        packagesClose.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); packagesOverlay.gameObject.SetActive(false); });
        for (int i=0;i<packages.Length;i++)
        {
            int index=i;
            packages[i].play.onClick.AddListener(() => Load(index));
        }
        packagesOverlay.gameObject.SetActive(false);
        bool started=Progress.Found.Count>0;
        playLabel.text=started ? "Lanjutkan" : "Mulai main";
        // Peringatan keamanan konten saat game pertama kali dibuka (DESIGN_SYSTEM 11).
        warning.gameObject.SetActive(!Progress.WarningSeen);
        warningOk.onClick.AddListener(() =>
        {
            Sfx.Play(Sfx.Kind.Click);
            Progress.WarningSeen=true;
            warning.gameObject.SetActive(false);
        });
        if (!Progress.WarningSeen) StartCoroutine(UiKit.Pop(warningCard,.4f,.8f));
        StartCoroutine(Intro());
    }

    IEnumerator Intro()
    {
        var group=mainPanel.GetComponent<CanvasGroup>();
        if (group) group.alpha=0f;
        yield return new WaitForSeconds(.15f);
        yield return UiKit.Pop(mainPanel,.5f,.94f);
    }

    void OpenPackages()
    {
        Sfx.Play(Sfx.Kind.Click);
        for (int i=0;i<packages.Length;i++)
        {
            var card=packages[i];
            var infos=Elements.OfPackage(i);
            int count=Progress.FoundIn(i);
            card.title.text="Kiriman "+(i+1);
            card.progress.text=Progress.Done(i) ? "Selesai" : count>0 ? $"{count}/6 unsur" : "Belum dibuka";
            var names=System.Array.ConvertAll(Catalog.Packages[i],id => Catalog.Get(id).name.ToLowerInvariant());
            card.items.text=string.Join(", ",names);
            for (int k=0;k<card.tiles.Length && k<infos.Count;k++) card.tiles[k].Set(infos[k],Progress.Has(infos[k].symbol),false);
        }
        packagesOverlay.gameObject.SetActive(true);
        packagesOverlay.transform.SetAsLastSibling();
        StartCoroutine(UiKit.Fade(packagesOverlay,1f,.15f));
        StartCoroutine(UiKit.Pop(packagesCard));
    }

    void Load(int package)
    {
        Sfx.Play(Sfx.Kind.Click);
        Progress.SelectedPackage=package;
        SceneManager.LoadScene(gameplayScene);
    }
}
