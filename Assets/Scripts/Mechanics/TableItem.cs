using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Barang di meja. Kemampuannya ditambah lewat komponen lain: BoxOpener, Cuttable, Burnable, dan Blendable.
// Kalau objek utamanya punya Box Collider, ukuran barang mengikuti collider itu. Contohnya kelompok fragmen.
public class TableItem : MonoBehaviour
{
    // Area barang, alat, blender, dan papan tabel periodik: x, z, lebar, dan panjang.
    // Sama dengan bingkai alas potong ("border" di prefab Latar): x -5.35 sampai 5.35, z -5 sampai 3.5.
    public static readonly Rect TableArea=new Rect(-5.35f,-5f,10.7f,8.5f);
    const float MinThickness=.04f;
    // Jarak antarbarang, supaya potongan yang bersebelahan tidak terlihat menyatu.
    const float Gap=.08f;

    public bool Busy { get; set; }
    public bool Hovered { get; set; }
    public BoxOpener Opener { get; private set; }
    public Openable Opening { get; private set; }
    public Item Item { get; private set; }
    internal void BindItem(Item item) => Item=item;
    // Skala tambahan untuk respons visual, misalnya memantul atau menggembung.
    public Vector3 Squash { get; set; }=Vector3.one;
    public bool CanOpen
    {
        get
        {
            if (Item) return !Busy && Item.Def!=null && Catalog.Rule(Item.Def,ToolType.Hand).change==Change.Open;
            return Opening ? Opening.CanOpen : Opener && !Opener.IsOpening;
        }
    }

    Vector3 normalScale;
    float size=1f;
    float hover=1f;
    Coroutine shake;
    BoxCollider area;
    // Barang sedang diangkat, melompat, atau ada di dalam blender.
    bool lifted;
    Vector3 tablePosition;

    bool OnTable => !lifted && size>=1f;
    // Gas hasil akhir tidak menghalangi barang lain.
    public bool Solid { get; set; }=true;
    // Barang diam di meja, jadi boleh dipindah, misalnya karena tertimpa alat.
    public bool Resting => isActiveAndEnabled && OnTable && !Busy && Solid && !(Item && Item.Leaving) && transform.position.y<.01f;

    // Alat dan blender yang diam di meja ikut menghalangi barang, supaya barang tidak bertumpuk dengan alat.
    // Diisi oleh ToolController. Kalau kosong, barang hanya menghindari barang lain.
    public static System.Func<List<Bounds>> Obstacles;
    static List<Bounds> ObstacleBounds() => Obstacles!=null ? Obstacles() : new List<Bounds>();

    void Awake()
    {
        normalScale=transform.localScale;
        Opener=GetComponent<BoxOpener>();
        Opening=GetComponent<Openable>();
        area=GetComponent<BoxCollider>();
        AddColliders();
    }

    void Update()
    {
        hover=Mathf.MoveTowards(hover,Hovered && CanOpen && !Busy ? 1.05f : 1f,Time.deltaTime*.5f);
        transform.localScale=Vector3.Scale(normalScale*(size*hover),Squash);
    }

    public Bounds Bounds
    {
        get
        {
            if (area) return new Bounds(transform.TransformPoint(area.center),Vector3.Scale(area.size,transform.lossyScale));
            var bounds=new Bounds(transform.position,Vector3.zero);
            bool first=true;
            foreach (var part in GetComponentsInChildren<MeshRenderer>())
            {
                if (part.GetComponent<TMPro.TMP_Text>()) continue;
                if (first) bounds=part.bounds;
                else bounds.Encapsulate(part.bounds);
                first=false;
            }
            return bounds;
        }
    }

    // Ukuran bagian terbesar saja, misalnya badan kardus tanpa tutupnya.
    public Bounds MainBounds
    {
        get
        {
            var result=new Bounds(transform.position,Vector3.zero);
            float largest=-1f;
            foreach (var part in GetComponentsInChildren<MeshRenderer>())
            {
                if (part.GetComponent<TMPro.TMP_Text>()) continue;
                var size=part.bounds.size;
                float volume=size.x*size.y*size.z;
                if (volume<=largest) continue;
                largest=volume;
                result=part.bounds;
            }
            return result;
        }
    }

    public void UseHand()
    {
        if (Busy) return;
        if (CanOpen)
        {
            if (Opening) Opening.Open();
            else Opener.Open();
        }
        else Shake();
    }

    // Barang lain yang tersenggol ikut bergeser. Kalau dorongannya tertahan tepi meja, semuanya berhenti.
    public void MoveTo(Vector3 position)
    {
        Lower();
        var items=ItemsOnTable();
        items.Insert(0,this);

        // Posisi dihitung memakai salinan Bounds, lalu dipakai sekaligus di akhir.
        var boxes=new Bounds[items.Count];
        var start=new Vector3[items.Count];
        for (int i=0;i<boxes.Length;i++)
        {
            boxes[i]=items[i].Bounds;
            start[i]=boxes[i].center;
        }
        var distance=position-transform.position;
        distance.y=0f;
        int steps=Mathf.Clamp(Mathf.CeilToInt(distance.magnitude/.15f),1,32);
        // Alat dan blender tidak ikut terdorong. Barang berhenti saat menabraknya.
        var blocks=ObstacleBounds();
        // X dan Z dicoba terpisah, jadi barang yang tertahan masih bisa bergeser ke samping.
        for (int i=0;i<steps;i++)
        {
            TryStep(boxes,new Vector3(distance.x/steps,0f,0f),blocks);
            TryStep(boxes,new Vector3(0f,0f,distance.z/steps),blocks);
        }
        for (int i=0;i<boxes.Length;i++)
        {
            var result=items[i].transform.position+boxes[i].center-start[i];
            result.y=0f;
            items[i].transform.position=result;
        }
    }

    // Barang lain di meja yang sama.
    List<TableItem> ItemsOnTable()
    {
        var items=new List<TableItem>();
        if (!transform.parent) return items;
        foreach (Transform child in transform.parent)
        {
            var other=child.GetComponent<TableItem>();
            if (other && other!=this && other.isActiveAndEnabled && other.OnTable && !(other.Item && other.Item.Leaving) && other.Solid) items.Add(other);
        }
        return items;
    }

    // Tempat kosong yang paling dekat. Kalau meja penuh, barang tetap memakai posisi yang diminta.
    public Vector3 FreeSpot(Vector3 wanted)
    {
        const float step=.2f;
        var others=ItemsOnTable().ConvertAll(other => other.Bounds);
        foreach (var pair in reserved) if (pair.Key && pair.Key!=this) others.Add(pair.Value);
        others.AddRange(ObstacleBounds());
        var box=Bounds;
        var offset=box.center-transform.position;
        box=Shift(box,wanted-transform.position);
        var start=box.center;
        var best=start;
        float nearest=float.MaxValue;
        bool Free(Bounds candidate) => !others.Exists(other => Overlap(candidate,other,out _));
        if (!Free(box))
            for (float x=TableArea.xMin;x<=TableArea.xMax;x+=step)
                for (float z=TableArea.yMin;z<=TableArea.yMax;z+=step)
                {
                    var candidate=Shift(box,new Vector3(x-start.x,0f,z-start.z));
                    float distance=(candidate.center-start).sqrMagnitude;
                    if (distance>=nearest || !Free(candidate)) continue;
                    nearest=distance;
                    best=candidate.center;
                }
        best-=offset;
        best.y=0f;
        return best;
    }

    // Barang yang tertimpa alat atau blender melompat ke tempat kosong terdekat. Kalau meja penuh, barang tetap di tempatnya.
    public bool MakeRoom(List<Bounds> blocks)
    {
        var box=Bounds;
        if (!blocks.Exists(block => Overlap(box,block,out _,0f))) return false;
        var spot=FreeSpot(transform.position);
        if ((spot-transform.position).sqrMagnitude<.0001f) return false;
        HopTo(transform.position,spot,1f,.35f);
        return true;
    }

    // Barang melayang ke titik ini, misalnya di atas blender. Barang lain tidak ikut terdorong.
    public void Lift(Vector3 point)
    {
        if (!lifted) tablePosition=transform.position;
        lifted=true;
        transform.position=Vector3.Lerp(transform.position,point,1f-Mathf.Exp(-18f*Time.deltaTime));
    }

    // Barang kembali ke posisi terakhirnya di meja.
    public void Lower()
    {
        if (!lifted) return;
        lifted=false;
        transform.position=tablePosition;
    }

    // Tempat tujuan barang yang sedang melompat dipesan, supaya dua barang tidak mendarat di tempat yang sama.
    static readonly Dictionary<TableItem,Bounds> reserved=new Dictionary<TableItem,Bounds>();

    public void HopTo(Vector3 from,Vector3 to,float startSize,float height=.7f,System.Action onLanded=null)
    {
        to=FreeSpot(to);
        reserved[this]=Shift(Bounds,to-transform.position);
        StartCoroutine(HopRoutine(from,to,startSize,height,onLanded));
    }

    void OnDisable() { reserved.Remove(this); }

    IEnumerator HopRoutine(Vector3 from,Vector3 to,float startSize,float height,System.Action onLanded)
    {
        Busy=lifted=true;
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/.5f);
            size=Mathf.Lerp(startSize,1f,Mathf.SmoothStep(0f,1f,t));
            transform.localScale=Vector3.Scale(normalScale*(size*hover),Squash);
            transform.position=Vector3.Lerp(from,to,t)+Vector3.up*(Mathf.Sin(t*Mathf.PI)*height);
            yield return null;
        }
        // Tempatnya dicek lagi, karena barang lain bisa digeser ke sana saat barang ini melompat.
        reserved.Remove(this);
        transform.position=FreeSpot(to);
        Busy=lifted=false;
        Shake();
        Sfx.Play(Sfx.Kind.Soft,.6f);
        onLanded?.Invoke();
    }

    // Barang yang digerakkan selalu ada di urutan pertama.
    static void TryStep(Bounds[] boxes,Vector3 step,List<Bounds> blocks)
    {
        if (step==Vector3.zero) return;
        var before=(Bounds[])boxes.Clone();
        boxes[0]=Shift(boxes[0],step);
        var pushed=new bool[boxes.Length];
        pushed[0]=true;
        var queue=new Queue<int>();
        queue.Enqueue(0);
        while (queue.Count>0)
        {
            int current=queue.Dequeue();
            for (int i=1;i<boxes.Length;i++)
            {
                if (pushed[i] || !Overlap(boxes[current],boxes[i],out var push)) continue;
                boxes[i]=Shift(boxes[i],push);
                pushed[i]=true;
                queue.Enqueue(i);
            }
        }
        // Yang dibandingkan adalah selisihnya, jadi barang yang sudah bertumpuk tetap bisa dipisahkan.
        if (TotalOverlap(boxes,blocks)>TotalOverlap(before,blocks)+.001f) before.CopyTo(boxes,0);
    }

    static float TotalOverlap(Bounds[] boxes,List<Bounds> blocks)
    {
        float total=0f;
        for (int i=0;i<boxes.Length;i++)
        {
            for (int k=i+1;k<boxes.Length;k++)
                if (Overlap(boxes[i],boxes[k],out var push)) total+=push.magnitude;
            foreach (var block in blocks)
                if (Overlap(boxes[i],block,out var push)) total+=push.magnitude;
        }
        return total;
    }

    // Push adalah jarak terpendek untuk mengeluarkan b dari a, termasuk jarak antarbarang.
    static bool Overlap(Bounds a,Bounds b,out Vector3 push,float gap=Gap)
    {
        float x=Mathf.Min(a.max.x,b.max.x)-Mathf.Max(a.min.x,b.min.x)+gap;
        float z=Mathf.Min(a.max.z,b.max.z)-Mathf.Max(a.min.z,b.min.z)+gap;
        push=x<z ? Vector3.right*(b.center.x>=a.center.x ? x : -x) : Vector3.forward*(b.center.z>=a.center.z ? z : -z);
        return x>.001f && z>.001f;
    }

    // Barang tidak bisa keluar dari area meja.
    static Bounds Shift(Bounds box,Vector3 distance)
    {
        var center=box.center+distance;
        center.x=ClampAxis(center.x,box.extents.x,TableArea.xMin,TableArea.xMax);
        center.z=ClampAxis(center.z,box.extents.z,TableArea.yMin,TableArea.yMax);
        box.center=center;
        return box;
    }

    static float ClampAxis(float value,float extent,float min,float max)
    {
        return min+extent>max-extent ? (min+max)*.5f : Mathf.Clamp(value,min+extent,max-extent);
    }

    public void SlideBy(Vector3 distance) { StartCoroutine(SlideRoutine(distance)); }
    IEnumerator SlideRoutine(Vector3 distance)
    {
        Busy=true;
        // Tunggu sampai barang asalnya benar-benar dihapus.
        yield return null;
        float moved=0f;
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/.3f);
            float next=1f-(1f-t)*(1f-t);
            MoveTo(transform.position+distance*(next-moved));
            moved=next;
            yield return null;
        }
        Busy=false;
    }

    public void Appear(float scale)
    {
        normalScale*=scale;
        StartCoroutine(Resize(0f,1f,.3f));
    }

    public IEnumerator Resize(float from,float to,float duration)
    {
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/duration);
            size=Mathf.Lerp(from,to,Mathf.SmoothStep(0f,1f,t));
            transform.localScale=Vector3.Scale(normalScale*(size*hover),Squash);
            yield return null;
        }
    }

    // Respons saat tidak ada perubahan.
    public void Shake() { if (shake==null) shake=StartCoroutine(ShakeRoutine()); }
    IEnumerator ShakeRoutine()
    {
        var start=transform.rotation;
        for (float t=0f;t<1f;t+=Time.deltaTime/.3f)
        {
            transform.rotation=Quaternion.AngleAxis(Mathf.Sin(t*Mathf.PI*4f)*4f*(1f-t),Vector3.up)*start;
            yield return null;
        }
        transform.rotation=start;
        shake=null;
    }

    // Tiap bagian punya satu Box Collider, jadi collider tutup ikut berputar saat kardus dibuka.
    void AddColliders()
    {
        if (area) return;
        foreach (var mesh in GetComponentsInChildren<MeshFilter>())
        {
            if (!mesh.sharedMesh || mesh.GetComponent<Collider>() || mesh.GetComponent<TMPro.TMP_Text>()) continue;
            var box=mesh.gameObject.AddComponent<BoxCollider>();
            var scale=mesh.transform.lossyScale;
            var bounds=mesh.sharedMesh.bounds;
            box.center=bounds.center;
            box.size=new Vector3(
                Mathf.Max(bounds.size.x,MinThickness/Mathf.Abs(scale.x)),
                Mathf.Max(bounds.size.y,MinThickness/Mathf.Abs(scale.y)),
                Mathf.Max(bounds.size.z,MinThickness/Mathf.Abs(scale.z)));
        }
    }
}
