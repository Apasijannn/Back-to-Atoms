using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

// Menempatkan teks panduan di dekat sasaran terang selama tutorial.
public class SpotlightOverlay : MonoBehaviour,IPointerClickHandler
{
    public SpotlightMask mask;
    public RectTransform caption;
    public RectTransform skip;
    public TMP_Text stepLabel;
    public TMP_Text body;
    public TMP_Text clickHint;
    public float padding=15f;

    public event Action Clicked;

    RectTransform canvas;
    Func<Rect?> target;
    Func<Rect?> secondTarget;
    bool blockTargets;
    Vector2 wideCaption;
    Vector2 narrowCaption;
    bool needsMeasurement=true;

    const float CaptionWidth=536f;
    const float NarrowWidth=344f;
    const float Gap=24f;
    const float Inset=26f;
    float BodyTop => string.IsNullOrEmpty(stepLabel.text) ? 10f : 37f;

    void Awake() => canvas=(RectTransform)transform.parent;

    public void Hide() => gameObject.SetActive(false);

    // Sasaran berupa elemen UI.
    public void Show(RectTransform ui,bool blockHole) => Show(() => ui ? ScreenRect(ui,Camera()) : (Rect?)null,blockHole);

    // Kamera kanvas. Kosong untuk kanvas overlay.
    Camera Camera()
    {
        var root=canvas ? canvas.GetComponent<Canvas>() : null;
        return root && root.renderMode!=RenderMode.ScreenSpaceOverlay ? root.worldCamera : null;
    }

    // Menghitung ulang posisi, misalnya setelah ukuran layar berubah.
    public void Refresh() => LateUpdate();

    public void Show(Func<Rect?> screenRect,bool blockHole,Func<Rect?> otherScreenRect=null)
    {
        gameObject.SetActive(true);
        transform.SetAsLastSibling();
        target=screenRect;
        secondTarget=otherScreenRect;
        blockTargets=blockHole;
        if (clickHint) clickHint.gameObject.SetActive(blockHole);
        needsMeasurement=true;
        LateUpdate();
    }

    public void SetText(string step,string heading,string text)
    {
        stepLabel.text=step;
        body.text=$"<size=120%><b>{heading}</b></size>\n{text}";
        needsMeasurement=true;
    }

    public void OnPointerClick(PointerEventData eventData) => Clicked?.Invoke();

    void LateUpdate()
    {
        if (target==null) return;
        var size=canvas.rect.size;
        var first=Hole(target(),size);
        var second=Hole(secondTarget?.Invoke(),size);
        mask.SetTargets(first,second,blockTargets);
        PlaceCaption(first,second,size);
    }

    Rect Hole(Rect? screen,Vector2 size)
    {
        if (!screen.HasValue) return default;
        var min=ToLocal(screen.Value.min)-Vector2.one*padding;
        var max=ToLocal(screen.Value.max)+Vector2.one*padding;
        return Rect.MinMaxRect(Mathf.Clamp(min.x,0f,size.x),Mathf.Clamp(min.y,0f,size.y),Mathf.Clamp(max.x,0f,size.x),Mathf.Clamp(max.y,0f,size.y));
    }

    // Koordinat kiri bawah kanvas, dalam satuan kanvas.
    Vector2 ToLocal(Vector2 screenPoint)
    {
        RectTransformUtility.ScreenPointToLocalPointInRectangle(canvas,screenPoint,Camera(),out var local);
        return local-canvas.rect.min;
    }

    void PlaceCaption(Rect first,Rect second,Vector2 size)
    {
        bool hasFirst=first.width>0f && first.height>0f;
        bool hasSecond=second.width>0f && second.height>0f;
        bool empty=!hasFirst && !hasSecond;
        var alignment=empty ? TextAlignmentOptions.Top : TextAlignmentOptions.TopLeft;
        bool refreshLayout=needsMeasurement || body.alignment!=alignment;
        if (refreshLayout)
        {
            stepLabel.alignment=clickHint.alignment=empty ? TextAlignmentOptions.Center : TextAlignmentOptions.Left;
            body.alignment=alignment;
            wideCaption=MeasureCaption(CaptionWidth);
            narrowCaption=MeasureCaption(NarrowWidth);
            needsMeasurement=false;
        }
        var box=wideCaption;
        var center=size*.5f;
        if (!empty)
        {
            var area=hasFirst ? first : second;
            if (hasFirst && hasSecond)
                area=Rect.MinMaxRect(Mathf.Min(first.xMin,second.xMin),Mathf.Min(first.yMin,second.yMin),
                    Mathf.Max(first.xMax,second.xMax),Mathf.Max(first.yMax,second.yMax));
            var skipArea=new Rect();
            if (skip && skip.gameObject.activeInHierarchy)
            {
                var skipOrigin=new Vector2(size.x+skip.anchoredPosition.x-skip.rect.width*.5f,skip.anchoredPosition.y);
                skipArea=new Rect(skipOrigin-Vector2.one*12f,skip.rect.size+Vector2.one*24f);
            }
            float best=float.PositiveInfinity;

            void Consider(Vector2 point,Vector2 dimensions)
            {
                var half=dimensions*.5f;
                var min=half+Vector2.one*Gap;
                var max=size-min;
                point=new Vector2(Mathf.Clamp(point.x,min.x,max.x),Mathf.Clamp(point.y,min.y,max.y));
                var bounds=new Rect(point-half,dimensions);
                float score=(Overlap(bounds,first)+Overlap(bounds,second))*4f+Overlap(bounds,skipArea)*8f;
                if (score>=best) return;
                best=score;
                center=point;
                box=dimensions;
            }

            float above=area.yMax+Gap+wideCaption.y*.5f;
            float below=area.yMin-Gap-wideCaption.y*.5f;
            if (hasFirst && hasSecond)
            {
                var left=first.xMin<=second.xMin ? first : second;
                var right=first.xMin<=second.xMin ? second : first;
                if (right.xMin-left.xMax>=CaptionWidth+Gap*2f)
                    Consider(new Vector2((left.xMax+right.xMin)*.5f,area.center.y),wideCaption);
            }
            bool preferAbove=area.center.y<size.y*.5f;
            Consider(new Vector2(area.center.x,preferAbove ? above : below),wideCaption);
            Consider(new Vector2(area.center.x,preferAbove ? below : above),wideCaption);
            float leftWidth=area.xMin-Gap*2f;
            float rightWidth=size.x-area.xMax-Gap*2f;
            var leftBox=leftWidth>=CaptionWidth ? wideCaption : narrowCaption;
            var rightBox=rightWidth>=CaptionWidth ? wideCaption : narrowCaption;
            Consider(new Vector2(area.xMin-Gap-leftBox.x*.5f,area.center.y),leftBox);
            Consider(new Vector2(area.xMax+Gap+rightBox.x*.5f,area.center.y),rightBox);
        }
        if (refreshLayout || caption.sizeDelta!=box) LayoutCaption(box);
        Set(caption,new Rect(center-box*.5f,box));
    }

    Vector2 MeasureCaption(float width)
    {
        float textWidth=width-Inset*2f;
        float bodyHeight=Mathf.Ceil(body.GetPreferredValues(body.text,textWidth,0f).y)+3f;
        float footer=clickHint.gameObject.activeSelf ? 39f : 0f;
        return new Vector2(width,BodyTop+bodyHeight+footer+12f);
    }

    void LayoutCaption(Vector2 box)
    {
        float width=box.x-Inset*2f;
        float bodyTop=BodyTop;
        body.rectTransform.anchoredPosition=new Vector2(Inset,-bodyTop);
        body.rectTransform.sizeDelta=new Vector2(width,box.y-bodyTop);
        clickHint.rectTransform.anchoredPosition=new Vector2(Inset,38f-box.y);
        clickHint.rectTransform.sizeDelta=new Vector2(width,26f);
        stepLabel.rectTransform.sizeDelta=new Vector2(width,24f);
    }

    static float Overlap(Rect a,Rect b) =>
        Mathf.Max(0f,Mathf.Min(a.xMax,b.xMax)-Mathf.Max(a.xMin,b.xMin))*
        Mathf.Max(0f,Mathf.Min(a.yMax,b.yMax)-Mathf.Max(a.yMin,b.yMin));

    static void Set(RectTransform rect,Rect area)
    {
        rect.anchorMin=rect.anchorMax=Vector2.zero;
        rect.pivot=Vector2.zero;
        rect.anchoredPosition=area.position;
        rect.sizeDelta=new Vector2(Mathf.Max(0f,area.width),Mathf.Max(0f,area.height));
    }

    public static Rect ScreenRect(RectTransform ui,Camera camera=null)
    {
        var corners=new Vector3[4];
        ui.GetWorldCorners(corners);
        // Kanvas overlay memakai koordinat layar sebagai koordinat dunia. Kanvas kamera perlu dikonversi dulu.
        Vector2 a=RectTransformUtility.WorldToScreenPoint(camera,corners[0]);
        Vector2 b=RectTransformUtility.WorldToScreenPoint(camera,corners[2]);
        return Rect.MinMaxRect(Mathf.Min(a.x,b.x),Mathf.Min(a.y,b.y),Mathf.Max(a.x,b.x),Mathf.Max(a.y,b.y));
    }

    // Kotak layar di sekitar beberapa barang atau objek 3D.
    public static Rect? ScreenRect(Camera camera,params Bounds[] bounds)
    {
        bool any=false;
        var rect=new Rect();
        foreach (var box in bounds)
        {
            if (box.size==Vector3.zero) continue;
            for (int i=0;i<8;i++)
            {
                var corner=new Vector3(i%2==0 ? box.min.x : box.max.x,(i/2)%2==0 ? box.min.y : box.max.y,i<4 ? box.min.z : box.max.z);
                Vector2 point=camera.WorldToScreenPoint(corner);
                if (!any) rect=new Rect(point,Vector2.zero);
                else rect=Rect.MinMaxRect(Mathf.Min(rect.xMin,point.x),Mathf.Min(rect.yMin,point.y),Mathf.Max(rect.xMax,point.x),Mathf.Max(rect.yMax,point.y));
                any=true;
            }
        }
        return any ? rect : (Rect?)null;
    }
}
