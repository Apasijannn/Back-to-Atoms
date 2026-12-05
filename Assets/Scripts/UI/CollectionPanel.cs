using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Koleksi 18 unsur dari ketiga package. Klik unsur yang sudah ditemukan untuk melihat kartunya.
public class CollectionPanel : MonoBehaviour
{
    public CanvasGroup overlay;
    public RectTransform card;
    public ElementTile[] tiles;
    public TMP_Text counter;
    public Button close;
    public CardPopup cardPopup;
    public ToolController tools;
    public bool periodicLayout;
    bool tutorialPreview;

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        close.onClick.AddListener(Close);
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
                // The render already contains the uncollected symbols and the gray cells.
                tiles[i].border.color=Color.clear;
                tiles[i].background.color=found ? info.color : Color.clear;
                tiles[i].symbol.enabled=found;
                tiles[i].button.interactable=found;
            }
        }
        counter.text=periodicLayout ? $"{count}/{Elements.All.Length} discovered" : $"{count} of {Elements.All.Length} elements found";
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        if (tools) tools.Locked=true;
        StartCoroutine(UiKit.Fade(overlay,1f,.15f));
        StartCoroutine(UiKit.Pop(card));
    }

    void Update()
    {
        if (periodicLayout && !cardPopup.Showing && Input.GetKeyDown(KeyCode.Escape)) Close();
    }

    public void Close()
    {
        if (tutorialPreview) return;
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=false;
    }
}
