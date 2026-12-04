using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class SpotlightMask : MaskableGraphic
{
    public Shader focusShader;

    static readonly int CanvasSize=Shader.PropertyToID("_CanvasSize");
    static readonly int FocusA=Shader.PropertyToID("_FocusA");
    static readonly int FocusB=Shader.PropertyToID("_FocusB");
    static readonly int Radius=Shader.PropertyToID("_Radius");

    Material focusMaterial;
    Vector2 size;
    Rect first;
    Rect second;
    bool blockTargets;

    public void SetTargets(Rect primary,Rect secondary,bool block)
    {
        blockTargets=block;
        var newSize=rectTransform.rect.size;
        if (focusMaterial && size==newSize && first==primary && second==secondary) return;
        if (!focusMaterial)
        {
            focusMaterial=new Material(focusShader) { hideFlags=HideFlags.HideAndDontSave };
            material=focusMaterial;
        }
        size=newSize;
        first=primary;
        second=secondary;
        focusMaterial.SetVector(CanvasSize,new Vector4(size.x,size.y,0f,0f));
        focusMaterial.SetVector(FocusA,Focus(first));
        focusMaterial.SetVector(FocusB,Focus(second));
        focusMaterial.SetVector(Radius,new Vector4(Corner(first),Corner(second),0f,0f));
    }

    protected override void OnDestroy()
    {
        if (focusMaterial) Destroy(focusMaterial);
        base.OnDestroy();
    }

    public override bool Raycast(Vector2 screenPoint,Camera eventCamera)
    {
        if (!base.Raycast(screenPoint,eventCamera)) return false;
        if (blockTargets) return true;
        RectTransformUtility.ScreenPointToLocalPointInRectangle(rectTransform,screenPoint,eventCamera,out var local);
        var point=local-rectTransform.rect.min;
        return !IsLit(first,point) && !IsLit(second,point);
    }

    static Vector4 Focus(Rect area) => new Vector4(area.center.x,area.center.y,area.width*.5f,area.height*.5f);
    static float Corner(Rect area) => Mathf.Min(59f,Mathf.Min(area.width,area.height)*.5f);

    static bool IsLit(Rect area,Vector2 point)
    {
        if (area.width<=0f || area.height<=0f) return false;
        // Bentuk klik mengikuti radius sorotan yang digambar shader.
        float radius=Corner(area);
        var delta=point-area.center;
        var q=new Vector2(Mathf.Abs(delta.x),Mathf.Abs(delta.y))-area.size*.5f+Vector2.one*radius;
        return Vector2.Max(q,Vector2.zero).magnitude+Mathf.Min(Mathf.Max(q.x,q.y),0f)<=radius;
    }
}
