using System.Collections.Generic;
using UnityEngine;

// Selotip di atas kardus. Saat kardus dibuka, selotip dikelupas dari ujung bawah sisi yang satu sampai ujung sisi lainnya.
// Bagian yang lepas menggulung di titik kelupasan, lalu gulungannya terlempar sambil mengecil sampai hilang.
// BoxOpener baru membuka tutup setelah itu.
// Bentuknya diambil dari mesh selotip di model: strip lurus di atas sambungan tutup, boleh turun di dua sisi kardus.
// Mesh aslinya hanya punya beberapa sisi, jadi disembunyikan dan digambar ulang sebagai strip dengan banyak potongan
// supaya bisa melengkung saat dikelupas. Ukuran, posisi, dan materialnya tetap dari model.
public class BoxTape
{
    public const float PeelTime=.6f;
    public const float TossTime=.25f;
    public const float Duration=PeelTime+TossTime;

    // Panjang tiap potongan strip.
    const float Step=.03f;
    // Jarak strip dari permukaan kardus supaya tidak berkedip dengan tutup.
    const float Gap=.003f;
    // Arah kelupasan dihaluskan sepanjang jarak ini di sekitar sudut kardus.
    const float CornerBlend=.12f;
    // Bagian yang lepas: tegak dulu sepanjang Stalk, lalu menggulung. Gulungan mengecil dari RollOuter ke RollInner.
    const float Stalk=.16f;
    const float RollOuter=.14f;
    const float RollInner=.04f;
    // Panjang selotip yang membuat jari-jari gulungan turun dari RollOuter ke RollInner.
    const float RollLength=2.2f;

    readonly MeshRenderer renderer;
    readonly Mesh mesh;
    readonly Vector3 along;
    readonly Vector3 across;
    readonly float middle;
    readonly float halfWidth;
    readonly List<Vector2> points=new List<Vector2>();
    readonly List<float> arc=new List<float>();
    readonly Vector3[] vertices;
    float length;

    // Hasilnya null kalau mesh selotip tidak bisa dibaca.
    public static BoxTape Create(Transform root,MeshFilter source)
    {
        if (!source || !source.sharedMesh || !source.sharedMesh.isReadable) return null;
        var tape=new BoxTape(root,source);
        return tape.length>0f ? tape : null;
    }

    BoxTape(Transform root,MeshFilter source)
    {
        // Semua titik dihitung di ruang lokal kardus, jadi selotip ikut bergerak bersama kardus.
        var local=new List<Vector3>();
        foreach (var vertex in source.sharedMesh.vertices) local.Add(root.InverseTransformPoint(source.transform.TransformPoint(vertex)));
        var min=local[0];
        var max=local[0];
        foreach (var point in local)
        {
            min=Vector3.Min(min,point);
            max=Vector3.Max(max,point);
        }
        // Sumbu panjang selotip adalah sisi datar yang paling panjang.
        bool alongX=max.x-min.x>=max.z-min.z;
        along=alongX ? Vector3.right : Vector3.forward;
        across=alongX ? Vector3.forward : Vector3.right;
        float start=alongX ? min.x : min.z;
        float end=alongX ? max.x : max.z;
        float acrossMin=alongX ? min.z : min.x;
        float acrossMax=alongX ? max.z : max.x;
        middle=(acrossMin+acrossMax)*.5f;
        halfWidth=(acrossMax-acrossMin)*.5f;

        // Jalur selotip dilihat dari samping: naik di sisi awal, melintang di atas, turun di sisi akhir.
        float top=max.y+Gap;
        var corners=new List<Vector2>();
        if (max.y-min.y>halfWidth)
        {
            corners.Add(new Vector2(start-Gap,min.y));
            corners.Add(new Vector2(start-Gap,top));
            corners.Add(new Vector2(end+Gap,top));
            corners.Add(new Vector2(end+Gap,min.y));
        }
        else
        {
            corners.Add(new Vector2(start,top));
            corners.Add(new Vector2(end,top));
        }
        points.Add(corners[0]);
        arc.Add(0f);
        for (int i=1;i<corners.Count;i++)
        {
            float span=Vector2.Distance(corners[i-1],corners[i]);
            int steps=Mathf.Max(1,Mathf.CeilToInt(span/Step));
            for (int k=1;k<=steps;k++)
            {
                points.Add(Vector2.Lerp(corners[i-1],corners[i],k/(float)steps));
                arc.Add(length+span*k/steps);
            }
            length+=span;
        }

        vertices=new Vector3[points.Count*2];
        var triangles=new int[(points.Count-1)*6];
        for (int k=0;k<points.Count-1;k++)
        {
            int a=k*2;
            triangles[k*6]=a;
            triangles[k*6+1]=a+2;
            triangles[k*6+2]=a+1;
            triangles[k*6+3]=a+1;
            triangles[k*6+4]=a+2;
            triangles[k*6+5]=a+3;
        }
        mesh=new Mesh { name="selotip lepas" };
        mesh.MarkDynamic();
        Pose(0f);
        mesh.triangles=triangles;
        mesh.RecalculateNormals();
        // Sisi depan strip harus menghadap ke luar kardus.
        int check=points.Count/2*2;
        if (Vector3.Dot(mesh.normals[check],Outward(arc[points.Count/2]))<0f)
        {
            for (int i=0;i<triangles.Length;i+=3) (triangles[i+1],triangles[i+2])=(triangles[i+2],triangles[i+1]);
            mesh.triangles=triangles;
            mesh.RecalculateNormals();
        }

        var original=source.GetComponent<MeshRenderer>();
        var strip=new GameObject("Selotip");
        strip.transform.SetParent(root,false);
        strip.AddComponent<MeshFilter>().sharedMesh=mesh;
        renderer=strip.AddComponent<MeshRenderer>();
        renderer.sharedMaterial=original.sharedMaterial;
        foreach (var material in original.sharedMaterials)
            if (material && material.name.ToLowerInvariant().Contains("selotip")) renderer.sharedMaterial=material;
        renderer.shadowCastingMode=original.shadowCastingMode;
        renderer.receiveShadows=original.receiveShadows;
        // Collider selotip asli tetap ada, hanya gambarnya yang diganti.
        original.enabled=false;
    }

    // Bentuk selotip pada waktu tertentu sejak kardus mulai dibuka. Nol berarti masih menempel.
    public void Pose(float time)
    {
        float peel=Mathf.SmoothStep(0f,1f,Mathf.Clamp01(time/PeelTime));
        float toss=Mathf.Clamp01((time-PeelTime)/TossTime);
        float front=length*peel;
        var frontPoint=PointAt(front);
        var pull=PullDirection(front);
        var back=-Tangent(front);
        // Gulungan berputar dari arah tarikan ke arah bagian yang sudah dikelupas.
        float curl=Mathf.Sign(pull.x*back.y-pull.y*back.x);
        // Saat terlempar, gulungan berputar dan mengecil di sekitar titik kelupasan terakhir.
        float shrink=1f-toss*toss;
        float turn=toss*200f*Mathf.Deg2Rad*curl;
        var lift=(pull*.6f+Vector2.up*.5f)*toss;
        // Bagian yang lepas dihitung dari titik kelupasan ke ujung bebasnya.
        var free=frontPoint;
        var heading=pull;
        float peeled=0f;
        float previous=front;
        for (int k=points.Count-1;k>=0;k--)
        {
            if (arc[k]>=front) continue;
            float step=previous-arc[k];
            previous=arc[k];
            for (float left=step;left>0f;)
            {
                float piece=Mathf.Min(left,.01f);
                left-=piece;
                if (peeled>Stalk)
                {
                    float radius=Mathf.Lerp(RollOuter,RollInner,(peeled-Stalk)/RollLength);
                    float angle=curl*piece/radius;
                    heading=new Vector2(heading.x*Mathf.Cos(angle)-heading.y*Mathf.Sin(angle),heading.x*Mathf.Sin(angle)+heading.y*Mathf.Cos(angle));
                }
                free+=heading*piece;
                peeled+=piece;
            }
            Place(k,free,frontPoint,toss,shrink,turn,lift);
        }
        for (int k=0;k<points.Count;k++)
            if (arc[k]>=front) Place(k,points[k],frontPoint,toss,shrink,turn,lift);
        mesh.vertices=vertices;
        if (mesh.triangles.Length>0) mesh.RecalculateNormals();
        mesh.RecalculateBounds();
        if (renderer) renderer.enabled=toss<1f;
    }

    // Titik ke-k strip dilihat dari samping, diubah jadi dua vertex di kiri dan kanan lebar selotip.
    void Place(int k,Vector2 point,Vector2 frontPoint,float toss,float shrink,float turn,Vector2 lift)
    {
        if (toss>0f)
        {
            var offset=(point-frontPoint)*shrink;
            point=frontPoint+lift+new Vector2(offset.x*Mathf.Cos(turn)-offset.y*Mathf.Sin(turn),offset.x*Mathf.Sin(turn)+offset.y*Mathf.Cos(turn));
        }
        var center=along*point.x+Vector3.up*point.y+across*middle;
        vertices[k*2]=center-across*(halfWidth*shrink);
        vertices[k*2+1]=center+across*(halfWidth*shrink);
    }

    Vector2 PointAt(float distance)
    {
        distance=Mathf.Clamp(distance,0f,length);
        int k=arc.BinarySearch(distance);
        if (k>=0) return points[k];
        k=~k;
        if (k<=0) return points[0];
        if (k>=points.Count) return points[points.Count-1];
        return Vector2.Lerp(points[k-1],points[k],(distance-arc[k-1])/(arc[k]-arc[k-1]));
    }

    Vector2 Tangent(float distance) => (PointAt(distance+CornerBlend)-PointAt(distance-CornerBlend)).normalized;

    // Arah luar permukaan di titik itu, dilihat dari samping.
    Vector2 Normal(float distance)
    {
        var tangent=Tangent(distance);
        return new Vector2(-tangent.y,tangent.x);
    }

    Vector3 Outward(float distance)
    {
        var normal=Normal(distance);
        return along*normal.x+Vector3.up*normal.y;
    }

    // Bagian yang sudah lepas ditarik menjauh dari permukaan, sedikit ke atas dan ke belakang.
    Vector2 PullDirection(float distance) => (Normal(distance)+Vector2.up*.8f-Tangent(distance)*.35f).normalized;
}
