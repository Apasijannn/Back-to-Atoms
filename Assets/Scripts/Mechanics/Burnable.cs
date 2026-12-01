using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Reaksi barang terhadap blowtorch. Materialnya harus memakai shader Urai/Item Toon.
[RequireComponent(typeof(TableItem))]
public class Burnable : MonoBehaviour
{
    // Ash: gosong, lalu menjadi abu. Char: gosong dan bentuknya tetap. Glow: berpijar, lalu dingin.
    public enum Result { Ash, Char, Glow }

    static readonly int CharId=Shader.PropertyToID("_Char");
    static readonly int HeatId=Shader.PropertyToID("_Heat");
    static readonly int CenterId=Shader.PropertyToID("_BurnCenter");
    static readonly int RadiusId=Shader.PropertyToID("_BurnRadius");

    public Result result=Result.Ash;
    [Tooltip("Lama pemanasan sampai selesai (detik).")]
    [Min(.1f)] public float burnTime=1.8f;
    public TableItem ashPrefab;
    public ParticleSystem smokePrefab;

    public float Progress { get; private set; }

    readonly List<Material> materials=new List<Material>();
    readonly List<Transform> owners=new List<Transform>();
    TableItem item;
    ParticleSystem smoke;
    bool started;
    float heat;
    float reach;
    int lastHeated=-10;

    void Awake() { item=GetComponent<TableItem>(); }

    // Dipanggil setiap frame selama terkena api. Hasilnya true saat satu tahap baru selesai.
    public bool Heat(Vector3 point,float deltaTime)
    {
        if (item.Busy) return false;
        if (!started) CreateMaterials();
        // Titik api pertama tetap dipakai sampai selesai supaya pola gosongnya tidak melompat.
        if (reach<=0f || (result==Result.Glow && heat<=0f)) SetCenter(point);
        lastHeated=Time.frameCount;
        if (result==Result.Glow || Progress>=1f) return false;
        if (!smoke && smokePrefab) smoke=Instantiate(smokePrefab,point,smokePrefab.transform.rotation,transform.parent);
        if (smoke) smoke.transform.position=point;
        Progress=Mathf.Min(1f,Progress+deltaTime/burnTime);
        if (Progress<1f) return false;
        if (result==Result.Ash) StartCoroutine(TurnToAsh());
        return true;
    }

    void Update()
    {
        bool heating=Time.frameCount-lastHeated<=1;
        if (smoke)
        {
            var emission=smoke.emission;
            emission.enabled=heating && !item.Busy;
        }
        if (!started) return;
        heat=Mathf.MoveTowards(heat,heating ? 1f : 0f,Time.deltaTime*(heating ? 4f : 1.2f));
        Apply();
    }

    void Apply()
    {
        bool glow=result==Result.Glow;
        foreach (var material in materials)
        {
            material.SetFloat(CharId,glow ? 0f : Mathf.Clamp01(Progress*5f));
            material.SetFloat(HeatId,heat);
            material.SetFloat(RadiusId,reach*(glow ? heat : Progress));
        }
    }

    // Material disalin hanya saat barang mulai dipanaskan, lalu dihapus bersama barangnya.
    void CreateMaterials()
    {
        started=true;
        foreach (var part in GetComponentsInChildren<MeshRenderer>())
        {
            var copies=part.sharedMaterials;
            for (int i=0;i<copies.Length;i++)
            {
                if (!copies[i] || !copies[i].HasProperty(CharId)) continue;
                copies[i]=new Material(copies[i]);
                materials.Add(copies[i]);
                owners.Add(part.transform);
            }
            part.sharedMaterials=copies;
        }
        if (materials.Count==0) Debug.LogWarning("Burnable: pakai shader Urai/Item Toon supaya efek gosongnya terlihat.",this);
    }

    void SetCenter(Vector3 point)
    {
        for (int i=0;i<materials.Count;i++) materials[i].SetVector(CenterId,owners[i].InverseTransformPoint(point));
        var bounds=item.Bounds;
        var farthest=new Vector3(
            Mathf.Max(Mathf.Abs(point.x-bounds.min.x),Mathf.Abs(point.x-bounds.max.x)),
            Mathf.Max(Mathf.Abs(point.y-bounds.min.y),Mathf.Abs(point.y-bounds.max.y)),
            Mathf.Max(Mathf.Abs(point.z-bounds.min.z),Mathf.Abs(point.z-bounds.max.z)));
        reach=farthest.magnitude+.5f;
    }

    // Potongan melanjutkan kondisi gosong dari barang asalnya.
    public void CopyFrom(Burnable source)
    {
        result=source.result;
        burnTime=source.burnTime;
        ashPrefab=source.ashPrefab;
        smokePrefab=source.smokePrefab;
        Progress=source.Progress;
        heat=source.heat;
        reach=source.reach;
        if (!source.started) return;
        CreateMaterials();
        Apply();
    }

    IEnumerator TurnToAsh()
    {
        item.Busy=true;
        var bounds=item.Bounds;
        if (smoke)
        {
            smoke.transform.position=bounds.center;
            smoke.Emit(24);
        }
        yield return new WaitForSeconds(.15f);
        if (ashPrefab)
        {
            var ash=Instantiate(ashPrefab,new Vector3(bounds.center.x,0f,bounds.center.z),Quaternion.identity,transform.parent);
            ash.Appear(Mathf.Clamp(bounds.size.x/1.4f,.5f,1f));
        }
        yield return item.Resize(1f,0f,.35f);
        Destroy(gameObject);
    }

    void OnDestroy()
    {
        foreach (var material in materials) if (material) Destroy(material);
        if (!smoke) return;
        var main=smoke.main;
        main.stopAction=ParticleSystemStopAction.Destroy;
        smoke.Stop(true,ParticleSystemStopBehavior.StopEmitting);
    }
}
