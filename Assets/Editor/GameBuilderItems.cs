using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

// Prefab untuk setiap id di Catalog. Model tim dipakai kalau ada, sisanya dari bentuk dasar Unity.
public static partial class GameBuilder
{
    const string Dishes="Serbuk_Bubur_lelehan_kerak.fbx";
    const string Bits="abu_lelehan_butiran_fragmen.fbx";
    const string CameraModel="camera.fbx";

    // Bentuk kaca arloji buatan tim untuk serbuk, bubur, dan lelehan.
    static readonly Dictionary<string,string> DishNode=new Dictionary<string,string>
    {
        {"serbuk_arang","01"},{"serbuk_merah","02"},{"serbuk_kaca","03"},{"serbuk_sabun","04"},{"serbuk_zamrud","05"},
        {"butiran_pupuk","06"},{"bubur_pisang","07"},{"bubur_telur","08"},{"kerak_putih","11"},
        {"serbuk","03"},{"serbuk_garam","03"},{"serbuk_pasta","03"},{"serbuk_pupuk","06"},{"bubur","07"},{"pasta","08"},
    };

    static ItemLibrary BuildItems()
    {
        var library=AssetDatabase.LoadAssetAtPath<ItemLibrary>(LibraryPath);
        if (!library)
        {
            library=ScriptableObject.CreateInstance<ItemLibrary>();
            AssetDatabase.CreateAsset(library,LibraryPath);
        }
        // Prefab final buatan tim di Prefabs/Final tidak ditimpa.
        var keep=library.items.Where(e => e.prefab && AssetDatabase.GetAssetPath(e.prefab).StartsWith("Assets/Prefabs/Final/")).ToList();
        library.items.Clear();
        library.items.AddRange(keep);
        foreach (var def in Catalog.All)
        {
            if (keep.Exists(e => e.id==def.id)) continue;
            GameObject source;
            try { source=BuildItem(def); }
            catch (Exception error)
            {
                Debug.LogError($"GameBuilder: gagal membuat {def.id}: {error}");
                continue;
            }
            var prefab=SavePrefab(source,ItemFolder+def.id+".prefab");
            library.items.Add(new ItemLibrary.Entry { id=def.id,prefab=prefab.GetComponent<Item>() });
        }
        library.box=SavePrefab(Box(),ToolFolder+"kardus.prefab").GetComponent<TableItem>();
        EditorUtility.SetDirty(library);
        return library;
    }

    static GameObject BuildItem(ItemDef def)
    {
        var root=new GameObject(def.id);
        var model=Model(def,root);
        if (model && model.transform.parent!=root.transform) model.transform.SetParent(root.transform,true);
        // GasCloud sudah menambahkan Item lewat RequireComponent, jadi jangan dobel.
        if (!root.TryGetComponent<Item>(out var item)) item=root.AddComponent<Item>();
        item.id=def.id;
        if (def.form==Form.Solid && Catalog.Rule(def,ToolType.Knife).change==Change.Slice)
        {
            var cut=root.AddComponent<Cuttable>();
            cut.cutsLeft=2;
            cut.minWidth=.35f;
        }
        return root;
    }

    static GameObject Model(ItemDef def,GameObject root)
    {
        if (DishNode.TryGetValue(def.id,out var dish)) return Dish(def,root,dish);
        if (def.form==Form.Gas || def.form==Form.Flame) return GasModel(def,root);
        switch (def.id)
        {
            // ---------- Package 1 ----------
            case "pisang": return Fitted(TeamNode("Pisang.fbx","Pisang_Utuh"),BananaSize,true);
            case "daging_pisang": return BananaPart("Pisang_Daging");
            case "kulit_pisang": return BananaPart(BananaPeel);
            case "arang_pisang": return Burnt(Fitted(TeamNode("Pisang.fbx","Pisang_Utuh"),BananaSize,true));
            case "arang_daging": return Burnt(BananaPart("Pisang_Daging"));
            case "arang_kulit": return Burnt(BananaPart(BananaPeel));
            case "segelas_es": return GlassCup(root,0f,0f);
            case "segelas_air": return GlassCup(root,1f,1f);
            case "gelas_kosong": return GlassCup(root,1f,0f);
            case "garam": return SaltCube();
            case "garam_leleh": return Puddle(def,"04",.4f);
            case "garam_leleh_wadah": return Puddle(def,"04",.4f);
            case "kaca_cair": return Puddle(def,"04",.55f);
            case "butiran_natrium": return Fitted(TeamNode(Bits,"06"),.75f);
            case "natrium_mengilap": return Shiny(Fitted(TeamNode(Bits,"06"),.8f),"#EEF3F6");
            case "butiran_silikon": return Fitted(TeamNode(Bits,"07"),.75f);
            case "butiran_berilium": return Fitted(TeamNode(Bits,"08"),.75f);
            case "abu": return Fitted(TeamNode(Bits,"01"),.9f);
            case "fragmen": return Fragments(def,root,"13",Toon("fragmen_"+def.id,def.color));
            case "fragmen_aluminium": return Fragments(def,root,"09",CanMetal);
            case "fragmen_kaleng_cat": return Fragments(def,root,"09",CanPaint);
            case "fragmen_sabun": return Fragments(def,root,"12",Toon("fragmen_"+def.id,def.color));

            // ---------- Package 2 ----------
            case "telur": return Fitted(TeamNode("egg.fbx","telur"),.8f);
            case "telur_matang": return Fitted(TeamNode("egg.fbx","telur"),.8f);
            case "telur_kupas": return Fitted(TeamNode("egg.fbx","kupas"),.78f);
            case "telur_belah": return HalvedEgg();
            case "telur_gosong": return Burnt(Fitted(TeamNode("egg.fbx","kupas"),.78f));
            case "putih_telur": return EggWhite();
            case "putih_telur_gosong": return Burnt(EggWhite());
            case "kuning_telur": return Fitted(TeamNode("egg.fbx","yellow"),.42f);
            case "cangkang": return Fitted(TeamNode("egg.fbx","shell"),.75f);
            case "korek": return Fitted(TeamNode("Korek.fbx","Korek_Selongsong","Korek_Laci"),.95f);
            case "bungkus_korek": return MatchboxOnMat(TeamNode("Korek.fbx","Korek_Selongsong"),.9f);
            case "batang_korek": return MatchboxOnMat(TeamNode("Korek.fbx","Korek_Laci"),.85f);
            case "kertas_gosok": return StrikerStrips();
            case "kertas_bungkus": return Wrapper();
            case "kembang_api": return Laid(TeamNode("kembang_api.fbx","kembang_api"),1.6f);
            case "kawat_sisa": return Sparkler();
            case "pasta_gigi": return Fitted(TeamNode("Toothpaste.fbx","PastaGigi_Tube","PastaGigi_Tutup"),1.25f);
            case "tube_kosong": return Fitted(TeamNode("Toothpaste.fbx","PastaGigi_TubeKosong"),1.15f);
            case "pasta_kering": return Lumps("#E9EEF0");
            case "pasta_leleh": return Puddle(def,"05",.2f);
            case "pasta_leleh_wadah": return Puddle(def,"05",.2f);
            case "kaleng_soda": return Fitted(FacingCamera(TeamNode("can.fbx","can")),1.1f);
            case "kaleng_tanpa_cat": return PlainCan(Fitted(TeamNode("can.fbx","can"),1.1f));
            case "potongan_kaleng": return Can(true,.45f);
            case "potongan_tanpa_cat": return Can(false,.45f);
            case "sabun": return Soap();

            // ---------- Package 3 ----------
            case "kamera": return Fitted(Electrodes(TeamNode(CameraModel,"Cangkang_depan","Cangkang_belakang","Kaca_indikator","Elektroda_1","Elektroda_2","Tabung_baterai","Tutup_plus")),1.3f);
            case "rangka_kamera": return OpenCamera();
            case "baterai_kamera": return Laid(TeamNode(CameraModel,"Tabung_baterai","Tutup_plus"),.75f);
            case "cangkang_baterai": return Laid(TeamNode(CameraModel,"Tabung_baterai"),.72f);
            case "lembaran_litium": return Laid(TeamNode(CameraModel,"Lembaran_litium"),.7f);
            case "lampu_indikator": return Indicator(false);
            case "indikator_menyala": return Indicator(true);
            case "bohlam": return Fitted(TeamNode("bohlam.fbx","Kaca_bohlam","Dudukan_bohlam","Filamen"),.85f);
            case "kaca_bohlam": return Fitted(TeamNode("bohlam.fbx","Kaca_bohlam"),.72f);
            case "filamen": return Fitted(TeamNode("bohlam.fbx","Dudukan_bohlam","Filamen"),.5f);
            case "balon": return Fitted(TeamNode("balloon_toon.fbx","Balloon"),1.55f);
            case "karet_balon": return Deflated();
            // Akar file Pupuk.fbx juga bernama "Pupuk", jadi karung tertutup diambil per bagian.
            // Karung kosong memakai skala yang sama supaya ukurannya tidak berubah saat dibuka.
            case "pupuk": return Fitted(FertilizerSack(false),SackSize);
            case "karung_kosong": return ScaledLike(FertilizerSack(true),FertilizerSack(false),SackSize);
            case "zamrud": return Fitted(TeamNode("Emerald.fbx","Object_43"),.95f);
            case "lelehan_hijau": return Puddle(def,"04",.45f);
        }
        Debug.LogWarning("GameBuilder: belum ada model khusus untuk "+def.id);
        return Simple(PrimitiveType.Sphere,"#"+ColorUtility.ToHtmlStringRGB(def.color),Vector3.one*.6f,def.id);
    }

    static GameObject Fitted(GameObject model,float size,bool horizontal=false)
    {
        Fit(model,size,horizontal);
        return model;
    }

    static GameObject Laid(GameObject model,float size)
    {
        LayDown(model);
        Fit(model,size);
        return model;
    }

    // Model diskalakan sama persis dengan reference yang di-Fit ke size, supaya barang yang berasal
    // dari satu benda (misalnya karung sebelum dan sesudah dibuka) ukurannya nyambung.
    static GameObject ScaledLike(GameObject model,GameObject reference,float size)
    {
        var bounds=BoundsOf(reference);
        float longest=Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z);
        Object.DestroyImmediate(reference);
        if (longest>0f) model.transform.localScale*=size/longest;
        bounds=BoundsOf(model);
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        return model;
    }

    static GameObject Burnt(GameObject model)
    {
        Recolor(model,material => material.HasProperty("_Char") ? Charred(material) : material);
        return model;
    }

    static GameObject Shiny(GameObject model,string color)
    {
        var material=Toon("logam_mengilap",color);
        material.SetFloat("_Highlight",.35f);
        Recolor(model,_ => material);
        return model;
    }

    static GameObject Simple(PrimitiveType type,string color,Vector3 scale,string name)
    {
        var model=new GameObject("model");
        Part(model,type,name,Vector3.up*scale.y*(type==PrimitiveType.Cylinder || type==PrimitiveType.Capsule ? 1f : .5f),Vector3.zero,scale,Toon("bentuk_"+name,color));
        return model;
    }

    // Model tim dari Blender diputar di sumbu X, jadi sumbu Y lokalnya bisa menghadap ke depan.
    // Bagian ditebalkan ke arah atas dunia, dan alasnya tetap di tempat.
    static void Thicken(Transform part,float factor)
    {
        var renderer=part.GetComponent<Renderer>();
        float bottom=renderer.bounds.min.y;
        var up=part.InverseTransformDirection(Vector3.up);
        up=new Vector3(Mathf.Abs(up.x),Mathf.Abs(up.y),Mathf.Abs(up.z));
        var scale=Vector3.one;
        if (up.x>=up.y && up.x>=up.z) scale.x=factor;
        else if (up.y>=up.z) scale.y=factor;
        else scale.z=factor;
        part.localScale=Vector3.Scale(part.localScale,scale);
        part.position+=Vector3.up*(bottom-renderer.bounds.min.y);
    }

    // ---------- Kaca arloji ----------
    static GameObject Dish(ItemDef def,GameObject root,string node)
    {
        var model=TeamNode(Dishes,node+" • Arloji");
        Fit(model,1.05f,true);
        var container=model.transform.GetChild(0);
        var fill=container.GetComponentsInChildren<Renderer>(true).First(r => r.transform!=container).transform;
        // Isi dilepas dari wadahnya supaya wadah bisa disembunyikan saat isinya ada di dalam blender.
        fill.SetParent(model.transform,true);
        // Warna isi diambil dari Catalog. Material sampel di model tim warnanya sama semua.
        var renderer=fill.GetComponent<Renderer>();
        renderer.sharedMaterial=Toon("isi_"+def.id,def.color);
        // Isi ditebalkan supaya terlihat dari kamera. Serbuk boleh menggunung,
        // sedangkan bubur dan cairan berhenti sedikit di bawah bibir wadah.
        if (def.form==Form.Powder) Thicken(fill,1.6f);
        else
        {
            float rim=container.GetComponent<Renderer>().bounds.max.y;
            var bounds=renderer.bounds;
            float room=(rim-bounds.min.y)*.85f;
            if (bounds.size.y>0f && room>bounds.size.y) Thicken(fill,Mathf.Min(2.2f,room/bounds.size.y));
        }
        var result=root.AddComponent<BlendResult>();
        result.container=container.gameObject;
        result.parts=new[] { renderer };
        return model;
    }

    // Lelehan berupa genangan di meja tanpa kaca arloji, termasuk lelehan dari serbuk.
    static GameObject Puddle(ItemDef def,string node,float glow)
    {
        var model=TeamNode(Bits,node);
        Fit(model,1.15f,true);
        var renderer=model.GetComponentInChildren<Renderer>();
        Thicken(renderer.transform,3f);
        renderer.sharedMaterial=Glowing("genangan_"+def.id,def.color,glow);
        return model;
    }

    // ---------- Fragmen ----------
    // Satu barang dengan banyak potongan kecil (DESIGN_SYSTEM 7.2). Mesh tim dipisah per pulau.
    // Potongan direnggangkan dari tengah supaya tidak saling menempel, lalu ditebalkan supaya terlihat.
    const float FragmentSpread=1.3f;
    const float FragmentThickness=2f;

    // paint kosong berarti memakai material bawaan model tim.
    static GameObject Fragments(ItemDef def,GameObject root,string node,Material paint)
    {
        var model=TeamNode(Bits,node);
        Fit(model,1.05f,true);
        var source=model.GetComponentInChildren<MeshFilter>();
        var renderer=source.GetComponent<MeshRenderer>();
        var material=paint ? paint : renderer.sharedMaterial;
        var middle=renderer.bounds.center;
        var pieces=SplitIslands(source.sharedMesh,def.id);
        var list=new List<Transform>();
        foreach (var mesh in pieces)
        {
            var piece=new GameObject("potongan",typeof(MeshFilter),typeof(MeshRenderer));
            piece.transform.SetParent(source.transform,false);
            piece.GetComponent<MeshFilter>().sharedMesh=mesh;
            piece.GetComponent<MeshRenderer>().sharedMaterial=material;
            // Pivot potongan dipindah ke tengahnya supaya bisa berputar di tempat.
            // Titiknya anak langsung dari model, jadi sumbu Y-nya selalu menghadap ke atas.
            var center=piece.transform.TransformPoint(mesh.bounds.center);
            var offset=new GameObject("titik");
            offset.transform.SetParent(model.transform,false);
            offset.transform.position=center;
            piece.transform.SetParent(offset.transform,true);
            var away=center-middle;
            away.y=0f;
            offset.transform.position=center+away*(FragmentSpread-1f);
            offset.transform.localScale=new Vector3(1f,FragmentThickness,1f);
            list.Add(offset.transform);
        }
        Object.DestroyImmediate(renderer);
        Object.DestroyImmediate(source);
        var bounds=BoundsOf(model);
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        bounds=BoundsOf(model);
        var box=root.AddComponent<BoxCollider>();
        box.center=new Vector3(0f,Mathf.Max(.08f,bounds.size.y*.5f),0f);
        box.size=new Vector3(bounds.size.x,Mathf.Max(.16f,bounds.size.y),bounds.size.z);
        root.AddComponent<FragmentGroup>().pieces=list.ToArray();
        return model;
    }

    // Segitiga yang berbagi titik dikelompokkan. Hasilnya maksimal 12 mesh.
    static List<Mesh> SplitIslands(Mesh mesh,string name)
    {
        var vertices=mesh.vertices;
        var triangles=mesh.triangles;
        var parent=Enumerable.Range(0,vertices.Length).ToArray();
        int Find(int x) { while (parent[x]!=x) x=parent[x]=parent[parent[x]]; return x; }
        void Union(int a,int b) { a=Find(a); b=Find(b); if (a!=b) parent[a]=b; }
        var weld=new Dictionary<Vector3Int,int>();
        for (int i=0;i<vertices.Length;i++)
        {
            var key=Vector3Int.RoundToInt(vertices[i]*100000f);
            if (weld.TryGetValue(key,out var other)) Union(i,other);
            else weld[key]=i;
        }
        for (int i=0;i<triangles.Length;i+=3)
        {
            Union(triangles[i],triangles[i+1]);
            Union(triangles[i],triangles[i+2]);
        }
        var groups=new Dictionary<int,List<int>>();
        for (int i=0;i<triangles.Length;i+=3)
        {
            int key=Find(triangles[i]);
            if (!groups.TryGetValue(key,out var list)) groups[key]=list=new List<int>();
            list.Add(i);
        }
        var buckets=groups.Values.OrderByDescending(g => g.Count).ToList();
        while (buckets.Count>12)
        {
            buckets[buckets.Count-2].AddRange(buckets[buckets.Count-1]);
            buckets.RemoveAt(buckets.Count-1);
        }
        var normals=mesh.normals;
        var result=new List<Mesh>();
        int index=0;
        foreach (var bucket in buckets)
        {
            var map=new Dictionary<int,int>();
            var v=new List<Vector3>();
            var n=new List<Vector3>();
            var t=new List<int>();
            foreach (int start in bucket)
                for (int k=0;k<3;k++)
                {
                    int old=triangles[start+k];
                    if (!map.TryGetValue(old,out var fresh))
                    {
                        fresh=map[old]=v.Count;
                        v.Add(vertices[old]);
                        n.Add(normals.Length>0 ? normals[old] : Vector3.up);
                    }
                    t.Add(fresh);
                }
            var piece=new Mesh { name=$"{name}_{index++}" };
            piece.SetVertices(v);
            piece.SetNormals(n);
            piece.SetTriangles(t,0);
            piece.RecalculateBounds();
            result.Add(SaveMesh(piece,"fragmen_"+piece.name));
        }
        return result;
    }

    public static Mesh SaveMesh(Mesh mesh,string name)
    {
        System.IO.Directory.CreateDirectory("Assets/Art/Models/Generated");
        string path="Assets/Art/Models/Generated/"+name+".asset";
        var existing=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (!existing)
        {
            AssetDatabase.CreateAsset(mesh,path);
            return mesh;
        }
        EditorUtility.CopySerialized(mesh,existing);
        Object.DestroyImmediate(mesh);
        return existing;
    }

    // ---------- Gelas ----------
    // Gelas jauh lebih tinggi dari kubus garam, seperti perbandingan ukuran aslinya.
    const float GlassSize=1.725f;
    const float SaltSize=.54f;

    // Gelas tim berisi tiga es. Air dipindahkan dari gelas kedua di file yang sama.
    static GameObject GlassCup(GameObject root,float melt,float water)
    {
        var model=TeamNode("GlassCup.fbx","GlassCup_Ice","GlassCup_Water");
        var glass=model.transform.Find("GlassCup_Ice");
        var other=model.transform.Find("GlassCup_Water");
        var fill=FindDeep(other,"WaterFill");
        fill.SetParent(glass,true);
        fill.position+=glass.position-other.position;
        Object.DestroyImmediate(other.gameObject);
        Fit(model,GlassSize);
        var waterBounds=fill.GetComponent<Renderer>().bounds;
        var pivot=new GameObject("air");
        pivot.transform.SetParent(glass,false);
        pivot.transform.position=new Vector3(waterBounds.center.x,waterBounds.min.y,waterBounds.center.z);
        fill.SetParent(pivot.transform,true);
        var contents=root.AddComponent<GlassContents>();
        contents.ice=Enumerable.Range(0,glass.childCount).Select(glass.GetChild).Where(c => c.name.StartsWith("IceCube")).ToArray();
        contents.water=pivot.transform;
        contents.startMelt=melt;
        contents.startWater=water;
        return model;
    }

    // Bagian model tim yang belum punya material di Blender diberi material dari kode.
    // Namanya diawali prefix, misalnya "Elektroda" untuk Elektroda_1 dan Elektroda_2.
    static GameObject Unpainted(GameObject model,string prefix,Material material)
    {
        foreach (var renderer in model.GetComponentsInChildren<MeshRenderer>(true))
            if (renderer.name.StartsWith(prefix)) renderer.sharedMaterials=Enumerable.Repeat(material,Mathf.Max(1,renderer.sharedMaterials.Length)).ToArray();
        return model;
    }

    // ---------- Package 1 ----------
    static GameObject SaltCube()
    {
        // Model tim sudah diperkecil, jadi tulisan ditaruh di induk baru supaya ukurannya tidak ikut mengecil.
        var model=new GameObject("model");
        Fitted(TeamNode("salt.fbx","salt"),SaltSize).transform.SetParent(model.transform,true);
        var bounds=BoundsOf(model);
        // Ukuran tulisan mengikuti sisi kubus, supaya tetap muat di atasnya.
        Label3D(model,"SALT",new Vector3(0f,bounds.max.y+.005f,0f),new Vector3(90f,0f,0f),SaltSize*2f,Hex("#8FA9B3"));
        return model;
    }

    // ---------- Package 2 ----------
    public static void RebuildStrikerStrips()
    {
        SavePrefab(BuildItem(Catalog.Get("kertas_gosok")),ItemFolder+"kertas_gosok.prefab");
        AssetDatabase.SaveAssets();
    }

    static GameObject StrikerStrips()
    {
        var model=TeamNode("Korek.fbx","Korek_KertasGosok");
        var filter=model.GetComponentInChildren<MeshFilter>();
        var mesh=Object.Instantiate(filter.sharedMesh);
        mesh.name="StrikerStripsFlat";
        var vertices=mesh.vertices;
        var normals=mesh.normals;
        var tangents=mesh.tangents;
        var localToWorld=filter.transform.localToWorldMatrix;
        var worldToLocal=filter.transform.worldToLocalMatrix;
        var points=vertices.Select(localToWorld.MultiplyPoint3x4).ToArray();
        float middle=(points.Min(v => v.z)+points.Max(v => v.z))*.5f;
        foreach (int side in new[] { -1,1 })
        {
            var indices=Enumerable.Range(0,points.Length).Where(i => side*(points[i].z-middle)>0f).ToArray();
            if (indices.Length==0) throw new InvalidOperationException("Expected two striker strips on opposite sides of the sleeve.");
            var bounds=new Bounds(points[indices[0]],Vector3.zero);
            foreach (int i in indices) bounds.Encapsulate(points[i]);

            // Roll each outward-facing abrasive surface up and bring the pair closer.
            var rotation=Quaternion.AngleAxis(side*3f,Vector3.up)*Quaternion.AngleAxis(-side*90f,Vector3.right);
            var center=new Vector3(side*.00125f,bounds.extents.z,side*.0087f);
            foreach (int i in indices)
            {
                vertices[i]=worldToLocal.MultiplyPoint3x4(center+rotation*(points[i]-bounds.center));
                if (normals.Length==vertices.Length)
                    normals[i]=worldToLocal.MultiplyVector(rotation*localToWorld.MultiplyVector(normals[i])).normalized;
                if (tangents.Length==vertices.Length)
                {
                    var tangent=worldToLocal.MultiplyVector(rotation*localToWorld.MultiplyVector(tangents[i])).normalized;
                    tangents[i]=new Vector4(tangent.x,tangent.y,tangent.z,tangents[i].w);
                }
            }
        }
        mesh.vertices=vertices;
        if (normals.Length==vertices.Length) mesh.normals=normals;
        if (tangents.Length==vertices.Length) mesh.tangents=tangents;
        mesh.RecalculateBounds();
        const string path="Assets/Art/Models/StrikerStripsFlat.asset";
        var saved=AssetDatabase.LoadAssetAtPath<Mesh>(path);
        if (saved)
        {
            EditorUtility.CopySerialized(mesh,saved);
            Object.DestroyImmediate(mesh);
            EditorUtility.SetDirty(saved);
        }
        else
        {
            AssetDatabase.CreateAsset(mesh,path);
            saved=mesh;
        }
        filter.sharedMesh=saved;
        Fit(model,.75f);
        // The cutting mat sits slightly above the gameplay plane at y = 0.
        model.transform.position+=Vector3.up*.025f;
        return model;
    }

    static GameObject Wrapper()
    {
        var model=TeamNode("Korek.fbx","Korek_Selongsong");
        var gosok=FindDeep(model.transform,"Korek_KertasGosok");
        if (gosok) Object.DestroyImmediate(gosok.gameObject);
        return MatchboxOnMat(model,.85f);
    }

    static GameObject MatchboxOnMat(GameObject model,float size)
    {
        Fit(model,size);
        // The top of the cutting mat is above the gameplay plane.
        model.transform.position+=Vector3.up*.025f;
        return model;
    }

    static GameObject Lumps(string color)
    {
        var model=new GameObject("model");
        var material=Toon("gumpalan_"+color.Trim('#'),color);
        Part(model,PrimitiveType.Sphere,"Gumpal 1",new Vector3(-.12f,.12f,0f),Vector3.zero,new Vector3(.42f,.24f,.36f),material);
        Part(model,PrimitiveType.Sphere,"Gumpal 2",new Vector3(.16f,.1f,.08f),Vector3.zero,new Vector3(.34f,.2f,.3f),material);
        Part(model,PrimitiveType.Sphere,"Gumpal 3",new Vector3(.02f,.09f,-.16f),Vector3.zero,new Vector3(.28f,.18f,.26f),material);
        return model;
    }

    // Potongan kaleng. Kaleng utuh memakai model tim, dan potongannya memakai material yang sama
    // supaya warnanya ikut berubah kalau material kaleng diedit di Unity.
    static Material CanPaint => Toon("team_boba_bola___printed_aluminum","#82242A");
    static Material CanMetal => Toon("team_aluminum","#C9D2D6");

    static GameObject Can(bool painted,float height)
    {
        var model=new GameObject("model");
        var metal=CanMetal;
        float h=1.05f*height;
        Part(model,PrimitiveType.Cylinder,"Badan",new Vector3(0f,h*.5f,0f),Vector3.zero,new Vector3(.62f,h*.5f,.62f),painted ? CanPaint : metal);
        Part(model,PrimitiveType.Cylinder,"Tepi atas",new Vector3(0f,h,0f),Vector3.zero,new Vector3(.56f,.03f,.56f),metal);
        Part(model,PrimitiveType.Cylinder,"Tepi bawah",new Vector3(0f,.02f,0f),Vector3.zero,new Vector3(.56f,.02f,.56f),metal);
        return model;
    }

    // Telur kupas yang dibelah dua. Kuning telurnya masih menempel sampai belahan ini diklik.
    // Model tim hanya punya satu belahan, jadi belahan itu dipakai dua kali dengan sisi potongan menghadap atas.
    static GameObject HalvedEgg()
    {
        var model=new GameObject("model");
        for (int i=0;i<2;i++)
        {
            var half=TeamNode("egg.fbx","putih");
            half.name="Belahan "+(i+1);
            half.transform.rotation=Quaternion.Euler(90f,i==0 ? -12f : 16f,0f);
            var bounds=BoundsOf(half);
            half.transform.position+=new Vector3((i==0 ? -1f : 1f)*(bounds.extents.x+.08f)-bounds.center.x,0f,-bounds.center.z);
            half.transform.SetParent(model.transform,true);
        }
        return ScaledLike(model,TeamNode("egg.fbx","kupas"),.78f);
    }

    // Bagian kuning di potongan putih telur jadi cekungan, karena kuning telurnya keluar sebagai barang sendiri.
    static GameObject EggWhite()
    {
        var model=Fitted(TeamNode("egg.fbx","putih"),.8f);
        var hollow=Toon("cekungan_telur","#EFE9DC");
        Recolor(model,material => material.name.Contains("yellow") ? hollow : material);
        return model;
    }

    // Sisa kawat setelah kembang api terbakar. Model tim hanya punya kembang api utuh.
    static GameObject Sparkler()
    {
        var model=new GameObject("model");
        Part(model,PrimitiveType.Cylinder,"Kawat",new Vector3(0f,.06f,0f),new Vector3(0f,0f,90f),new Vector3(.035f,.8f,.035f),Toon("kawat","#5C6266"));
        return model;
    }

    // Tulisan SOAP memakai material dari model tim (hijau toska tua) supaya kontras dengan sabun mint.
    // Modelnya diputar supaya tulisan terbaca dari kamera.
    static GameObject Soap()
    {
        var model=TeamNode("soap.fbx","Cube.001","Text");
        model.transform.Rotate(0f,180f,0f,Space.World);
        return Fitted(model,.95f);
    }

    // Tulisan "Boba Bola" hanya ada di satu sisi kaleng; diputar supaya menghadap kamera.
    static GameObject FacingCamera(GameObject model)
    {
        model.transform.Rotate(0f,180f,0f,Space.World);
        return model;
    }

    // Kaleng yang catnya sudah terbakar: label diganti aluminium polos.
    static GameObject PlainCan(GameObject model)
    {
        var plain=CanMetal;
        Recolor(model,material => material.name.Contains("printed") ? plain : material);
        return model;
    }

    // ---------- Package 3 ----------
    static GameObject Electrodes(GameObject model) => Unpainted(model,"Elektroda",Toon("elektroda_logam","#B9C0C4"));

    // Rangka kamera yang sudah dibuka: cangkang belakang digeser supaya terlihat terpisah.
    static GameObject OpenCamera()
    {
        var model=Fitted(TeamNode(CameraModel,"Cangkang_depan","Cangkang_belakang"),1.3f);
        var front=FindDeep(model.transform,"Cangkang_depan");
        var back=FindDeep(model.transform,"Cangkang_belakang");
        var frontCenter=front.GetComponent<Renderer>().bounds.center;
        var backCenter=back.GetComponent<Renderer>().bounds.center;
        float side=Mathf.Sign(backCenter.z-frontCenter.z);
        back.position+=new Vector3(0f,0f,side*.45f);
        return Fitted(model,1.3f,true);
    }

    // Dibaringkan supaya lampu kecil ini tetap kelihatan dari kamera atas.
    static GameObject Indicator(bool lit)
    {
        var model=Laid(Electrodes(TeamNode(CameraModel,"Kaca_indikator","Elektroda_1","Elektroda_2")),.6f);
        if (lit)
        {
            var glow=Glowing("indikator_menyala",Hex("#FF7A2E"),.55f);
            foreach (var renderer in model.GetComponentsInChildren<MeshRenderer>(true))
                if (renderer.name.StartsWith("Kaca")) renderer.sharedMaterial=glow;
        }
        return model;
    }

    const float SackSize=1.45f;
    static GameObject FertilizerSack(bool opened)
    {
        string bodyName=opened ? "Pupuk_KarungKosong" : "Pupuk_KarungTertutup";
        string logoName=opened ? "Pupuk_KarungKosong_Daun" : "Pupuk_Daun";
        // The open sack already carries its logo as a child in the source model.
        var model=opened ? TeamNode("Pupuk.fbx",bodyName) : TeamNode("Pupuk.fbx",bodyName,logoName);
        var body=FindDeep(model.transform,bodyName).GetComponent<MeshRenderer>();
        var logo=FindDeep(model.transform,logoName).GetComponent<MeshRenderer>();
        // The gameplay camera sees the sack from negative Z.
        if (logo.bounds.center.z>body.bounds.center.z) FacingCamera(model);
        // Clear the sack's curved surface at the shallow viewing angle, preserving the Blender art.
        logo.transform.position+=Vector3.back*.006f;
        return model;
    }

    // Daging dan kulit ikut skala pisang utuh, supaya ukurannya nyambung setelah dikupas.
    // Posenya (rebahan di meja) sudah diatur di Pisang.fbx, jadi tidak dibaringkan lagi di sini.
    const float BananaSize=1.3f;
    static readonly string[] BananaPeel={ "Pisang_KulitBawah","Pisang_Kulit_1","Pisang_Kulit_2","Pisang_Kulit_3","Pisang_Kulit_4" };
    static GameObject BananaPart(params string[] nodes) => ScaledLike(TeamNode("Pisang.fbx",nodes),TeamNode("Pisang.fbx","Pisang_Utuh"),BananaSize);

    static GameObject Deflated()
    {
        var model=new GameObject("model");
        var rubber=Toon("karet_balon","#E5544B");
        Part(model,PrimitiveType.Sphere,"Karet",new Vector3(0f,.06f,0f),new Vector3(0f,25f,0f),new Vector3(.72f,.12f,.5f),rubber);
        Part(model,PrimitiveType.Sphere,"Simpul",new Vector3(.38f,.06f,.15f),Vector3.zero,Vector3.one*.12f,rubber);
        return model;
    }

    // ---------- Gas dan nyala ----------
    static GameObject GasModel(ItemDef def,GameObject root)
    {
        var model=new GameObject("model");
        bool flame=def.form==Form.Flame;
        var material=flame ? Glowing("nyala_"+def.id,def.color,.6f) : Glowing("gas_"+def.id,def.color,.15f);
        var puffs=new List<Transform>();
        int count=flame ? 8 : 9;
        for (int i=0;i<count;i++)
        {
            float t=i/(float)count;
            float angle=i*137.5f*Mathf.Deg2Rad;
            Vector3 position;
            float size;
            if (flame)
            {
                // Nyala berbentuk tetesan: lebar di bawah, runcing di atas.
                float height=t*.7f;
                float radius=.22f*(1f-t)+.03f;
                position=new Vector3(Mathf.Cos(angle)*radius*.6f,height,Mathf.Sin(angle)*radius*.6f);
                size=.42f*(1f-t*.75f);
            }
            else
            {
                float radius=.28f*Mathf.Sqrt(t+.1f);
                position=new Vector3(Mathf.Cos(angle)*radius,.1f*Mathf.Sin(i*2.1f),Mathf.Sin(angle)*radius);
                size=.34f+.12f*Mathf.Sin(i*1.7f);
            }
            var puff=Part(model,PrimitiveType.Sphere,"Gumpalan "+(i+1),position,Vector3.zero,Vector3.one*size,material);
            puffs.Add(puff.transform);
        }
        var cloud=root.AddComponent<GasCloud>();
        cloud.puffs=puffs.ToArray();
        cloud.flame=flame;
        cloud.hover=flame ? .25f : .55f;
        return model;
    }
}
