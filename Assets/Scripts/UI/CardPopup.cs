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

    static readonly Color DiscoveryInk=new Color32(38,57,49,255);

    public bool Showing => overlay.gameObject.activeSelf;

    void Awake()
    {
        close.onClick.AddListener(Next);
        if (tools) ArrangeWorkbenchCard();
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
        bool workbench=tools != null;
        var light=Color.Lerp(info.color,Color.white,workbench ? .44f : .55f);
        header.color=light;
        symbolBack.color=info.color;
        number.text=info.number.ToString();
        number.color=workbench ? DiscoveryInk : UiKit.InkOn(light);
        symbol.text=info.symbol;
        symbol.color=workbench ? DiscoveryInk : UiKit.InkOn(info.color);
        elementName.text=info.name;
        group.text=workbench ? info.group : info.group.ToUpperInvariant();
        group.color=workbench ? new Color32(75,91,78,255) : UiKit.InkOn(light);
        found.enableAutoSizing=workbench || !string.IsNullOrEmpty(path);
        found.fontSizeMin=workbench ? 20f : 16f;
        found.fontSizeMax=workbench ? 26f : 25f;
        found.fontSize=found.fontSizeMax;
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

    // Reuse the serialized popup in Gameplay and Tutorial, including its existing click handler.
    void ArrangeWorkbenchCard()
    {
        var size=new Vector2(690f,610f);
        card.sizeDelta=size;
        var paper=(RectTransform)card.Find("Isi");
        paper.sizeDelta=size;
        var paperImage=paper.GetComponent<Image>();
        paperImage.color=new Color32(252,240,214,255);
        paperImage.pixelsPerUnitMultiplier=1.8f;
        ((RectTransform)card.Find("Bayangan")).sizeDelta=size+new Vector2(56f,56f);

        var rounded=paperImage.sprite;
        var status=(RectTransform)badge.transform.parent;
        // The old badge background and shadow live on child objects.
        foreach (var image in status.GetComponentsInChildren<Image>(true)) image.enabled=false;
        Place(status,card,44f,29f,602f,58f);
        Place(badge.rectTransform,status,29f,0f,500f,58f);
        badge.text="NEW ELEMENT";
        badge.alignment=TextAlignmentOptions.Left;
        badge.fontSize=21f;
        badge.characterSpacing=5f;
        badge.color=new Color32(112,87,47,255);
        AddImage(status,"Status dot",1f,23f,14f,14f,new Color32(200,134,50,255),symbolBack.sprite);
        AddImage(card,"Header divider",44f,95f,602f,2f,new Color32(222,205,172,255));

        Place(header.rectTransform,card,44f,126f,169f,175f);
        header.sprite=rounded;
        header.pixelsPerUnitMultiplier=2.7f;
        Place(number.rectTransform,header.rectTransform,20f,15f,65f,40f);
        number.alignment=TextAlignmentOptions.Left;
        number.fontSize=24f;
        Place(symbol.rectTransform,header.rectTransform,8f,62f,153f,94f);
        symbol.fontSize=80f;
        symbolBack.gameObject.SetActive(false);

        Place(elementName.rectTransform,card,243f,165f,403f,64f);
        elementName.alignment=TextAlignmentOptions.Left;
        elementName.fontSize=47f;
        elementName.color=DiscoveryInk;
        elementName.enableAutoSizing=true;
        elementName.fontSizeMin=34f;
        elementName.fontSizeMax=47f;
        Place(group.rectTransform,card,246f,229f,400f,39f);
        group.alignment=TextAlignmentOptions.Left;
        UseBodyFont(group);
        group.fontSize=27f;

        var pathPanel=AddImage(card,"Discovery panel",44f,328f,602f,149f,new Color32(239,227,201,255),rounded);
        var caption=card.Find("Label ditemukan").GetComponent<TMP_Text>();
        Place(caption.rectTransform,pathPanel,24f,15f,554f,31f);
        caption.text="DISCOVERY PATH";
        caption.alignment=TextAlignmentOptions.Left;
        caption.characterSpacing=4f;
        caption.fontSize=18f;
        caption.color=new Color32(101,86,60,255);
        Place(found.rectTransform,pathPanel,24f,54f,554f,75f);
        found.alignment=TextAlignmentOptions.TopLeft;
        UseBodyFont(found);
        found.color=DiscoveryInk;
        found.overflowMode=TextOverflowModes.Truncate;

        Place((RectTransform)close.transform,card,44f,506f,602f,69f);
        ((Image)close.targetGraphic).color=new Color32(54,81,60,255);
        Place(buttonLabel.rectTransform,(RectTransform)close.transform,16f,4f,570f,61f);
        buttonLabel.color=new Color32(255,242,216,255);
        status.SetAsLastSibling();
    }

    static void UseBodyFont(TMP_Text label)
    {
        var bodyFont=TMP_Settings.defaultFontAsset;
        if (bodyFont)
        {
            label.font=bodyFont;
            label.fontSharedMaterial=bodyFont.material;
        }
        label.fontStyle=FontStyles.Normal;
        label.fontWeight=FontWeight.Regular;
        label.characterSpacing=0f;
    }

    static RectTransform AddImage(RectTransform parent,string name,float x,float y,float width,float height,
        Color color,Sprite sprite=null)
    {
        var image=new GameObject(name,typeof(RectTransform),typeof(Image)).GetComponent<Image>();
        image.color=color;
        image.sprite=sprite;
        if (sprite && sprite.border != Vector4.zero)
        {
            image.type=Image.Type.Sliced;
            image.pixelsPerUnitMultiplier=2.8f;
        }
        image.raycastTarget=false;
        Place(image.rectTransform,parent,x,y,width,height);
        return image.rectTransform;
    }

    static void Place(RectTransform item,RectTransform parent,float x,float y,float width,float height)
    {
        if (item.parent!=parent) item.SetParent(parent,false);
        var topLeft=new Vector2(0f,1f);
        item.anchorMin=item.anchorMax=item.pivot=topLeft;
        item.anchoredPosition=new Vector2(x,-y);
        item.sizeDelta=new Vector2(width,height);
    }

    void Hide()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=keepToolsLocked;
    }
}
