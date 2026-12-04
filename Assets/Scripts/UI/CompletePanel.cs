using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Muncul setelah keenam unsur ditemukan. Pemain tidak dipindahkan otomatis (DESIGN_SYSTEM 2.2).
public class CompletePanel : MonoBehaviour
{
    public CanvasGroup overlay;
    public RectTransform card;
    public TMP_Text title;
    public TMP_Text subtitle;
    public ElementTile[] tiles;
    public Button next;
    public TMP_Text nextLabel;
    public Button stay;
    public ToolController tools;

    GameSession session;

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        next.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); session.NextPackage(); });
        stay.onClick.AddListener(Hide);
    }

    public void Show(GameSession owner,int package)
    {
        session=owner;
        title.text=$"Shipment {package+1} complete!";
        bool last=package+1>=Catalog.Packages.Length;
        subtitle.text=last ? "You've finished every shipment. Your collection is complete!" : "You found all six elements.";
        nextLabel.text=last ? "Main menu" : $"Open Shipment {package+2}";
        var infos=Elements.OfPackage(package);
        for (int i=0;i<tiles.Length;i++)
        {
            tiles[i].gameObject.SetActive(i<infos.Count);
            if (i<infos.Count) tiles[i].Set(infos[i],true);
        }
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        if (tools) tools.Locked=true;
        Sfx.Play(Sfx.Kind.Discover);
        StartCoroutine(UiKit.Fade(overlay,1f));
        StartCoroutine(UiKit.Pop(card,.45f,.7f));
    }

    void Hide()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=false;
    }
}
