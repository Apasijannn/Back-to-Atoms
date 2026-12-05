using UnityEngine;
using UnityEngine.EventSystems;

// Kartu menu sedikit terangkat dan membesar saat disorot, seperti kartu yang diambil dari meja.
public class MenuHover : MonoBehaviour,IPointerEnterHandler,IPointerExitHandler
{
    public float lift=12f;
    public float scale=1.05f;
    public float tilt=-2f;

    RectTransform rect;
    Vector2 home;
    float amount;
    bool over;

    void Awake()
    {
        rect=(RectTransform)transform;
        home=rect.anchoredPosition;
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        over=true;
        Sfx.Play(Sfx.Kind.Soft,.4f);
    }

    public void OnPointerExit(PointerEventData eventData) => over=false;

    void OnDisable()
    {
        over=false;
        amount=0f;
        if (rect) Apply();
    }

    void Update()
    {
        float target=over ? 1f : 0f;
        if (Mathf.Approximately(amount,target)) return;
        amount=Mathf.MoveTowards(amount,target,Time.unscaledDeltaTime*7f);
        Apply();
    }

    void Apply()
    {
        float eased=amount*amount*(3f-2f*amount);
        rect.anchoredPosition=home+Vector2.up*(lift*eased);
        rect.localScale=Vector3.one*Mathf.Lerp(1f,scale,eased);
        rect.localRotation=Quaternion.Euler(0f,0f,tilt*eased);
    }
}
