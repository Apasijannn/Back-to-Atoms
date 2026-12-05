using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Alat di meja. Pivot-nya ada di gagang, sedangkan Tip adalah ujung yang mengikuti kursor.
public class TableTool : MonoBehaviour
{
    // Alat yang dipegang digeser mendekati kamera supaya selalu terlihat di depan barang. Lihat Follow.
    const float CameraOffset=4f;

    public ToolType type;
    public Transform tip;
    public ParticleSystem flame;
    [Tooltip("Kemiringan alat saat dipegang.")]
    public float heldAngle;
    [Tooltip("Jarak ujung alat dari kursor: kanan dan atas.")]
    public Vector2 tipOffset;

    public bool Held { get; private set; }
    public BatteryRig Battery { get; private set; }
    // Tempat dan arah alat di meja saat tidak dipegang.
    public Vector3 RestPosition => restPosition;
    public Quaternion RestRotation => restRotation;
    // Alat sudah diam di tempatnya di meja. Badan baterai tetap di meja walaupun capitnya dipegang.
    public bool Resting => (!Held || Battery) && landing==null && (transform.position-restPosition).sqrMagnitude<.0001f;

    // Ukuran asli alat. Alat yang dipegang diperkecil, lihat Follow.
    public Vector3 RestScale => restScale;

    Vector3 restPosition;
    Quaternion restRotation;
    Vector3 restScale;
    Vector3 lastTarget;
    float tilt;
    float swing;
    Coroutine swingRoutine;
    Coroutine landing;

    void Awake()
    {
        Battery=GetComponent<BatteryRig>();
        restPosition=transform.position;
        restRotation=transform.rotation;
        restScale=transform.localScale;
        // Api ikut mengecil bersama blowtorch yang dipegang.
        if (flame)
        {
            var main=flame.main;
            main.scalingMode=ParticleSystemScalingMode.Hierarchy;
        }
        SetFlame(false);
    }

    public void PickUp()
    {
        StopLanding();
        lastTarget=transform.position;
        SetHeld(true);
    }

    public void PutDown()
    {
        StopLanding();
        SetFlame(false);
        SetHeld(false);
        transform.SetPositionAndRotation(restPosition,restRotation);
        transform.localScale=restScale;
    }

    // Alat dilepas dari tangan, lalu turun dan jatuh ke tempat barunya di meja.
    public void Land(Vector3 position)
    {
        StopLanding();
        SetFlame(false);
        SetHeld(false);
        restPosition=position;
        landing=StartCoroutine(LandRoutine());
    }

    IEnumerator LandRoutine()
    {
        var fromPosition=transform.position;
        var fromRotation=transform.rotation;
        var fromScale=transform.localScale;
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/.25f);
            // Makin cepat menjelang meja, seperti jatuh.
            float fall=t*t;
            transform.SetPositionAndRotation(Vector3.Lerp(fromPosition,restPosition,fall),Quaternion.Slerp(fromRotation,restRotation,fall));
            transform.localScale=Vector3.Lerp(fromScale,restScale,fall);
            yield return null;
        }
        landing=null;
    }

    void StopLanding()
    {
        if (landing==null) return;
        StopCoroutine(landing);
        landing=null;
    }

    // Tapak benda di meja, dari collider yang menyala. Barang di dalamnya, misalnya isi blender, tidak ikut.
    public static bool Footprint(Transform root,out Bounds bounds)
    {
        bounds=default;
        bool found=false;
        foreach (var part in root.GetComponentsInChildren<Collider>())
        {
            if (!part.enabled || part.GetComponentInParent<TableItem>()) continue;
            if (found) bounds.Encapsulate(part.bounds);
            else bounds=part.bounds;
            found=true;
        }
        return found;
    }

    // Tempat alat di meja, misalnya saat alat baru dimunculkan dari tombolnya atau digeser pemain.
    public void SetRest(Vector3 position)
    {
        restPosition=position;
        if (Held) return;
        StopLanding();
        transform.SetPositionAndRotation(position,restRotation);
        transform.localScale=restScale;
    }

    void SetHeld(bool held)
    {
        Held=held;
        tilt=0f;
        if (Battery) Battery.SetHeld(held);
        // Badan baterai tetap di meja, jadi collider-nya tidak perlu dimatikan.
        else foreach (var part in GetComponentsInChildren<Collider>()) part.enabled=!held;
        // Tanpa efek sorot: warna alat tetap sama saat dipegang.
        if (!Battery)
            foreach (var part in GetComponentsInChildren<MeshRenderer>()) part.shadowCastingMode=held ? ShadowCastingMode.Off : ShadowCastingMode.On;
    }

    public void Follow(Vector3 target,Camera camera)
    {
        var view=camera.transform;
        if (Battery)
        {
            Battery.Hover(target,view);
            return;
        }
        float speed=Time.deltaTime>0f ? Vector3.Dot(target-lastTarget,view.right)/Time.deltaTime : 0f;
        lastTarget=target;
        tilt=Mathf.Lerp(tilt,Mathf.Clamp(-speed*1.2f,-10f,10f),1f-Mathf.Exp(-12f*Time.deltaTime));
        var rotation=view.rotation*Quaternion.Euler(0f,0f,heldAngle+tilt);
        // Tempat ujung alat kalau alat berada tepat di titik yang ditunjuk kursor.
        var tipPosition=target+view.right*tipOffset.x+view.up*tipOffset.y;
        float scale=1f;
        if (camera.orthographic) tipPosition-=view.forward*CameraOffset;
        else
        {
            // Kamera perspektif: alat didekatkan ke kamera di sepanjang garis pandang, lalu diperkecil dengan perbandingan yang sama.
            // Di layar ukuran dan tempatnya sama dengan alat di titik kursor, tetapi alat tetap tergambar di depan barang.
            float depth=Vector3.Dot(tipPosition-view.position,view.forward);
            scale=Mathf.Max(.2f,(depth-CameraOffset)/depth);
            tipPosition=view.position+(tipPosition-view.position)*scale;
        }
        transform.localScale=restScale*scale;
        var tipLocal=Vector3.Scale(transform.InverseTransformPoint(tip.position),transform.lossyScale);
        // Ayunan ditambahkan terakhir supaya porosnya tetap di gagang.
        transform.SetPositionAndRotation(tipPosition-rotation*tipLocal,rotation*Quaternion.Euler(0f,0f,swing));
    }

    public void Swing()
    {
        if (swingRoutine!=null) StopCoroutine(swingRoutine);
        swingRoutine=StartCoroutine(SwingRoutine());
    }

    IEnumerator SwingRoutine()
    {
        for (float t=0f;t<1f;t+=Time.deltaTime/.2f)
        {
            swing=12f*Mathf.Sin(t*Mathf.PI);
            yield return null;
        }
        swing=0f;
        swingRoutine=null;
    }

    public void SetFlame(bool on)
    {
        if (!flame) return;
        var emission=flame.emission;
        emission.enabled=on;
        if (on && !flame.isPlaying) flame.Play();
        Sfx.Loop(Sfx.Kind.Torch,on);
    }

    void OnDestroy()
    {
        if (flame) Sfx.Loop(Sfx.Kind.Torch,false);
    }
}
