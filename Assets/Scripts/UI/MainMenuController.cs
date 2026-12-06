using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

// Menu utama: Main, Koleksi, Pengaturan, dan Keluar.
public class MainMenuController : MonoBehaviour
{
    public RectTransform mainPanel;
    public Button play;
    public TMP_Text playLabel;
    public Button collection;
    public Button settings;
    public Button quit;
    public CollectionPanel collectionPanel;
    public SettingsPanel settingsPanel;
    public CanvasGroup warning;
    public RectTransform warningCard;
    public Button warningOk;
    public int gameplayScene=1;
    [Header("Main menu cards and collection")]
    public RectTransform[] introCards;
    public ElementTile[] collectionTiles;
    public TMP_Text collectionCount;

    int shownCount=-1;

    void Start()
    {
        play.onClick.AddListener(Load);
        collection.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); collectionPanel.Open(); });
        settings.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); settingsPanel.Open(); });
        quit.onClick.AddListener(QuitGame);
        quit.gameObject.SetActive(Application.platform!=RuntimePlatform.WebGLPlayer);
        RefreshProgress();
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
        foreach (var card in introCards) if (card) card.localScale=Vector3.zero;
        yield return new WaitForSeconds(.15f);
        StartCoroutine(UiKit.Pop(mainPanel,.5f,.97f));
        // Kartu menu muncul satu per satu, seperti kartu yang dibagikan ke meja.
        foreach (var card in introCards)
        {
            if (!card) continue;
            yield return new WaitForSeconds(.07f);
            StartCoroutine(UiKit.Pop(card,.32f,.4f));
        }
    }

    // Tabel kecil 18 unsur ikut berubah saat koleksi bertambah atau dihapus.
    void Update() => RefreshProgress();

    void RefreshProgress()
    {
        if (shownCount==Progress.Found.Count) return;
        shownCount=Progress.Found.Count;
        playLabel.text=shownCount>0 ? "Continue" : "Start Game";
        if (collectionTiles==null || collectionTiles.Length==0) return;
        for (int i=0;i<collectionTiles.Length && i<Elements.All.Length;i++)
            collectionTiles[i].Set(Elements.All[i],Progress.Has(Elements.All[i].symbol),false);
        if (collectionCount) collectionCount.text=$"COLLECTION  {shownCount}/{Elements.All.Length}";
    }

    void Load()
    {
        Sfx.Play(Sfx.Kind.Click);
        SceneManager.LoadScene(gameplayScene);
    }

    void QuitGame()
    {
#if UNITY_EDITOR
        UnityEditor.EditorApplication.ExitPlaymode();
#else
        Application.Quit();
#endif
    }
}
