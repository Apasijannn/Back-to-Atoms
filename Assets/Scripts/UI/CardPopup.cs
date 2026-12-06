using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Kartu unsur (DESIGN_SYSTEM 3.4). Kartu baru masuk antrean dan ditutup oleh pemain.
public class CardPopup : MonoBehaviour
{
    public CanvasGroup overlay;
    public RectTransform card;
    public Image header;
    public Image symbolBack;
    public TMP_Text number;
    public TMP_Text symbol;
    public TMP_Text elementName;
    public TMP_Text group;
    public TMP_Text found;
    public TMP_Text badge;
    public TMP_Text buttonLabel;
    public Button close;
    public ToolController tools;

    readonly Queue<(ElementInfo info,string path)> queue=new Queue<(ElementInfo,string)>();

    public bool Showing => overlay.gameObject.activeSelf;

    void Awake()
    {
        close.onClick.AddListener(Next);
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
    }

    public void Enqueue(ElementInfo info,string path=null)
    {
        queue.Enqueue((info,path));
        if (!Showing) Next();
    }

    void Next()
    {
        if (queue.Count==0)
        {
            Hide();
            return;
        }
        var (info,path)=queue.Dequeue();
        Display(info,true,path);
    }

    // Kartu dari koleksi: tanpa label baru dan tanpa antrean.
    bool keepToolsLocked;

    public void Show(ElementInfo info,bool fromCollection=false) => Display(info,false,keepLocked:fromCollection);

    void Display(ElementInfo info,bool isNew,string path=null,bool keepLocked=false)
    {
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        keepToolsLocked=keepLocked;
        if (tools) tools.Locked=true;
        var light=Color.Lerp(info.color,Color.white,.55f);
        header.color=light;
        symbolBack.color=info.color;
        number.text=info.number.ToString();
        number.color=UiKit.InkOn(light);
        symbol.text=info.symbol;
        symbol.color=UiKit.InkOn(info.color);
        elementName.text=info.name;
        group.text=info.group.ToUpperInvariant();
        group.color=UiKit.InkOn(light);
        found.enableAutoSizing=!string.IsNullOrEmpty(path);
        found.fontSizeMin=16f;
        found.fontSizeMax=25f;
        found.fontSize=25f;
        found.text=path ?? info.found;
        // Pita "NEW ELEMENT!" ikut disembunyikan, bukan cuma tulisannya.
        badge.gameObject.SetActive(isNew);
        badge.transform.parent.gameObject.SetActive(isNew);
        buttonLabel.text=isNew && queue.Count>0 ? "Next card" : isNew ? "Save to collection" : "Close";
        if (isNew) Sfx.Play(Sfx.Kind.Discover);
        StopAllCoroutines();
        StartCoroutine(UiKit.Fade(overlay,1f,.18f));
        StartCoroutine(UiKit.Pop(card,.4f,.6f));
    }

    void Hide()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=keepToolsLocked;
    }
}
