using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// Membuka tutup kardus lewat kode. Saat Play dimulai, kardus harus tegak dan tutupnya harus tertutup.
// Kalau ada selotip (mesh dengan material atau nama "selotip"), selotip dikelupas dulu sebelum tutup terbuka. Lihat BoxTape.
public class BoxOpener : MonoBehaviour
{
    [Tooltip("Boleh kosong. Mesh terbesar akan dianggap badan.")]
    public MeshFilter body;
    [Tooltip("Boleh kosong. Mesh bernama 'tutup...' akan dipakai. Kalau tidak ada, semua mesh selain badan dan selotip dipakai.")]
    public MeshFilter[] flaps;

    [Range(0f,220f)] public float openAngle=130f;
    [Min(.01f)] public float duration=.5f;
    [Tooltip("Jeda antara dua tutup yang berhadapan.")]
    [Min(0f)] public float flapDelay=.08f;
    [Tooltip("Jeda sebelum pasangan tutup dalam ikut terbuka, supaya tidak menembus tutup luar.")]
    [Min(0f)] public float pairDelay=.25f;
    [Range(0f,2f)] public float bounce=1f;
    [Tooltip("Nyalakan kalau pasangan tutup dalam terbuka lebih dulu.")]
    public bool swapPairOrder;

    class Flap
    {
        public Transform part;
        public Quaternion closed;
        public Vector3 axis;
        public int side;
        public float height;
        public float delay;
    }

    readonly List<Flap> parts=new List<Flap>();
    BoxTape tape;
    float elapsed;
    float total;
    bool opening;

    public bool IsOpen => parts.Count>0 && elapsed>=total;
    public bool IsOpening => opening;

    // Arah garis sambungan di antara dua tutup luar.
    public Vector3 SeamDirection
    {
        get
        {
            if (parts.Count==0) return Vector3.right;
            var outer=parts.OrderBy(p => p.delay).First();
            var parent=outer.part.parent;
            return parent ? parent.TransformDirection(outer.axis) : outer.axis;
        }
    }

    public void Open() { opening=true; }
    public void Close() { opening=false; }

    void Awake() { Setup(); }

    void Update()
    {
#if UNITY_EDITOR
        // Hanya untuk tes di Editor.
        if (Input.GetKeyDown(KeyCode.Space) && !GetComponent<Openable>()) opening=!opening;
#endif
        float next=Mathf.MoveTowards(elapsed,opening ? total : 0f,Time.deltaTime);
        if (Mathf.Approximately(next,elapsed)) return;
        // Bunyi saat selotip yang sudah lepas dilempar.
        if (tape!=null && elapsed<BoxTape.PeelTime && next>=BoxTape.PeelTime) Sfx.Play(Sfx.Kind.Whoosh,.5f);
        elapsed=next;
        Apply();
    }

    void Setup()
    {
        parts.Clear();
        var meshes=GetComponentsInChildren<MeshFilter>().Where(m => m.sharedMesh).ToList();
        var tapes=meshes.Where(IsTape).ToList();
        // Tulisan di kardus (TextMeshPro) bukan tutup, jadi tetap menempel di dinding.
        meshes=meshes.Except(tapes).Where(m => !m.GetComponent<TMPro.TMP_Text>()).ToList();
        if (!body) body=meshes.OrderByDescending(Volume).FirstOrDefault();
        if (!body || !body.sharedMesh)
        {
            Debug.LogError("BoxOpener: mesh kardus tidak ditemukan. Pasang script ini di kardus atau induknya.",this);
            return;
        }
        if (flaps==null || flaps.Length==0)
        {
            var others=meshes.Where(m => m!=body).ToList();
            var named=others.Where(m => m.name.ToLowerInvariant().StartsWith("tutup")).ToList();
            flaps=(named.Count>0 ? named : others).ToArray();
        }
        if (flaps.Length==0)
        {
            Debug.LogError("BoxOpener: tutup tidak ditemukan. Pastikan tutup dan badan tidak di-Join di Blender.",this);
            return;
        }
        if (tapes.Count>0) tape=BoxTape.Create(transform,tapes[0]);

        // Dua sumbu badan yang paling datar dipakai sebagai arah sisi kardus.
        // Dengan begitu, rotasi tambahan dari impor FBX tidak menjadi masalah.
        var t=body.transform;
        var directions=new[] { t.right,t.up,t.forward };
        var sides=new[] { 0,1,2 }.OrderBy(i => Mathf.Abs(directions[i].y)).Take(2).ToArray();
        var size=Size(body);
        var center=t.TransformPoint(body.sharedMesh.bounds.center);

        foreach (var mesh in flaps)
        {
            if (!mesh || !mesh.sharedMesh) continue;
            CheckOrigin(mesh);
            var offset=mesh.transform.position-center;
            int side=sides.OrderByDescending(i => Mathf.Abs(Vector3.Dot(offset,directions[i]))/Mathf.Max(size[i],.0001f)).First();
            var outward=directions[side]*Mathf.Sign(Vector3.Dot(offset,directions[side]));
            var axis=Vector3.Cross(Vector3.up,outward).normalized;
            var parent=mesh.transform.parent;
            parts.Add(new Flap
            {
                part=mesh.transform,
                closed=mesh.transform.localRotation,
                axis=parent ? parent.InverseTransformDirection(axis) : axis,
                side=side,
                height=mesh.transform.TransformPoint(mesh.sharedMesh.bounds.center).y
            });
        }

        // Pasangan yang lebih tinggi adalah tutup luar, jadi dibuka lebih dulu.
        var pairs=parts.GroupBy(p => p.side).OrderByDescending(g => g.Average(p => p.height)).ToList();
        if (swapPairOrder) pairs.Reverse();
        // Tutup baru mulai terbuka setelah selotip lepas.
        float start=tape!=null ? BoxTape.Duration : 0f;
        total=start;
        for (int pair=0;pair<pairs.Count;pair++)
        {
            int index=0;
            foreach (var flap in pairs[pair])
            {
                flap.delay=start+pair*pairDelay+index++*flapDelay;
                total=Mathf.Max(total,flap.delay+duration);
            }
        }
        Debug.Log($"BoxOpener: badan = {body.name}, tutup = {string.Join(", ",parts.Select(p => p.part.name))}, selotip = {(tape!=null ? tapes[0].name : "tidak ada")}",this);
    }

    void Apply()
    {
        tape?.Pose(elapsed);
        foreach (var flap in parts)
        {
            float u=Mathf.Clamp01((elapsed-flap.delay)/duration)-1f;
            float amount=1f+(bounce+1f)*u*u*u+bounce*u*u;
            flap.part.localRotation=Quaternion.AngleAxis(openAngle*amount,flap.axis)*flap.closed;
        }
    }

    void CheckOrigin(MeshFilter mesh)
    {
        var bounds=mesh.sharedMesh.bounds;
        float limit=bounds.extents.magnitude*.1f;
        if (bounds.center.magnitude<limit)
            Debug.LogWarning($"BoxOpener: origin {mesh.name} masih di tengah tutup. Pindahkan ke engsel di Blender.",mesh);
        else if (bounds.SqrDistance(Vector3.zero)>limit*limit)
            Debug.LogWarning($"BoxOpener: origin {mesh.name} ada di luar tutup. Pindahkan ke engsel di Blender.",mesh);
    }

    // Selotip dikenali dari nama objek atau nama materialnya.
    static bool IsTape(MeshFilter mesh)
    {
        if (mesh.name.ToLowerInvariant().Contains("selotip")) return true;
        var renderer=mesh.GetComponent<MeshRenderer>();
        return renderer && renderer.sharedMaterials.Any(m => m && m.name.ToLowerInvariant().Contains("selotip"));
    }

    static Vector3 Size(MeshFilter mesh)
    {
        var size=Vector3.Scale(mesh.sharedMesh.bounds.size,mesh.transform.lossyScale);
        return new Vector3(Mathf.Abs(size.x),Mathf.Abs(size.y),Mathf.Abs(size.z));
    }

    static float Volume(MeshFilter mesh)
    {
        var size=Size(mesh);
        return size.x*size.y*size.z;
    }
}
