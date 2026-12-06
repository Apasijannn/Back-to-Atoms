using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Koleksi 18 unsur dari ketiga package. Klik unsur yang sudah ditemukan untuk melihat kartunya.
// Klik di luar papan (di lapisan gelap) menutup panel.
public class CollectionPanel : MonoBehaviour,IPointerClickHandler
{
    public CanvasGroup overlay;
    public RectTransform card;
    public ElementTile[] tiles;
    public TMP_Text counter;
    public Button close;
    public CardPopup cardPopup;
    public ToolController tools;
    public bool periodicLayout;
    [Header("Papan tabel periodik")]
    [Tooltip("Warna kotak unsur yang belum ditemukan. Kotak yang sudah ditemukan memakai warna golongannya.")]
    public Color emptyCell=Color.white;
    [Tooltip("Warna simbol unsur yang belum ditemukan.")]
    public Color emptySymbol=new Color(.18f,.23f,.25f,.35f);
    bool tutorialPreview;

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        if (close) close.onClick.AddListener(Close);
        foreach (var tile in tiles)
        {
            var target=tile;
            if (tile.button) tile.button.onClick.AddListener(() =>
            {
                if (tutorialPreview || target.Info==null || !Progress.Has(target.Info.symbol)) return;
                Sfx.Play(Sfx.Kind.Click);
                cardPopup.Show(target.Info,fromCollection:true);
            });
        }
    }

    public void OpenTutorialPreview()
    {
        tutorialPreview=true;
        Open();
    }

    public void EndTutorialPreview()
    {
        if (!tutorialPreview) return;
        tutorialPreview=false;
        overlay.gameObject.SetActive(false);
        // The tour still owns the input lock until it hands off to gameplay.
    }

    public void Open()
    {
        int count=0;
        for (int i=0;i<tiles.Length && i<Elements.All.Length;i++)
        {
            var info=Elements.All[i];
            bool found=Progress.Has(info.symbol);
            if (found) count++;
            tiles[i].Set(info,found,periodicLayout);
            if (periodicLayout)
            {
                // Semua 18 simbol ditulis di sini. Gambar papan hanya berisi kotak unsur lain.
                tiles[i].border.color=Color.clear;
                tiles[i].background.color=found ? info.color : emptyCell;
                if (!found) tiles[i].symbol.color=emptySymbol;
                tiles[i].symbol.enabled=true;
                tiles[i].button.interactable=found;
            }
        }
        counter.text=periodicLayout ? $"{count}/{Elements.All.Length} discovered" : $"{count} of {Elements.All.Length} elements found";
        overlay.gameObject.SetActive(true);
        if (periodicLayout) Sfx.Play(Sfx.Kind.OpenPeriodic);
        overlay.transform.SetAsLastSibling();
        if (tools) tools.Locked=true;
        StartCoroutine(UiKit.Fade(overlay,1f,.15f));
        StartCoroutine(UiKit.Pop(card));
    }

    void Update()
    {
        if (periodicLayout && !cardPopup.Showing && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    // Klik yang mengenai lapisan gelap langsung, bukan papan atau kotak unsur di atasnya.
    public void OnPointerClick(PointerEventData eventData)
    {
        if (tutorialPreview || (cardPopup && cardPopup.Showing)) return;
        if (eventData.pointerPressRaycast.gameObject!=gameObject) return;
        Close();
    }

    public void Close()
    {
        if (tutorialPreview) return;
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=false;
    }
}
