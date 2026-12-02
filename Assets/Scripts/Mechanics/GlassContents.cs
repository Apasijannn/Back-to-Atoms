using UnityEngine;

// Isi gelas: es batu dan air (DESIGN_SYSTEM 7.4).
// Es mengecil bergiliran, air naik bersamaan, dan es yang tersisa mengapung di permukaan air.
public class GlassContents : MonoBehaviour
{
    [Tooltip("es_1 sampai es_3.")]
    public Transform[] ice;
    [Tooltip("Pivot di dasar air. Tinggi air diatur lewat skala Y.")]
    public Transform water;
    [Tooltip("Tinggi air penuh di dalam gelas, memakai skala Y.")]
    public float fullWater=1f;
    [Range(0f,1f)] public float startMelt;
    [Range(0f,1f)] public float startWater;

    static readonly Vector2[] Windows={ new Vector2(0f,.7f),new Vector2(.15f,.85f),new Vector2(.3f,1f) };

    Vector3[] iceScale;
    Vector3[] icePosition;
    Vector3 waterScale;
    float surface;

    public float Melt { get; private set; }
    public float Water { get; private set; }

    void Awake()
    {
        iceScale=new Vector3[ice.Length];
        icePosition=new Vector3[ice.Length];
        for (int i=0;i<ice.Length;i++)
        {
            iceScale[i]=ice[i].localScale;
            icePosition[i]=ice[i].localPosition;
        }
        if (water) waterScale=water.localScale;
        if (water) surface=water.localPosition.y;
        SetMelt(startMelt);
        SetWater(startWater);
    }

    // 0 berarti es utuh, 1 berarti sudah menjadi segelas air.
    public void SetMelt(float value)
    {
        Melt=Mathf.Clamp01(value);
        SetWater(Melt);
        for (int i=0;i<ice.Length;i++)
        {
            var window=Windows[Mathf.Min(i,Windows.Length-1)];
            float left=1f-Mathf.SmoothStep(0f,1f,Mathf.InverseLerp(window.x,window.y,Melt));
            ice[i].gameObject.SetActive(left>.02f);
            ice[i].localScale=iceScale[i]*left;
            // Es yang mengecil turun mengikuti permukaan air.
            var position=icePosition[i];
            position.y=Mathf.Lerp(surface,icePosition[i].y,.35f+.65f*left);
            ice[i].localPosition=position;
        }
    }

    // 0 berarti gelas kosong, 1 berarti air penuh.
    public void SetWater(float level)
    {
        Water=Mathf.Clamp01(level);
        if (!water) return;
        water.gameObject.SetActive(Water>.01f);
        water.localScale=new Vector3(waterScale.x,waterScale.y*fullWater*Mathf.Max(Water,.001f)/Mathf.Max(fullWater,.001f),waterScale.z);
    }
}
