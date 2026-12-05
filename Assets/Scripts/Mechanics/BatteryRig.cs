using System.Collections;
using UnityEngine;

// Baterai Setrum (DESIGN_SYSTEM 6.6). Badan baterai tetap di meja.
// Saat dipegang, kedua capit mengikuti kursor. Saat barang diklik, capit menempel di kedua sisinya.
public class BatteryRig : MonoBehaviour
{
    public Transform red;
    public Transform black;
    public Transform redTerminal;
    public Transform blackTerminal;
    [Tooltip("Titik kabel di pangkal capit. Kalau kosong, kabel menempel di ujung rahang.")]
    public Transform redEnd;
    public Transform blackEnd;
    public LineRenderer redCable;
    public LineRenderer blackCable;
    public LineRenderer zap;
    [Tooltip("Jarak kedua capit saat mengikuti kursor.")]
    public float clampGap=.55f;

    const int CableSegments=14;
    const float CameraOffset=3.5f;

    Vector3 redRest;
    Vector3 blackRest;
    Quaternion redRotation;
    Quaternion blackRotation;
    Vector3 redTarget;
    Vector3 blackTarget;
    bool held;
    bool attached;

    public bool Busy { get; private set; }
    public Vector3 RedTip => red.position;
    public Vector3 BlackTip => black.position;

    void Awake()
    {
        redRest=red.localPosition;
        blackRest=black.localPosition;
        redRotation=red.localRotation;
        blackRotation=black.localRotation;
        redCable.positionCount=blackCable.positionCount=CableSegments;
        zap.enabled=false;
        Release();
    }

    public void SetHeld(bool value)
    {
        held=value;
        if (!held) Release();
    }

    // Kedua capit melayang di dekat kursor.
    public void Hover(Vector3 point,Transform view)
    {
        if (attached) return;
        var lifted=point-view.forward*CameraOffset+view.up*.25f;
        blackTarget=lifted-view.right*clampGap*.5f;
        redTarget=lifted+view.right*clampGap*.5f;
    }

    public IEnumerator Attach(Bounds bounds)
    {
        Busy=attached=true;
        float y=Mathf.Lerp(bounds.min.y,bounds.max.y,.65f);
        blackTarget=new Vector3(bounds.min.x-.02f,y,bounds.center.z);
        redTarget=new Vector3(bounds.max.x+.02f,y,bounds.center.z);
        Sfx.Play(Sfx.Kind.Clink,.6f);
        yield return new WaitForSeconds(.18f);
    }

    // Zap di antara kedua capit. Garisnya kecil, jadi kedipannya tidak mengganggu.
    public IEnumerator Zap(float duration)
    {
        zap.enabled=true;
        zap.positionCount=10;
        Sfx.Play(Sfx.Kind.Zap);
        for (float t=0f;t<duration;t+=.06f)
        {
            var a=black.position;
            var b=red.position;
            for (int i=0;i<zap.positionCount;i++)
            {
                float u=i/(zap.positionCount-1f);
                var jitter=i==0 || i==zap.positionCount-1 ? Vector3.zero : Random.insideUnitSphere*.12f;
                zap.SetPosition(i,Vector3.Lerp(a,b,u)+jitter+Vector3.up*Mathf.Sin(u*Mathf.PI)*.2f);
            }
            if (Random.value<.5f) Effects.Sparks(Random.value<.5f ? a : b,new Color(1f,.9f,.45f),4);
            yield return new WaitForSeconds(.06f);
        }
        zap.enabled=false;
    }

    public void Release()
    {
        attached=Busy=false;
        if (!held)
        {
            redTarget=transform.TransformPoint(redRest);
            blackTarget=transform.TransformPoint(blackRest);
        }
    }

    void LateUpdate()
    {
        float follow=1f-Mathf.Exp(-(attached ? 22f : 16f)*Time.deltaTime);
        if (!held && !attached)
        {
            redTarget=transform.TransformPoint(redRest);
            blackTarget=transform.TransformPoint(blackRest);
        }
        red.position=Vector3.Lerp(red.position,redTarget,follow);
        black.position=Vector3.Lerp(black.position,blackTarget,follow);
        // Model capit menghadap ke bawah (−Y). Saat diam, capit tidur di samping baterai.
        bool active=held || attached;
        red.rotation=Quaternion.Slerp(red.rotation,active ? Quaternion.Euler(0f,0f,-14f) : transform.rotation*redRotation,follow);
        black.rotation=Quaternion.Slerp(black.rotation,active ? Quaternion.Euler(0f,0f,14f) : transform.rotation*blackRotation,follow);
        Cable(redCable,redTerminal.position,redEnd ? redEnd.position : red.position);
        Cable(blackCable,blackTerminal.position,blackEnd ? blackEnd.position : black.position);
    }

    // Kabel melengkung ke bawah seperti tali.
    static void Cable(LineRenderer line,Vector3 from,Vector3 to)
    {
        float sag=Mathf.Clamp(Vector3.Distance(from,to)*.18f,.05f,.8f);
        for (int i=0;i<CableSegments;i++)
        {
            float t=i/(CableSegments-1f);
            line.SetPosition(i,Vector3.Lerp(from,to,t)+Vector3.down*(Mathf.Sin(t*Mathf.PI)*sag));
        }
    }
}
