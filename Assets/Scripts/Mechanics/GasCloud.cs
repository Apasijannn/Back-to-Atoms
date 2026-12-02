using UnityEngine;

// Gas dan nyala (DESIGN_SYSTEM 7.7). Gumpalan bola yang mengapung, bukan tabung.
// Gas hasil akhir naik pelan, lalu mengecil sampai hilang. Gas yang masih bisa diproses tetap jadi barang.
[RequireComponent(typeof(Item))]
public class GasCloud : MonoBehaviour
{
    public Transform[] puffs;
    public bool flame;
    [Min(.5f)] public float life=3f;
    public float hover=.55f;

    Vector3[] homes;
    Vector3[] scales;
    Item item;
    float age;
    bool fleeting;
    HeatFx glow;

    void Awake()
    {
        item=GetComponent<Item>();
        homes=new Vector3[puffs.Length];
        scales=new Vector3[puffs.Length];
        for (int i=0;i<puffs.Length;i++)
        {
            homes[i]=puffs[i].localPosition;
            scales[i]=puffs[i].localScale;
        }
    }

    void Start()
    {
        var def=item.Def;
        fleeting=def!=null && def.fleeting;
        // Gas hasil akhir tidak bisa digeser.
        if (fleeting)
        {
            foreach (var part in GetComponentsInChildren<Collider>()) part.enabled=false;
            item.Table.Solid=false;
        }
        if (flame)
        {
            glow=HeatFx.On(item);
            glow.SetGlowColor(def!=null ? def.color : Color.white);
            Effects.Flash(transform.position+Vector3.up*hover,def!=null ? def.color : Color.white);
        }
        Sfx.Play(flame ? Sfx.Kind.Pop : Sfx.Kind.Whoosh,.7f);
    }

    void Update()
    {
        age+=Time.deltaTime;
        float grow=Mathf.SmoothStep(0f,1f,age/.35f);
        float fade=fleeting ? 1f-Mathf.SmoothStep(life-.9f,life,age) : 1f;
        float rise=fleeting ? age*.22f : Mathf.Sin(age*1.1f)*.05f;
        for (int i=0;i<puffs.Length;i++)
        {
            float t=age*(flame ? 2.2f : 1.2f)+i*1.7f;
            var drift=new Vector3(Mathf.Sin(t),Mathf.Sin(t*1.3f)*.6f,Mathf.Cos(t*.8f))*(flame ? .03f : .06f);
            puffs[i].localPosition=homes[i]+drift+Vector3.up*(hover+rise);
            // Nyala berdenyut pelan, di bawah 3 kali per detik.
            float pulse=flame ? 1f+.12f*Mathf.Sin(age*Mathf.PI*2f*1.6f+i) : 1f+.06f*Mathf.Sin(t*1.5f);
            puffs[i].localScale=scales[i]*(grow*fade*pulse);
        }
        if (glow) glow.Glow=(.25f+.15f*Mathf.Sin(age*Mathf.PI*2f*1.4f))*fade;
        if (flame && Random.value<Time.deltaTime*6f*fade)
            Effects.Sparkle(transform.position+Vector3.up*(hover+rise)+Random.insideUnitSphere*.25f,2);
        if (fleeting && age>=life) item.Remove();
    }
}
