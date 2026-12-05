using TMPro;
using UnityEngine;

// Blender di meja. Tutupnya bisa digeser, dan tombolnya menyalakan atau mematikan blender.
public class BlenderMachine : MonoBehaviour
{
    public enum Part { Body, Glass, Lid, Button }

    // Tutup sudah terangkat penuh pada 10% awal gerakan geser.
    const float LiftPortion=.1f;

    public Transform glass;
    public Transform lid;
    public Transform blade;
    public Transform button;
    public TMP_Text status;

    [Header("Lid")]
    [Tooltip("Lid travel direction in the Blender's local space.")]
    public Vector3 lidDirection=Vector3.left;
    [Tooltip("Travel distance relative to lid width.")]
    [Range(.1f,1f)] public float lidOpenRatio=.5f;
    [Min(.05f)] public float lidTime=.25f;

    [Header("Button")]
    [Tooltip("Button travel vector in the Blender's local space.")]
    public Vector3 pressOffset;
    [Min(.01f)] public float pressTime=.12f;

    [Header("Blade")]
    [Tooltip("Rotation speed in degrees per second.")]
    public float spinSpeed=1080f;
    [Min(.05f)] public float spinUpTime=.4f;

    public Color onColor=new Color(.18f,.55f,.34f);
    public Color offColor=new Color(.184f,.227f,.251f);

    public bool IsOn { get; private set; }
    // 0 berarti tertutup, 1 berarti terbuka sebagian sesuai lidOpenRatio.
    public float LidOpen { get; private set; }
    public float SpinSpeed { get; private set; }
    public float LidDistance { get; private set; }
    public float SpinPower => spinSpeed==0f ? 0f : Mathf.Abs(SpinSpeed/spinSpeed);
    // Blender hanya bekerja saat tutupnya rapat.
    public bool Running => IsOn && LidOpen<=0f && !holdOpen;
    // Tengah celah saat tutup terbuka, setinggi bibir gelas.
    public Vector3 OpeningPoint { get; private set; }
    public BlenderContents Contents { get; private set; }
    public Vector3 LidWorldDirection => transform.TransformDirection(lidDirection).normalized;

    Vector3 lidClosed;
    Vector3 buttonUp;
    Quaternion bladeStart;
    float lidLift;
    float lidTarget;
    float press;
    float angle;
    bool draggingLid;
    bool holdOpen;
    Bounds area;

    void Awake()
    {
        Contents=GetComponent<BlenderContents>();
        lidClosed=transform.InverseTransformPoint(lid.position);
        buttonUp=transform.InverseTransformPoint(button.position);
        bladeStart=Quaternion.Inverse(transform.rotation)*blade.rotation;

        // Tutup menutupi bibir gelas, jadi harus diangkat dulu supaya tidak menembus kaca saat digeser.
        var lidBounds=lid.GetComponent<Renderer>().bounds;
        var direction=LidWorldDirection;
        float lidWidth=Mathf.Abs(direction.x)*lidBounds.size.x+Mathf.Abs(direction.z)*lidBounds.size.z;
        LidDistance=lidOpenRatio*lidWidth;
        area=glass.GetComponent<Renderer>().bounds;
        lidLift=Mathf.Max(0f,area.max.y-lidBounds.min.y)+.01f;
        var opening=lidBounds.center-direction*((lidWidth-LidDistance)*.5f);
        OpeningPoint=new Vector3(opening.x,area.max.y,opening.z);
        // Area untuk menaruh barang: dari alas sampai sedikit di atas tutup.
        area.Encapsulate(lidBounds);
        area.Encapsulate(new Vector3(transform.position.x,transform.position.y,transform.position.z));
        area.Encapsulate(area.max+Vector3.up*.6f);
        UpdateStatus();
    }

    public Part PartOf(Collider hit)
    {
        if (hit.transform==button) return Part.Button;
        if (hit.transform==lid) return Part.Lid;
        return hit.transform==glass ? Part.Glass : Part.Body;
    }

    public bool Contains(Ray ray) => area.IntersectRay(ray);

    // Blender digeser di meja. Posisi yang disimpan dalam koordinat dunia ikut bergeser.
    public void MoveBy(Vector3 distance)
    {
        transform.position+=distance;
        area.center+=distance;
        OpeningPoint+=distance;
        Contents.Shift(distance);
    }

    // Dipakai saat barang masuk atau keluar. Selama itu, tutup tidak bisa digeser pemain.
    public void HoldLidOpen(bool hold)
    {
        holdOpen=hold;
        if (hold) draggingLid=false;
    }

    public void CloseLid() { lidTarget=0f; }

    public void TurnOff()
    {
        IsOn=false;
        UpdateStatus();
    }

    public void Toggle()
    {
        IsOn=!IsOn;
        Sfx.Play(Sfx.Kind.Click);
        // Saat dinyalakan, tutup otomatis menutup dan terkunci.
        if (IsOn)
        {
            draggingLid=false;
            lidTarget=0f;
        }
        UpdateStatus();
    }

    public void ToggleLid()
    {
        draggingLid=false;
        if (!IsOn && !holdOpen) lidTarget=lidTarget>.5f ? 0f : 1f;
    }

    public void DragLid(float amount)
    {
        if (IsOn || holdOpen) return;
        draggingLid=true;
        LidOpen=lidTarget=Mathf.Clamp01(amount);
    }

    // Saat dilepas, tutup bergerak ke posisi terdekat.
    public void ReleaseLid()
    {
        if (!draggingLid) return;
        draggingLid=false;
        lidTarget=LidOpen>.4f ? 1f : 0f;
    }

    void Update()
    {
        // Kalau dibuka otomatis, tutup menunggu sampai mata pisau berhenti.
        float target=!holdOpen ? lidTarget : SpinSpeed==0f ? 1f : LidOpen;
        if (!draggingLid) LidOpen=Mathf.MoveTowards(LidOpen,target,Time.deltaTime/lidTime);
        float lift=lidLift*Mathf.Clamp01(LidOpen/LiftPortion);
        lid.position=transform.TransformPoint(lidClosed)+Vector3.up*lift+LidWorldDirection*(LidDistance*LidOpen);

        press=Mathf.MoveTowards(press,IsOn ? 1f : 0f,Time.deltaTime/pressTime);
        button.position=transform.TransformPoint(buttonUp+pressOffset*Mathf.SmoothStep(0f,1f,press));

        // Mata pisau baru berputar setelah tutup rapat.
        float targetSpeed=Running ? spinSpeed : 0f;
        SpinSpeed=Mathf.MoveTowards(SpinSpeed,targetSpeed,Mathf.Abs(spinSpeed)*Time.deltaTime/spinUpTime);
        angle=Mathf.Repeat(angle+SpinSpeed*Time.deltaTime,360f);
        blade.rotation=transform.rotation*Quaternion.AngleAxis(angle,Vector3.up)*bladeStart;
        Sfx.Loop(Sfx.Kind.Blender,SpinPower>.3f);
    }

    void OnDestroy() { Sfx.Loop(Sfx.Kind.Blender,false); }

    void UpdateStatus()
    {
        if (!status) return;
        status.text=IsOn ? "ON" : "OFF";
        status.color=IsOn ? onColor : offColor;
    }
}
