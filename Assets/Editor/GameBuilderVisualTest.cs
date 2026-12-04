using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Scene tes visual: semua model tim beserta state-nya, dan contoh shader toon.
// Tidak ikut Build Game dan tidak masuk build. Setelah dibuat, scene ini boleh diubah bebas.
public static partial class GameBuilder
{
    public const string VisualScene="Assets/Scenes/VisualTest.unity";
    const string TestMaterialFolder="Assets/Art/Materials/Tes/";
    const float RowGap=1.9f;
    const float ItemGap=.5f;
    const float MinSlot=1.4f;

    // Objek tambahan dari file Blender yang bukan bagian model.
    // Blade_knife dan Handle_knife: draft pisau yang ikut ter-export di Pisau.fbx. Ukurannya 8x pisau asli.
    static readonly string[] JunkParts={ "Toon_Lantai","Toon_Sun","Blade_knife","Handle_knife" };

    class Preview
    {
        public string file;
        public float size;
        public int start=-1;
        public bool auto;
        public (string name,string[] parts)[] states=Array.Empty<(string,string[])>();
    }

    static Preview P(string file,float size,int start=-1,params (string,string[])[] states) => new Preview { file=file,size=size,start=start,states=states };
    static Preview Auto(string file,float size) => new Preview { file=file,size=size,auto=true };

    static string[] Numbered(string prefix,int count) => Enumerable.Range(1,count).Select(i => prefix+i).ToArray();

    // Ukuran mengikuti ukuran barang di game. State diambil dari bagian yang dipakai kode.
    static readonly Preview[] Previews=
    {
        // Alat
        P("Pisau.fbx",2.2f),
        P("Blowtorch.fbx",1.45f),
        P("setrum.fbx",1.45f,-1,("Badan",new[] { "Badan","Kutub_plus","Kutub_minus" }),("Capit merah",new[] { "capit_merah" }),("Capit hitam",new[] { "capit_hitam" })),
        P("blender.fbx",2.2f,-1,("Badan dan pisau",new[] { "base","blade","Cube" }),("Wadah dan tutup",new[] { "glass","lid" })),
        P("box.fbx",2f,-1,("Kardus",new[] { "Cube" }),("Tutup",new[] { "Plane","Plane.001","Plane.002" })),
        // Barang
        P("Pisang.fbx",1.3f,0,("Pisang utuh",new[] { "Pisang_Utuh" }),("Daging",new[] { "Pisang_Daging" }),
            ("Kulit",new[] { "Pisang_KulitBawah","Pisang_Kulit_1","Pisang_Kulit_2","Pisang_Kulit_3","Pisang_Kulit_4" })),
        P("GlassCup.fbx",1f,0,("Gelas es",new[] { "GlassCup_Ice" }),("Gelas air",new[] { "GlassCup_Water" })),
        P("salt.fbx",.72f),
        P("egg.fbx",.8f,0,("Telur",new[] { "telur" }),("Telur kupas",new[] { "kupas" }),("Belahan",new[] { "putih" }),("Kuning",new[] { "yellow" }),("Cangkang",new[] { "shell" })),
        P("Korek.fbx",.95f,0,("Korek",new[] { "Korek" }),("Selongsong",new[] { "Korek_Selongsong","Korek_Label","Korek_Logo" }),("Laci",new[] { "Korek_Laci" }),
            ("Batang korek",Numbered("Korek_Batang_",20)),("Kertas gosok",new[] { "Korek_KertasGosok" }),("Objek lain",new[] { "LaciKorek","SelongsongKorek" })),
        P("kembang_api.fbx",1.6f),
        P("Toothpaste.fbx",1.3f,0,("Tube isi",new[] { "PastaGigi_Tube","PastaGigi_Tutup" }),("Tube kosong",new[] { "PastaGigi_TubeKosong" }),("Tutup",new[] { "PastaGigi_Tutup" }),
            ("Pasta",new[] { "PastaGigi_Pasta" }),("Objek lain",new[] { "Cylinder","Toothpaste_tube" })),
        P("can.fbx",1f),
        P("soap.fbx",.9f),
        P("camera.fbx",1.1f,-1,("Rangka",new[] { "Cangkang_depan","Cangkang_belakang" }),("Baterai",new[] { "Tabung_baterai","Tutup_plus","Lembaran_litium" }),
            ("Tabung baterai",new[] { "Tabung_baterai","Tutup_plus" }),("Lembaran litium",new[] { "Lembaran_litium" }),("Lampu indikator",new[] { "Kaca_indikator","Elektroda_1","Elektroda_2" })),
        P("bohlam.fbx",.9f,-1,("Kaca",new[] { "Kaca_bohlam" }),("Dudukan dan filamen",new[] { "Dudukan_bohlam","Filamen" })),
        P("balloon_toon.fbx",1.55f),
        P("Pupuk.fbx",1.6f,0,("Karung tertutup",new[] { "Pupuk_KarungTertutup","Pupuk_Daun" }),("Karung kosong",new[] { "Pupuk_KarungKosong","Pupuk_KarungKosong_Daun" })),
        P("Emerald.fbx",.95f),
        // Hasil: tiap bagian di file menjadi satu state.
        Auto("abu_lelehan_butiran_fragmen.fbx",.9f),
        Auto("Serbuk_Bubur_lelehan_kerak.fbx",1f),
    };

    [MenuItem("Tools/Back to Atoms/Buat Scene Tes Visual")]
    static void VisualSceneFromMenu()
    {
        if (File.Exists(VisualScene) && !EditorUtility.DisplayDialog("Scene tes visual sudah ada",
            "Scene lama akan diganti, dan semua perubahanmu di scene itu hilang. Material tidak ikut terhapus. Lanjut?","Ganti","Batal")) return;
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        BuildVisualScene();
    }

    // Dipakai juga lewat -executeMethod GameBuilder.BuildVisualScene.
    public static void BuildVisualScene()
    {
        PrepareTeamModels();
        Directory.CreateDirectory(TestMaterialFolder);
        Directory.CreateDirectory(Path.GetDirectoryName(VisualScene));
        AssetDatabase.Refresh();

        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=Environment(Hex("#DDEBE6"));
        Object.DestroyImmediate(GameObject.Find("Meja"));
        var root=new GameObject("Tes visual").transform;

        float z=0f;
        Header(root,"SHADER EXAMPLES",z);
        z+=ShaderRow(root,z)+RowGap;
        foreach (var section in TeamSections())
        {
            z+=.6f;
            Header(root,section.title.ToUpperInvariant(),z);
            z+=.9f;
            foreach (var spec in section.models)
            {
                float depth=ModelRow(root,spec,z);
                if (depth>0f) z+=depth+RowGap;
            }
        }

        var all=BoundsOf(root.gameObject);
        var floor=new GameObject("Lantai");
        floor.transform.SetParent(root,false);
        Part(floor,PrimitiveType.Cube,"Permukaan",new Vector3(all.center.x,-.25f,all.center.z),Vector3.zero,new Vector3(all.size.x+6f,.5f,all.size.z+6f),Toon("meja_kayu","#E8DCC8"));
        Label3D(root.gameObject,"Select a model and use StatePreview in the Inspector to change its state.  See Assets/Art/Shaders/PANDUAN_SHADER.md",
            new Vector3(5f,.01f,-1.9f),new Vector3(90f,0f,0f),2.4f,Ink).rectTransform.sizeDelta=new Vector2(16f,.4f);
        // Kamera game melihat baris contoh shader dengan sudut dan ukuran yang sama seperti di Gameplay.
        camera.transform.position=new Vector3(5f,10f,-12.8f);

        EditorSceneManager.SaveScene(scene,VisualScene);
        AssetDatabase.SaveAssets();
        Debug.Log("GameBuilder: scene tes visual selesai di "+VisualScene);
    }

    static IEnumerable<(string title,List<Preview> models)> TeamSections()
    {
        var files=Directory.GetFiles(TeamPath,"*.fbx",SearchOption.AllDirectories)
            .Where(path => path.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase))
            .Select(path => path.Replace('\\','/')).ToList();
        string Folder(string path) => Path.GetFileName(Path.GetDirectoryName(path));
        // Urutan bagian: Alat, Barang, Hasil, lalu folder lain kalau ada.
        var order=new List<string> { "Alat","Barang","Hasil" };
        order.AddRange(files.Select(Folder).Distinct().Where(folder => !order.Contains(folder)).OrderBy(folder => folder));
        foreach (var folder in order)
        {
            var inFolder=files.Where(path => Folder(path)==folder).ToList();
            if (inFolder.Count==0) continue;
            var models=Previews.Where(spec => inFolder.Any(path => SameFile(path,spec.file))).ToList();
            // File baru yang belum ada di daftar tetap ditampilkan, dengan state otomatis.
            models.AddRange(inFolder.Where(path => !Previews.Any(spec => SameFile(path,spec.file))).Select(path => Auto(Path.GetFileName(path),1f)));
            string title=folder switch { "Alat" => "Tools","Barang" => "Items","Hasil" => "Results",_ => folder };
            yield return (title,models);
        }
    }

    static bool SameFile(string path,string file) => string.Equals(Path.GetFileName(path),file,StringComparison.OrdinalIgnoreCase);

    static void Header(Transform root,string text,float z)
    {
        var label=Label3D(root.gameObject,text,new Vector3(-1.2f,.01f,z+.2f),new Vector3(90f,0f,0f),5f,Ink);
        label.alignment=TMPro.TextAlignmentOptions.Right;
        label.rectTransform.pivot=new Vector2(1f,.5f);
        label.rectTransform.sizeDelta=new Vector2(4f,.6f);
    }

    // ---------- Model tim ----------
    // Satu baris per file: model dengan state awal, lalu salinan untuk tiap state.
    static float ModelRow(Transform root,Preview spec,float z)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(TeamFile(spec.file));
        if (!asset)
        {
            Debug.LogWarning("GameBuilder: model tim tidak ditemukan: "+spec.file);
            return 0f;
        }
        var states=spec.auto ? AutoStates(asset) : spec.states.Select(state => new StatePreview.State { name=state.name,parts=state.parts.ToList() }).ToList();
        float scale=ScaleFor(asset,states,spec);
        var row=new GameObject(Path.GetFileNameWithoutExtension(spec.file)).transform;
        row.SetParent(root,false);
        var title=Label3D(row.gameObject,spec.file,new Vector3(-1.2f,.01f,z),new Vector3(90f,0f,0f),3f,Muted);
        title.alignment=TMPro.TextAlignmentOptions.Right;
        title.rectTransform.pivot=new Vector2(1f,.5f);
        title.rectTransform.sizeDelta=new Vector2(4f,.4f);

        float x=0f,depth=0f;
        var shown=new List<int> { spec.auto ? -1 : spec.start };
        shown.AddRange(Enumerable.Range(0,states.Count).Where(index => index!=shown[0]));
        foreach (int index in shown)
        {
            var holder=Holder(row,asset,states,index,scale,out var bounds);
            if (holder==null) continue;
            // Barang kecil tetap diberi tempat selebar label.
            float slot=Mathf.Max(bounds.size.x,MinSlot);
            holder.position=new Vector3(x+slot*.5f,0f,z+bounds.extents.z);
            if (SameFile(spec.file,"box.fbx")) BoxColors(holder);
            string caption=index<0 ? "All" : states[index].name;
            if (caption=="Wadah dan tutup") caption="Pitcher and lid";
            Caption(holder.gameObject,caption,new Vector3(0f,.01f,-bounds.extents.z-.25f),slot);
            x+=slot+ItemGap;
            depth=Mathf.Max(depth,bounds.size.z);
        }
        return depth;
    }

    // Label rata di lantai. Teks panjang turun ke baris berikutnya, ke arah kamera.
    static void Caption(GameObject parent,string text,Vector3 position,float width)
    {
        var label=Label3D(parent,text,position,new Vector3(90f,0f,0f),2.4f,Ink);
        label.enableWordWrapping=true;
        label.alignment=TMPro.TextAlignmentOptions.Top;
        label.rectTransform.pivot=new Vector2(.5f,1f);
        label.rectTransform.sizeDelta=new Vector2(width,1f);
    }

    // Warna kardus di game dipasang kode (lihat Box di GameBuilderTools), jadi di sini disamakan.
    static void BoxColors(Transform holder)
    {
        var material=Toon("kardus","#C8A27A");
        var tape=Toon("selotip","#E9D9B8");
        foreach (var part in holder.GetComponentsInChildren<MeshRenderer>(true))
        {
            var slots=part.sharedMaterials;
            for (int i=0;i<slots.Length;i++)
                slots[i]=slots[i] && slots[i].name.ToLowerInvariant().Contains("selotip") ? tape : material;
            part.sharedMaterials=slots;
        }
    }

    // Model dibungkus objek induk, supaya posisi dan skala FBX tidak perlu diubah.
    static Transform Holder(Transform row,GameObject asset,List<StatePreview.State> states,int index,float scale,out Bounds bounds)
    {
        var holder=new GameObject(asset.name+" - "+(index<0 ? "Semua" : states[index].name)).transform;
        holder.SetParent(row,false);
        var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,holder);
        var preview=holder.gameObject.AddComponent<StatePreview>();
        preview.model=model.transform;
        preview.alwaysHidden=JunkParts.ToList();
        preview.states=states.Select(state => new StatePreview.State { name=state.name,parts=state.parts.ToList() }).ToList();
        preview.current=index;
        preview.Apply();
        model.transform.localScale*=scale;
        if (!VisibleBounds(model,out bounds))
        {
            Object.DestroyImmediate(holder.gameObject);
            return null;
        }
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        VisibleBounds(model,out bounds);
        return holder;
    }

    static float ScaleFor(GameObject asset,List<StatePreview.State> states,Preview spec)
    {
        var probe=(GameObject)PrefabUtility.InstantiatePrefab(asset);
        var preview=probe.AddComponent<StatePreview>();
        preview.model=probe.transform;
        preview.alwaysHidden=JunkParts.ToList();
        preview.states=states;
        float longest=0f;
        // Model biasa diukur dari state awal. Hasil diukur dari bagian terbesarnya.
        foreach (int index in spec.auto ? Enumerable.Range(0,states.Count) : new[] { spec.start })
        {
            preview.current=index;
            preview.Apply();
            if (VisibleBounds(probe,out var bounds)) longest=Mathf.Max(longest,bounds.size.x,bounds.size.y,bounds.size.z);
        }
        Object.DestroyImmediate(probe);
        return longest>0f ? spec.size/longest : 1f;
    }

    static bool VisibleBounds(GameObject model,out Bounds bounds)
    {
        var renderers=model.GetComponentsInChildren<Renderer>().Where(renderer => renderer.enabled).ToArray();
        bounds=renderers.Length>0 ? renderers[0].bounds : default;
        foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
        return renderers.Length>0;
    }

    // Tiap bagian langsung di bawah akar (atau di bawah satu-satunya grup) menjadi satu state.
    static List<StatePreview.State> AutoStates(GameObject asset)
    {
        bool Junk(Transform part) => JunkParts.Contains(part.name) || part.GetComponent<Camera>() || part.GetComponent<Light>();
        bool Visible(Transform part) => !Junk(part) && part.GetComponentsInChildren<Renderer>(true).Length>0;
        var parent=asset.transform;
        while (true)
        {
            var parts=parent.Cast<Transform>().Where(Visible).ToList();
            if (parts.Count!=1 || parts[0].GetComponent<Renderer>()) break;
            parent=parts[0];
        }
        return parent.Cast<Transform>().Where(Visible).Select(part => new StatePreview.State { name=part.name,parts=new List<string> { part.name } }).ToList();
    }

    // ---------- Contoh shader ----------
    static float ShaderRow(Transform root,float z)
    {
        var row=new GameObject("Contoh shader").transform;
        row.SetParent(root,false);
        var samples=new (string name,string caption,Material material,bool cone)[]
        {
            ("Dasar","Default",TestMaterial("tes_dasar",material => { }),false),
            ("Bayangan 0.38","Shade 0.38\n_Shade",TestMaterial("tes_bayangan_038",material => material.SetFloat("_Shade",.38f)),false),
            ("Bayangan 0.8","Shade 0.8\n_Shade",TestMaterial("tes_bayangan_08",material => material.SetFloat("_Shade",.8f)),false),
            ("Highlight 1","Highlight 1\n_Highlight",TestMaterial("tes_highlight",material => material.SetFloat("_Highlight",1f)),false),
            ("Gosong","Charred\n_Char",TestMaterial("tes_gosong",material => Burn(material,1f,0f)),false),
            ("Panas","Heat\n_Heat",TestMaterial("tes_panas",material => Burn(material,.6f,1f)),false),
            ("Nyala","Glow\n_Glow",TestMaterial("tes_nyala",material =>
            {
                material.SetColor("_GlowColor",Hex("#FF9B4A"));
                material.SetFloat("_Glow",1.2f);
            }),false),
            ("Transparan","Transparent\nglass mode",TestMaterial("tes_transparan",Transparent),false),
            ("Sisi dalam 0.28","Interior 0.28\n_Inside",TestMaterial("tes_sisi_dalam",material => { }),true),
            ("Sisi dalam 0.7","Interior 0.7\n_Inside",TestMaterial("tes_sisi_dalam_07",material => material.SetFloat("_Inside",.7f)),true),
        };
        var cone=AssetDatabase.LoadAssetAtPath<Mesh>("Assets/Art/Models/Generated/kerucut.asset");
        float x=0f;
        foreach (var sample in samples)
        {
            var holder=new GameObject(sample.name);
            holder.transform.SetParent(row,false);
            holder.transform.localPosition=new Vector3(x+.5f,0f,z+.5f);
            if (sample.cone && cone)
            {
                var shape=new GameObject("Kerucut terbuka",typeof(MeshFilter),typeof(MeshRenderer));
                shape.transform.SetParent(holder.transform,false);
                shape.transform.localPosition=new Vector3(0f,.45f,0f);
                // Mulut kerucut dihadapkan ke atas dan ke kamera, supaya sisi dalamnya terlihat.
                shape.transform.localRotation=Quaternion.Euler(130f,0f,0f);
                shape.transform.localScale=new Vector3(1f,.35f,1f);
                shape.GetComponent<MeshFilter>().sharedMesh=cone;
                shape.GetComponent<MeshRenderer>().sharedMaterial=sample.material;
            }
            else Part(holder,PrimitiveType.Sphere,"Bola",new Vector3(0f,.5f,0f),Vector3.zero,Vector3.one,sample.material);
            Caption(holder,sample.caption,new Vector3(0f,.01f,-.25f),1.8f);
            x+=2f;
        }
        return 1.6f;
    }

    // Material tes hanya dibuat kalau belum ada, jadi hasil utak-atikmu tidak tertimpa.
    static Material TestMaterial(string name,Action<Material> setup)
    {
        string path=TestMaterialFolder+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material) return material;
        material=new Material(Shader.Find("Urai/Item Toon"));
        material.SetColor("_BaseColor",Hex("#7FB8A4"));
        setup(material);
        AssetDatabase.CreateAsset(material,path);
        return material;
    }

    static void Burn(Material material,float charAmount,float heat)
    {
        material.SetFloat("_Char",charAmount);
        material.SetFloat("_Heat",heat);
        // Titik api di puncak bola (object space), jadi hanya bagian atas yang terbakar.
        material.SetVector("_BurnCenter",new Vector4(0f,.5f,0f,0f));
        material.SetFloat("_BurnRadius",.75f);
    }

    static void Transparent(Material material)
    {
        var color=material.GetColor("_BaseColor");
        color.a=.45f;
        material.SetColor("_BaseColor",color);
        material.SetFloat("_Cull",(float)CullMode.Back);
        material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite",0f);
        material.SetOverrideTag("RenderType","Transparent");
        material.renderQueue=(int)RenderQueue.Transparent;
        material.SetShaderPassEnabled("ShadowCaster",false);
        material.SetShaderPassEnabled("DepthOnly",false);
        material.SetShaderPassEnabled("DepthNormalsOnly",false);
    }

    // ---------- Simpan material ----------
    // Material yang di-drag ke model di scene hanya berlaku di scene itu.
    // Menu ini menyalinnya ke pengaturan FBX (tab Materials), supaya Build Game ikut memakainya.
    [MenuItem("Tools/Back to Atoms/Simpan material scene ke FBX")]
    public static void SaveSceneMaterials()
    {
        var changes=new Dictionary<string,Dictionary<string,Material>>();
        var changed=new List<Renderer>();
        var notes=new List<string>();
        foreach (var renderer in Object.FindObjectsByType<Renderer>(FindObjectsInactive.Include,FindObjectsSortMode.None))
        {
            var source=PrefabUtility.GetCorrespondingObjectFromSource(renderer);
            if (!source) continue;
            string path=AssetDatabase.GetAssetPath(source);
            if (!path.StartsWith(TeamPath) || !path.EndsWith(".fbx",StringComparison.OrdinalIgnoreCase)) continue;
            var before=source.sharedMaterials;
            var now=renderer.sharedMaterials;
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            var map=importer.GetExternalObjectMap();
            for (int i=0;i<Mathf.Min(before.Length,now.Length);i++)
            {
                if (!now[i] || now[i]==before[i]) continue;
                if (SameFile(path,BatteryFile) || SameFile(path,"box.fbx"))
                {
                    notes.Add($"{Path.GetFileName(path)} {renderer.name}: dilewati, warnanya diatur dari kode.");
                    continue;
                }
                // Nama slot adalah nama material di file Blender.
                string slot=map.Where(pair => pair.Value==before[i]).Select(pair => pair.Key.name).FirstOrDefault() ?? before[i].name;
                if (!changes.TryGetValue(path,out var slots)) changes[path]=slots=new Dictionary<string,Material>();
                if (slots.TryGetValue(slot,out var other) && other!=now[i])
                    notes.Add($"{Path.GetFileName(path)} slot '{slot}': dipasang beda di beberapa objek, yang dipakai {now[i].name}.");
                slots[slot]=now[i];
                changed.Add(renderer);
            }
        }
        foreach (var (path,slots) in changes.Select(pair => (pair.Key,pair.Value)))
        {
            var importer=(ModelImporter)AssetImporter.GetAtPath(path);
            foreach (var (slot,material) in slots.Select(pair => (pair.Key,pair.Value)))
            {
                var id=new AssetImporter.SourceAssetIdentifier(typeof(Material),slot);
                importer.RemoveRemap(id);
                importer.AddRemap(id,material);
                notes.Add($"{Path.GetFileName(path)} slot '{slot}' -> {material.name}");
            }
            importer.SaveAndReimport();
        }
        // Setelah FBX memakai material yang sama, pilihan di scene tidak perlu disimpan dobel.
        foreach (var renderer in changed.Distinct().Where(renderer => renderer))
        {
            var property=new SerializedObject(renderer).FindProperty("m_Materials");
            if (property.prefabOverride) PrefabUtility.RevertPropertyOverride(property,InteractionMode.UserAction);
        }
        string message=notes.Count>0 ? string.Join("\n",notes) : "Tidak ada material yang berbeda dari FBX.";
        Debug.Log("Simpan material scene ke FBX:\n"+message);
        if (!Application.isBatchMode) EditorUtility.DisplayDialog("Simpan material scene ke FBX",message+"\n\nJalankan Build Game supaya prefab ikut berubah.","OK");
    }
}
