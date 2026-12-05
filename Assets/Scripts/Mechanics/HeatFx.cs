using System.Collections.Generic;
using UnityEngine;

// Tampilan panas pada material Urai/Item Toon: gosong, membara, dan nyala.
// Material disalin hanya saat barang pertama kali dipanaskan, lalu dihapus bersama barangnya.
public class HeatFx : MonoBehaviour
{
    static readonly int CharId=Shader.PropertyToID("_Char");
    static readonly int HeatId=Shader.PropertyToID("_Heat");
    static readonly int CenterId=Shader.PropertyToID("_BurnCenter");
    static readonly int RadiusId=Shader.PropertyToID("_BurnRadius");
    static readonly int GlowId=Shader.PropertyToID("_Glow");
    static readonly int GlowColorId=Shader.PropertyToID("_GlowColor");

    readonly List<Material> materials=new List<Material>();
    readonly List<Transform> owners=new List<Transform>();
    readonly List<float> baseGlow=new List<float>();
    bool ready;
    float reach;
    float heat;
    float lastHeated=-10f;

    // 0–1. Bagian yang gosong. Tidak turun lagi.
    public float Char { get; private set; }
    public float Glow { get; set; }
    // Nyala turun sendiri saat api dijauhkan, misalnya kaca yang berpijar lalu dingin.
    public bool FadeGlow { get; set; }
    public bool HasCenter => reach>0f;

    public static HeatFx On(Component target)
    {
        var fx=target.GetComponent<HeatFx>();
        return fx ? fx : target.gameObject.AddComponent<HeatFx>();
    }

    void Prepare()
    {
        if (ready) return;
        ready=true;
        foreach (var part in GetComponentsInChildren<MeshRenderer>(true))
        {
            var copies=part.sharedMaterials;
            for (int i=0;i<copies.Length;i++)
            {
                if (!copies[i] || !copies[i].HasProperty(CharId)) continue;
                copies[i]=new Material(copies[i]);
                materials.Add(copies[i]);
                owners.Add(part.transform);
                baseGlow.Add(copies[i].GetFloat(GlowId));
            }
            part.sharedMaterials=copies;
        }
    }

    // Titik api pertama dipakai sampai selesai supaya pola gosongnya tidak melompat.
    public void SetCenter(Vector3 point)
    {
        Prepare();
        if (reach>0f) return;
        for (int i=0;i<materials.Count;i++) materials[i].SetVector(CenterId,owners[i].InverseTransformPoint(point));
        var bounds=Bounds();
        var far=new Vector3(
            Mathf.Max(Mathf.Abs(point.x-bounds.min.x),Mathf.Abs(point.x-bounds.max.x)),
            Mathf.Max(Mathf.Abs(point.y-bounds.min.y),Mathf.Abs(point.y-bounds.max.y)),
            Mathf.Max(Mathf.Abs(point.z-bounds.min.z),Mathf.Abs(point.z-bounds.max.z)));
        reach=far.magnitude+.5f;
    }

    // Dipanggil setiap frame selama terkena api.
    public void Heated() { Prepare(); lastHeated=Time.time; }

    public void SetChar(float value)
    {
        Prepare();
        Char=Mathf.Max(Char,Mathf.Clamp01(value));
    }

    // Seluruh barang langsung gosong, misalnya potongan dari arang.
    public void CharFully()
    {
        Prepare();
        if (reach<=0f) SetCenter(Bounds().center);
        Char=1f;
        Apply();
    }

    public void SetGlowColor(Color color)
    {
        Prepare();
        foreach (var material in materials) material.SetColor(GlowColorId,color);
    }

    public void CopyFrom(HeatFx source)
    {
        if (!source || !source.ready) return;
        Prepare();
        Char=source.Char;
        reach=source.reach;
        if (materials.Count>0 && source.materials.Count>0)
        {
            var center=source.materials[0].GetVector(CenterId);
            var world=source.owners[0].TransformPoint(center);
            for (int i=0;i<materials.Count;i++) materials[i].SetVector(CenterId,owners[i].InverseTransformPoint(world));
        }
        Apply();
    }

    void Update()
    {
        if (!ready) return;
        bool heating=Time.time-lastHeated<.1f;
        heat=Mathf.MoveTowards(heat,heating ? 1f : 0f,Time.deltaTime*(heating ? 3f : .8f));
        if (FadeGlow && !heating) Glow=Mathf.MoveTowards(Glow,0f,Time.deltaTime*.5f);
        Apply();
    }

    void Apply()
    {
        float radius=reach*Mathf.Max(Char,heat*.35f);
        for (int i=0;i<materials.Count;i++)
        {
            var material=materials[i];
            material.SetFloat(CharId,Char>0f ? 1f : 0f);
            material.SetFloat(HeatId,heat);
            material.SetFloat(RadiusId,Char>0f ? reach*Char+.001f : radius);
            material.SetFloat(GlowId,baseGlow[i]+Glow);
        }
    }

    Bounds Bounds()
    {
        var renderers=GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length==0) return new Bounds(transform.position,Vector3.one*.5f);
        var bounds=renderers[0].bounds;
        foreach (var part in renderers) bounds.Encapsulate(part.bounds);
        return bounds;
    }

    void OnDestroy()
    {
        foreach (var material in materials) if (material) Destroy(material);
    }
}
