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
    Texture2D glowTexture;
    static readonly Color OptionInk=new Color32(255,244,218,255);

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        next.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); session.ToMenu(); });
        stay.onClick.AddListener(Hide);
        AddCompletionGlow();
        StyleOptions();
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

    void StyleOptions()
    {
        var stayLabel=stay.GetComponentInChildren<TMP_Text>(true);
        const float gap=68f;
        float leftWidth=Mathf.Ceil(stayLabel.GetPreferredValues(stayLabel.text).x)+28f;
        float rightWidth=Mathf.Ceil(nextLabel.GetPreferredValues("Main menu").x)+28f;
        float bottomOffset=((RectTransform)stay.transform).anchoredPosition.y;
        float total=leftWidth+gap+rightWidth;
        float leftX=-total/2f;
        StyleOption(stay,stayLabel,leftX+leftWidth/2f,bottomOffset,leftWidth);
        StyleOption(next,nextLabel,leftX+leftWidth+gap+rightWidth/2f,bottomOffset,rightWidth);

        var divider=new GameObject("Completion options divider",typeof(RectTransform)).AddComponent<TextMeshProUGUI>();
        divider.rectTransform.SetParent(card,false);
        divider.font=stayLabel.font;
        divider.fontSharedMaterial=stayLabel.fontSharedMaterial;
        divider.fontSize=stayLabel.fontSize;
        divider.text="|";
        divider.alignment=TextAlignmentOptions.Center;
        divider.color=new Color(OptionInk.r,OptionInk.g,OptionInk.b,.55f);
        divider.raycastTarget=false;
        PlaceOption(divider.rectTransform,leftX+leftWidth+gap/2f,bottomOffset,22f);
    }

    static void StyleOption(Button button,TMP_Text label,float x,float y,float width)
    {
        // Keep the old transparent graphic as the click area and tint only the text.
        var hitArea=button.targetGraphic;
        hitArea.color=Color.clear;
        hitArea.raycastTarget=true;
        foreach (var effect in hitArea.GetComponents<Shadow>()) effect.enabled=false;
        PlaceOption((RectTransform)button.transform,x,y,width);
        label.rectTransform.anchorMin=Vector2.zero;
        label.rectTransform.anchorMax=Vector2.one;
        label.rectTransform.offsetMin=label.rectTransform.offsetMax=Vector2.zero;
        label.alignment=TextAlignmentOptions.Center;
        label.color=OptionInk;
        label.raycastTarget=false;
        button.targetGraphic=label;
        button.transition=Selectable.Transition.ColorTint;
        var colors=button.colors;
        colors.normalColor=new Color(1f,1f,1f,.68f);
        colors.highlightedColor=Color.white;
        colors.selectedColor=Color.white;
        colors.pressedColor=Color.white;
        colors.disabledColor=new Color(1f,1f,1f,.38f);
        colors.colorMultiplier=1f;
        colors.fadeDuration=.14f;
        button.colors=colors;
        label.canvasRenderer.SetColor(colors.normalColor);
    }

    static void PlaceOption(RectTransform rect,float x,float y,float width)
    {
        rect.anchorMin=rect.anchorMax=new Vector2(.5f,0f);
        rect.pivot=new Vector2(.5f,1f);
        rect.anchoredPosition=new Vector2(x,y);
        rect.sizeDelta=new Vector2(width,68f);
    }

    void AddCompletionGlow()
    {
        const int size=256;
        var pixels=new Color32[size*size];
        for (int y=0;y<size;y++)
        for (int x=0;x<size;x++)
        {
            float px=2f*(x+.5f)/size-1f;
            float py=2f*(y+.5f)/size-1f;
            float radius=Mathf.Sqrt(px*px+py*py);
            float angle=Mathf.Atan2(py,px);
            float beam=Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.12f,.87f,Mathf.Cos(8f*(angle+.16f))));
            float fade=1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(.43f,1f,radius));
            float alpha=fade*(.035f+.24f*beam);
            pixels[y*size+x]=new Color32(255,255,255,(byte)Mathf.RoundToInt(alpha*255f));
        }

        glowTexture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        glowTexture.name="Completion light";
        glowTexture.wrapMode=TextureWrapMode.Clamp;
        glowTexture.SetPixels32(pixels);
        glowTexture.Apply(false,true);
        var light=new GameObject("Completion light",typeof(RectTransform)).AddComponent<RawImage>();
        light.texture=glowTexture;
        light.raycastTarget=false;
        var rect=light.rectTransform;
        rect.SetParent(card,false);
        rect.SetAsFirstSibling();
        rect.anchorMin=rect.anchorMax=rect.pivot=new Vector2(.5f,.5f);
        rect.anchoredPosition=Vector2.zero;
        rect.sizeDelta=Vector2.Scale(card.rect.size,new Vector2(1.70f,1.92f));
    }

    void OnDestroy()
    {
        if (glowTexture) Destroy(glowTexture);
    }

    void Hide()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=false;
    }
}
