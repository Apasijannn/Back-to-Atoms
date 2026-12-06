using System.Collections;
using UnityEngine;

// Tempat sampah di meja, di samping talenan. Barang yang diseret ke atasnya dibuang.
// Posisi, ukuran, dan warnanya diatur langsung di scene. Tutup berputar di sumbu X engselnya.
public sealed class TrashDropZone : MonoBehaviour
{
    // Nama engsel tutup di model tempat sampah.
    public const string HingeName="Engsel tutup";

    [Tooltip("Engsel tutup. Tutup terbuka dengan berputar di sumbu X engsel ini.")]
    public Transform lid;
    [Tooltip("Sudut tutup saat terbuka penuh.")]
    public float lidAngle=75f;
    [Tooltip("Tinggi area di atas mulut tempat sampah yang masih dihitung sebagai membuang barang.")]
    public float dropHeight=1.2f;

    Camera view;
    Bounds area;
    bool aiming;
    bool receiving;
    float lidOpen;
    float lidSpeed;

    // Titik di atas tengah mulut tempat sampah.
    public Vector3 Mouth => transform.TransformPoint(new Vector3(0f,transform.InverseTransformPoint(lid.position).y,0f))+Vector3.up*.35f;

    public void Initialize(Camera camera)
    {
        view=camera;
        if (!lid) lid=transform.Find(HingeName);
        // Area membuang barang: badan tempat sampah dan ruang di atas mulutnya.
        bool first=true;
        foreach (var part in GetComponentsInChildren<Renderer>())
        {
            if (first) area=part.bounds;
            else area.Encapsulate(part.bounds);
            first=false;
        }
        area.Encapsulate(area.max+Vector3.up*dropHeight);
    }

    public bool Contains(Vector2 pointer) => view && !receiving && area.IntersectRay(view.ScreenPointToRay(pointer));

    public void SetAiming(bool value) => aiming=value;

    public void Drop(Item item) => StartCoroutine(Discard(item));

    IEnumerator Discard(Item item)
    {
        receiving=true;
        item.Table.Busy=true;
        var from=item.transform.position;
        var startScale=item.Table.Squash;
        var inside=transform.TransformPoint(Vector3.up*.3f);
        for (float t=0f;t<1f && item;t+=Time.unscaledDeltaTime/.24f)
        {
            item.transform.position=Vector3.Lerp(from,inside,t*t);
            item.Table.Squash=Vector3.Lerp(startScale,startScale*.12f,t);
            yield return null;
        }
        if (item) item.Remove();
        receiving=false;
        Sfx.Play(Sfx.Kind.Soft);
    }

    void LateUpdate()
    {
        if (!lid) return;
        float target=aiming || receiving ? 1f : 0f;
        float dt=Mathf.Min(Time.unscaledDeltaTime,1f/30f);
        // Tutup seperti pegas: terbuka sedikit melewati batas, lalu menutup dan memantul pelan.
        lidSpeed+=((target-lidOpen)*260f-lidSpeed*16f)*dt;
        lidOpen+=lidSpeed*dt;
        if (lidOpen<0f)
        {
            if (lidSpeed<-2.5f) Sfx.Play(Sfx.Kind.Soft,Mathf.Clamp01(-lidSpeed/12f)*.5f);
            lidOpen=0f;
            lidSpeed=-lidSpeed*.3f;
        }
        lid.localRotation=Quaternion.Euler(lidAngle*lidOpen,0f,0f);
    }
}
