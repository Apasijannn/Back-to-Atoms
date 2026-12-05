using System;
using System.Collections;
using UnityEngine;

// Isi blender: barang masuk, hancur, lalu hasilnya keluar ke meja.
[RequireComponent(typeof(BlenderMachine))]
public class BlenderContents : MonoBehaviour
{
    enum Phase { Empty, Entering, Inside, Leaving }

    // Barang diganti dengan hasilnya di tengah proses.
    const float ChangePoint=.5f;
    // Tinggi barang dari bibir gelas sebelum masuk dan setelah keluar.
    const float OpeningHeight=.4f;

    [Tooltip("Base position for items in the jar, just above the blade.")]
    public Transform holder;
    [Tooltip("Slurry or powder fill with its pivot at the base.")]
    public Transform fill;
    [Tooltip("Mound on top of the fill. Visible for powder only.")]
    public GameObject mound;
    public ParticleSystem chips;
    [Tooltip("Material for the jar fill. Its color follows the result.")]
    public Material fillMaterial;

    [Header("Blending")]
    [Tooltip("Time to complete blending, in seconds.")]
    [Min(.1f)] public float blendTime=1.6f;
    [Tooltip("Maximum item size inside the jar. Keep it smaller than the lid opening.")]
    [Min(.1f)] public float itemSize=.5f;
    [Tooltip("Size of the fragment cluster inside the jar.")]
    [Min(.1f)] public float fragmentsSize=.56f;
    [Min(0f)] public float slurryHeight=.5f;
    [Min(0f)] public float powderHeight=.3f;
    [Tooltip("Blender vibration distance.")]
    [Min(0f)] public float vibration=.018f;

    public TableItem Item { get; private set; }
    // 0–1. Progres tidak turun saat blender dimatikan.
    public float Progress { get; private set; }
    public bool IsEmpty => phase==Phase.Empty;
    public bool CanTakeOut => phase==Phase.Inside && Progress<=0f && !machine.IsOn;
    // Titik bawah barang saat ditahan di atas celah tutup.
    public Vector3 HoverPoint => machine.OpeningPoint+Vector3.up*OpeningHeight;

    BlenderMachine machine;
    Phase phase;
    Outcome outcome;
    string sourceId;
    Color color=Color.white;
    Form form;
    Material fillInstance;
    FragmentGroup fragments;
    Transform home;
    Quaternion itemRotation;
    Vector3 startPosition;
    Vector3 statusPosition;
    Vector3 holderStart;
    Vector3 fillScale;
    Vector3 rest;
    float scale;
    float angle;
    float level;
    bool changed;
    bool aiming;

    // Bubur dan serbuk baru menjadi barang setelah keluar. Di dalam gelas, yang terlihat hanya isinya.
    bool Transforms => outcome!=null && outcome.change==Change.Swap;
    bool UsesFill => changed && (form==Form.Slurry || form==Form.Powder || form==Form.Liquid);

    void Awake()
    {
        machine=GetComponent<BlenderMachine>();
        startPosition=transform.position;
        statusPosition=machine.status.transform.position;
        holderStart=holder.localPosition;
        fillScale=fill.localScale;
        fill.gameObject.SetActive(false);
        if (fillMaterial)
        {
            fillInstance=new Material(fillMaterial);
            foreach (var part in fill.GetComponentsInChildren<Renderer>(true)) part.sharedMaterial=fillInstance;
        }
        SetChips(0f);
    }

    // Dipanggil saat blender digeser, karena kedua posisi ini disimpan dalam koordinat dunia.
    public void Shift(Vector3 distance)
    {
        startPosition+=distance;
        statusPosition+=distance;
    }

    // Hasilnya null kalau barang bisa masuk.
    public string RejectReason(TableItem item)
    {
        if (phase!=Phase.Empty) return "The Blender still has something inside";
        if (machine.IsOn) return "Turn off the Blender first";
        if (!item.Item || item.Item.Def==null) return "The box is too big for the Blender";
        var rule=Catalog.Rule(item.Item.Def,ToolType.Blender);
        return rule.change==Change.Reject ? rule.message : null;
    }

    // Tutup terbuka saat barang didekatkan, lalu kembali ke posisi semula kalau barangnya menjauh.
    public void SetAiming(bool value)
    {
        if (aiming==value) return;
        aiming=value;
        if (phase==Phase.Empty) machine.HoldLidOpen(value);
    }

    public void Insert(TableItem item)
    {
        outcome=Catalog.Rule(item.Item.Def,ToolType.Blender);
        sourceId=item.Item.id;
        color=item.Item.Def.color;
        form=Form.Solid;
        home=item.transform.parent;
        itemRotation=item.transform.rotation;
        Progress=0f;
        angle=0f;
        changed=false;
        aiming=false;
        phase=Phase.Entering;
        PlaceInHolder(item,itemSize);
        StartCoroutine(Enter());
    }

    public void TakeOut()
    {
        if (CanTakeOut) StartCoroutine(Leave());
    }

    // Isi blender dihapus, misalnya saat tombol Ulangi diklik.
    public void Clear()
    {
        StopAllCoroutines();
        // Saat naik keluar, barang bukan lagi Item, tetapi masih ada di Holder.
        foreach (Transform child in holder) Destroy(child.gameObject);
        Item=null;
        fragments=null;
        Progress=0f;
        changed=false;
        aiming=false;
        if (phase!=Phase.Empty)
        {
            machine.TurnOff();
            machine.CloseLid();
        }
        phase=Phase.Empty;
        machine.HoldLidOpen(false);
    }

    void PlaceInHolder(TableItem item,float size)
    {
        Item=item;
        fragments=item.GetComponent<FragmentGroup>();
        item.Busy=true;
        item.Hovered=false;
        SetColliders(item,false);
        var blendResult=item.GetComponent<BlendResult>();
        if (blendResult) blendResult.ShowContainer(false);

        // Holder diletakkan di tengah barang, jadi barang berputar dan mengecil dari tengahnya.
        var bounds=item.Bounds;
        holder.gameObject.SetActive(true);
        holder.localScale=Vector3.one;
        holder.localRotation=Quaternion.identity;
        holder.position=bounds.center;
        item.transform.SetParent(holder,true);
        scale=Mathf.Min(1f,size/Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z));
        rest=holderStart+Vector3.up*(bounds.extents.y*scale);
    }

    IEnumerator Enter()
    {
        machine.HoldLidOpen(true);
        while (machine.LidOpen<1f) yield return null;
        var start=holder.position;
        var top=HoverPoint;
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/.2f);
            float smooth=Mathf.SmoothStep(0f,1f,t);
            holder.position=Vector3.Lerp(start,top,smooth);
            holder.localScale=Vector3.one*Mathf.Lerp(1f,scale,smooth);
            yield return null;
        }
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/.3f);
            holder.position=Fall(top,transform.TransformPoint(rest),t);
            yield return null;
        }
        phase=Phase.Inside;
        machine.CloseLid();
        machine.HoldLidOpen(false);
    }

    IEnumerator Leave()
    {
        phase=Phase.Leaving;
        // Tutup baru terbuka setelah mata pisau berhenti.
        machine.HoldLidOpen(true);
        while (machine.LidOpen<1f) yield return null;

        var item=Item;
        var top=HoverPoint;
        float startSize=.2f;
        bool visible=!UsesFill;
        Item=null;
        if (visible)
        {
            var bottom=holder.position;
            startSize=holder.localScale.x;
            for (float t=0f;t<1f;)
            {
                t=Mathf.Min(1f,t+Time.deltaTime/.3f);
                holder.position=Fall(top,bottom,1f-t);
                yield return null;
            }
        }
        Release(item,top,startSize,changed && !Transforms);
        yield return new WaitForSeconds(.35f);
        Progress=0f;
        changed=false;
        phase=Phase.Empty;
        machine.CloseLid();
        machine.HoldLidOpen(false);
    }

    // Barang turun dulu, baru bergeser ke tengah, supaya tidak menembus tutup yang terbuka sebagian.
    static Vector3 Fall(Vector3 top,Vector3 bottom,float t)
    {
        var position=Vector3.Lerp(top,bottom,t*t*t*t);
        position.y=Mathf.Lerp(top.y,bottom.y,t*t);
        return position;
    }

    void Release(TableItem item,Vector3 from,float startSize,bool unchanged)
    {
        if (fragments) fragments.Stir=0f;
        fragments=null;
        item.transform.SetParent(home,false);
        item.transform.rotation=itemRotation;
        var blendResult=item.GetComponent<BlendResult>();
        if (blendResult) blendResult.ShowContainer(true);
        SetColliders(item,true);
        // Barang mendarat di kanan blender. Kalau kanan blender sudah melewati area barang, barang mendarat di kirinya.
        // Blender ikut dihindari saat mencari tempat kosong, jadi hasilnya tidak muncul di dalam badan blender.
        var area=TableItem.TableArea;
        var spot=startPosition;
        if (TableTool.Footprint(machine.transform,out var body))
        {
            const float side=.7f;
            spot=new Vector3(body.max.x+side,0f,body.center.z);
            if (spot.x>area.xMax-side*.5f) spot.x=body.min.x-side;
        }
        item.transform.position=new Vector3(Mathf.Clamp(spot.x,area.xMin,area.xMax),0f,Mathf.Clamp(spot.z,area.yMin,area.yMax));
        // Kartu unsur baru muncul setelah hasilnya mendarat di meja.
        var result=item.Item;
        item.HopTo(from,item.FreeSpot(item.transform.position),startSize,
            onLanded: () =>
            {
                if (!result) return;
                if (unchanged) Interactions.Instance.ReportUnchanged(result,ToolType.Blender);
                if (result.DeferAnnounce) result.Announce();
            });
    }

    static void SetColliders(TableItem item,bool active)
    {
        foreach (var part in item.GetComponentsInChildren<Collider>(true)) part.enabled=active;
    }

    void Update()
    {
        if (phase==Phase.Inside && machine.Running)
        {
            Progress=Mathf.Min(1f,Progress+Time.deltaTime/blendTime);
            if (!changed && Progress>=ChangePoint) ChangeItem();
            if (Progress>=1f)
            {
                machine.TurnOff();
                StartCoroutine(Leave());
            }
        }

        bool inside=Item && phase!=Phase.Entering;
        float power=inside ? machine.SpinPower : 0f;
        if (inside) MoveItem(power);
        SetChips(phase==Phase.Inside ? power : 0f);
        UpdateFill(power);

        // Badan blender bergetar, tetapi teks statusnya tetap diam.
        float time=Time.time*70f;
        transform.position=startPosition+new Vector3(Mathf.Sin(time),0f,Mathf.Sin(time*1.3f))*(vibration*power);
        machine.status.transform.position=statusPosition;
    }

    // Saat mata pisau melambat, semua gerakan ikut mengecil sampai barang diam.
    void MoveItem(float power)
    {
        angle=Mathf.Repeat(angle+power*900f*Time.deltaTime,360f);
        float radians=angle*Mathf.Deg2Rad;
        float bounce=Mathf.Abs(Mathf.Sin(Time.time*17f));
        holder.localPosition=rest+new Vector3(Mathf.Cos(radians)*.06f,bounce*.14f,Mathf.Sin(radians)*.06f)*power;
        holder.localRotation=Quaternion.Euler(0f,angle,0f)*Quaternion.Euler(12f*power,0f,8f*power);
        if (fragments) fragments.Stir=power;

        // Barang terkikis sedikit demi sedikit sebelum hancur.
        bool crushing=!changed && Transforms;
        float bite=crushing ? Mathf.SmoothStep(0f,1f,Progress/ChangePoint) : 0f;
        float squash=crushing ? Mathf.Sin(Time.time*38f)*.12f*power : 0f;
        holder.localScale=new Vector3(1f+squash,1f-squash,1f+squash)*(scale*Mathf.Lerp(1f,.45f,bite));
    }

    void ChangeItem()
    {
        changed=true;
        if (!Transforms) return;
        var next=Interactions.Instance.Spawn(outcome.becomes,holder.position,Item.Item);
        if (!next) return;
        if (outcome.tint) next.Tint(color);
        next.DeferAnnounce=true;
        chips.Emit(30);
        Item.Item.Remove();
        var def=next.Def;
        form=def.form;
        if (!outcome.tint) color=def.color;
        itemRotation=next.transform.rotation;
        PlaceInHolder(next.Table,fragmentsSize);
        if (!UsesFill) return;
        if (fillInstance) fillInstance.SetColor("_BaseColor",color);
        mound.SetActive(form==Form.Powder);
        holder.gameObject.SetActive(false);
    }

    void UpdateFill(float power)
    {
        bool filling=UsesFill && Item;
        level=filling ? Mathf.SmoothStep(0f,1f,(Progress-ChangePoint)/.35f) : Mathf.MoveTowards(level,0f,Time.deltaTime/.25f);
        fill.gameObject.SetActive(level>0f);
        if (level<=0f) return;
        bool slurry=form!=Form.Powder;
        // Bubur bergelombang, sedangkan serbuk hanya bergetar.
        float wave=slurry ? Mathf.Sin(Time.time*16f)*.16f : Mathf.Sin(Time.time*45f)*.05f;
        float height=(slurry ? slurryHeight : powderHeight)*level*(1f+wave*power);
        fill.localScale=new Vector3(fillScale.x,height,fillScale.z);
    }

    // Serpihan memakai warna hasilnya. Serbuk memakai butiran kecil yang lebih banyak.
    void SetChips(float power)
    {
        var emission=chips.emission;
        bool active=power>.2f && Transforms;
        bool powder=form==Form.Powder || (!changed && Catalog.Get(outcome?.becomes)?.form==Form.Powder);
        emission.rateOverTime=active ? (powder ? 160f : 70f) : 0f;
        if (!active) return;
        var main=chips.main;
        main.startColor=color;
        main.startSize=powder ? new ParticleSystem.MinMaxCurve(.02f,.05f) : new ParticleSystem.MinMaxCurve(.05f,.11f);
    }
}
