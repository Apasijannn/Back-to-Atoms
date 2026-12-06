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
        next.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); session.ToMenu(); });
        stay.onClick.AddListener(Hide);
    }

    public void Show(GameSession owner)
    {
        session=owner;
        title.text="Collection complete!";
        subtitle.text="You discovered all 18 elements.";
        nextLabel.text="Main menu";
        var infos=Elements.All;
        for (int i=0;i<tiles.Length;i++)
        {
            tiles[i].gameObject.SetActive(i<infos.Length);
            if (i<infos.Length)
            {
                // Sama seperti kotak yang sudah ditemukan di tabel periodik: gambar sel diwarnai golongannya.
                tiles[i].Set(infos[i],true);
                tiles[i].border.color=Color.clear;
                tiles[i].symbol.enabled=true;
            }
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
