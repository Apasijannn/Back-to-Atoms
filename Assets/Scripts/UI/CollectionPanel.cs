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

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        close.onClick.AddListener(Close);
        foreach (var tile in tiles)
        {
            var target=tile;
            if (tile.button) tile.button.onClick.AddListener(() =>
            {
                if (target.Info==null || !Progress.Has(target.Info.symbol)) return;
                Sfx.Play(Sfx.Kind.Click);
                cardPopup.Show(target.Info);
            });
        }
    }

    public void Open()
    {
        int count=0;
        for (int i=0;i<tiles.Length && i<Elements.All.Length;i++)
        {
            var info=Elements.All[i];
            bool found=Progress.Has(info.symbol);
            if (found) count++;
            tiles[i].Set(info,found,false);
        }
        counter.text=$"{count} dari {Elements.All.Length} unsur ditemukan";
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        if (tools) tools.Locked=true;
        StartCoroutine(UiKit.Fade(overlay,1f,.15f));
        StartCoroutine(UiKit.Pop(card));
    }

    public void Close()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=false;
    }
}
