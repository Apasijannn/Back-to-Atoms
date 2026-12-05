using UnityEngine;
using UnityEngine.UI;

// Tombol alat di toolbar. Titik kecil tampil saat alat ada di meja, dan cincin tampil saat alat dipegang.
public class ToolButton : MonoBehaviour
{
    public Button button;
    public Image ring;
    public Image dot;
    public RectTransform icon;

    float target=1f;

    public void SetState(bool onTable,bool active)
    {
        if (ring) ring.enabled=active;
        if (dot) dot.enabled=onTable;
        target=active ? 1.12f : 1f;
    }

    void Update()
    {
        if (!icon) return;
        float scale=Mathf.MoveTowards(icon.localScale.x,target,Time.unscaledDeltaTime*1.5f);
        icon.localScale=Vector3.one*scale;
    }
}
