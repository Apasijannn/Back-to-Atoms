using UnityEngine;

// Satu berkas cahaya palsu. Posisi objek ini adalah ujung berkas yang menyentuh meja,
// dan berkasnya selalu mengikuti arah lampu. Geser objek ini untuk memindah berkas,
// putar lampu directional untuk mengubah arahnya.
[ExecuteAlways]
public class LightBeam : MonoBehaviour
{
    [Tooltip("Lampu yang diikuti. Kosong = lampu directional pertama di scene.")]
    public Light source;
    [Tooltip("Bidang berkas (Quad dengan material Urai/Light Beam).")]
    public Transform beam;
    [Tooltip("Panjang berkas, dari meja ke arah lampu.")]
    public float length=9f;
    [Tooltip("Lebar berkas.")]
    public float width=1.2f;

    Vector3 lastDirection,lastView,lastPosition;
    float lastLength,lastWidth;

    void OnEnable() => Align(true);
    void LateUpdate() => Align(false);

    void Align(bool force)
    {
        if (!beam) return;
        if (!source) source=FindDirectional();
        if (!source) return;
        var direction=source.transform.forward;
        var view=Camera.main ? Camera.main.transform.forward : Vector3.forward;
        if (!force && direction==lastDirection && view==lastView && transform.position==lastPosition && length==lastLength && width==lastWidth) return;
        lastDirection=direction;
        lastView=view;
        lastPosition=transform.position;
        lastLength=length;
        lastWidth=width;

        // Bidang berkas memuat arah cahaya, dan sebisa mungkin menghadap kamera supaya tidak terlihat tipis.
        var normal=Vector3.ProjectOnPlane(view,direction);
        if (normal.sqrMagnitude<.0001f) normal=Vector3.ProjectOnPlane(Vector3.forward,direction);
        // Sumbu Y lokal quad searah cahaya, jadi UV y = 1 di ujung yang menyentuh meja.
        beam.SetPositionAndRotation(transform.position-direction*length*.5f,Quaternion.LookRotation(normal.normalized,direction));
        var parentScale=transform.lossyScale;
        beam.localScale=new Vector3(width/Mathf.Max(parentScale.x,.0001f),length/Mathf.Max(parentScale.y,.0001f),1f);
    }

    static Light FindDirectional()
    {
        foreach (var light in Object.FindObjectsByType<Light>(FindObjectsSortMode.None))
            if (light.type==LightType.Directional) return light;
        return null;
    }
}
