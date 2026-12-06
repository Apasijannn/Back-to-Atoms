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
    public TMP_Text warningMark;
    public Button warningOk;
    public int gameplayScene=1;
    [Header("Main menu cards and collection")]
    public RectTransform[] introCards;
    public ElementTile[] collectionTiles;
    public TMP_Text collectionCount;

    int shownCount=-1;
    float warningOpenedAt;
    static readonly Color WarningRed=new Color32(181,37,37,255);

    void Start()
    {
        play.onClick.AddListener(RequestPlay);
        collection.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); collectionPanel.Open(); });
        settings.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); settingsPanel.Open(); });
        quit.onClick.AddListener(QuitGame);
        quit.gameObject.SetActive(Application.platform!=RuntimePlatform.WebGLPlayer);
        RefreshProgress();
        warning.gameObject.SetActive(false);
        warningOk.onClick.AddListener(ConfirmPlay);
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
    void Update()
    {
        RefreshProgress();
        if (warningMark && warning.gameObject.activeSelf)
            warningMark.color=(Time.unscaledTime-warningOpenedAt)%1.6f<.8f ? Color.black : WarningRed;
    }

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

    void RequestPlay()
    {
        if (warning.gameObject.activeSelf) return;
        if (Progress.Found.Count>0)
        {
            Load();
            return;
        }

        Sfx.Play(Sfx.Kind.Click);
        warningOpenedAt=Time.unscaledTime;
        if (warningMark) warningMark.color=Color.black;
        warning.gameObject.SetActive(true);
        StartCoroutine(UiKit.Pop(warningCard,.4f,.8f));
    }

    void ConfirmPlay()
    {
        if (!warning.gameObject.activeSelf) return;
        warning.gameObject.SetActive(false);
        Load();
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
