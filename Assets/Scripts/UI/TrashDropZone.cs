using System.Collections;
using UnityEngine;

public sealed class TrashDropZone : MonoBehaviour
{
    Camera view;
    RectTransform area;
    Transform bin;
    Transform lid;
    Material bodyMaterial;
    Material rimMaterial;
    bool aiming;
    bool receiving;
    float reveal;
    float lidOpen;

    public Vector3 Mouth => bin.TransformPoint(Vector3.up*.98f);

    public void Initialize(Camera camera)
    {
        view=camera;
        area=(RectTransform)transform;
        area.anchorMin=area.anchorMax=area.pivot=Vector2.zero;
        area.anchoredPosition=new Vector2(24f,0f);
        area.sizeDelta=new Vector2(160f,108f);

        var shader=Shader.Find("Universal Render Pipeline/Simple Lit");
        if (!shader) shader=Shader.Find("Standard");
        bodyMaterial=new Material(shader) { color=UiKit.Hex("#626F54") };
        rimMaterial=new Material(shader) { color=UiKit.Hex("#D7C5A3") };
        bin=new GameObject("Workbench bin (placeholder)").transform;
        bin.SetParent(view.transform,false);
        bin.rotation=Quaternion.Euler(0f,-18f,0f);
        Block(bin,"Body",new Vector3(0f,.46f,0f),new Vector3(1f,.92f,1f),bodyMaterial);
        lid=new GameObject("Lid hinge").transform;
        lid.SetParent(bin,false);
        lid.localPosition=new Vector3(0f,.96f,.47f);
        Block(lid,"Lid",new Vector3(0f,0f,-.47f),new Vector3(1.1f,.1f,1.08f),rimMaterial);
        UpdatePose();
    }

    public bool Contains(Vector2 pointer) => !receiving && RectTransformUtility.RectangleContainsScreenPoint(area,pointer);

    public void SetAiming(bool value) => aiming=value;

    public void Drop(Item item) => StartCoroutine(Discard(item));

    IEnumerator Discard(Item item)
    {
        receiving=true;
        item.Table.Busy=true;
        var from=item.transform.position;
        var startScale=item.Table.Squash;
        for (float t=0f;t<1f && item;t+=Time.unscaledDeltaTime/.24f)
        {
            item.transform.position=Vector3.Lerp(from,bin.TransformPoint(Vector3.up*.22f),t*t);
            item.Table.Squash=Vector3.Lerp(startScale,startScale*.12f,t);
            yield return null;
        }
        if (item) item.Remove();
        receiving=false;
        Sfx.Play(Sfx.Kind.Soft);
    }

    void LateUpdate()
    {
        float target=aiming || receiving ? 1f : 0f;
        reveal=Mathf.MoveTowards(reveal,target,Time.unscaledDeltaTime*7f);
        lidOpen=Mathf.MoveTowards(lidOpen,target,Time.unscaledDeltaTime*9f);
        UpdatePose();
    }

    void UpdatePose()
    {
        var screen=RectTransformUtility.WorldToScreenPoint(null,area.TransformPoint(area.rect.center));
        var viewport=view.pixelRect;
        // Keep a sliver of lid visible at rest, then raise the mouth as an item approaches.
        screen.y=viewport.yMin+viewport.height*Mathf.Lerp(-.032f,-.014f,reveal);
        float depth=view.WorldToScreenPoint(new Vector3(0f,0f,-3f)).z*.6f;
        float size=2f*depth*Mathf.Tan(view.fieldOfView*.5f*Mathf.Deg2Rad)*.085f;
        bin.position=view.ScreenToWorldPoint(new Vector3(screen.x,screen.y,depth));
        bin.localScale=Vector3.one*size;
        lid.localRotation=Quaternion.Euler(60f*lidOpen,0f,0f);
    }

    void OnDestroy()
    {
        if (bin) Destroy(bin.gameObject);
        if (bodyMaterial) Destroy(bodyMaterial);
        if (rimMaterial) Destroy(rimMaterial);
    }

    static void Block(Transform parent,string name,Vector3 position,Vector3 size,Material material)
    {
        var part=GameObject.CreatePrimitive(PrimitiveType.Cube);
        part.name=name;
        part.transform.SetParent(parent,false);
        part.transform.localPosition=position;
        part.transform.localScale=size;
        var renderer=part.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=material;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
        var collider=part.GetComponent<Collider>();
        collider.enabled=false;
        Destroy(collider);
    }
}
