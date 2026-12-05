using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Membuat semua prefab barang, alat, sprite UI, dan scene game dari model tim dan bentuk dasar Unity.
// Menu: Tools → Back to Atoms → Build Game. Aman dijalankan ulang. Warna material yang sudah diubah tidak ditimpa.
public static partial class GameBuilder
{
    public const string TeamPath="Assets/Art/Models/Team/";
    public const string MaterialFolder="Assets/Art/Materials/";
    public const string GeneratedMaterials="Assets/Art/Materials/Generated/";
    public const string ItemFolder="Assets/Prefabs/Items/";
    public const string ToolFolder="Assets/Prefabs/Tools/";
    public const string LibraryPath="Assets/Data/ItemLibrary.asset";
    public const string ToonSettingsPath="Assets/Art/Shaders/ToonSettings.asset";
    public const string FontPath="Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";

    public static readonly Color Ink=Hex("#2F3A40");

    [MenuItem("Tools/Back to Atoms/Build Game")]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        BuildAll();
    }

    // Dipakai juga lewat -executeMethod GameBuilder.BuildAll.
    public static void BuildAll()
    {
        // Dipasang paling awal, supaya ikon alat juga digambar dengan pengaturan toon yang sama.
        ToonSettingsAsset().Apply();
        PrepareTeamModels();
        BuildItems();
        BuildTools();
        BuildUiSprites();
        AssetDatabase.SaveAssets();
        // Prefab dimuat ulang dari disk, karena impor sprite bisa memuat ulang aset yang baru disimpan.
        var library=AssetDatabase.LoadAssetAtPath<ItemLibrary>(LibraryPath);
        for (int i=0;i<library.items.Count;i++)
        {
            var entry=library.items[i];
            if (entry.prefab) continue;
            entry.prefab=AssetDatabase.LoadAssetAtPath<Item>(ItemFolder+entry.id+".prefab");
            library.items[i]=entry;
        }
        library.box=AssetDatabase.LoadAssetAtPath<TableItem>(ToolFolder+"kardus.prefab");
        EditorUtility.SetDirty(library);
        AssetDatabase.SaveAssets();
        var tools=LoadTools();
        RenderToolIcons(tools);
        BuildScenes(library,tools);
        AssetDatabase.SaveAssets();
        Debug.Log("GameBuilder: selesai.");
    }

    // Pengaturan toon untuk semua barang. Dibuat sekali, setelah itu nilainya tidak pernah ditimpa.
    public static ToonSettings ToonSettingsAsset()
    {
        var settings=AssetDatabase.LoadAssetAtPath<ToonSettings>(ToonSettingsPath);
        if (settings) return settings;
        settings=ScriptableObject.CreateInstance<ToonSettings>();
        AssetDatabase.CreateAsset(settings,ToonSettingsPath);
        AssetDatabase.SaveAssets();
        return settings;
    }

    // ---------- Material ----------
    public static Material Toon(string name,Color color,bool overwrite=false)
    {
        string path=GeneratedMaterials+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        bool isNew=!material;
        if (isNew)
        {
            // Warna diisi sebelum aset dibuat, supaya tidak tersimpan putih kalau build berhenti di tengah.
            material=new Material(Shader.Find("Urai/Item Toon"));
            material.SetColor("_BaseColor",color);
            AssetDatabase.CreateAsset(material,path);
        }
        else if (overwrite)
        {
            material.SetColor("_BaseColor",color);
            EditorUtility.SetDirty(material);
        }
        return material;
    }

    public static Material Toon(string name,string color) => Toon(name,Hex(color));

    public static Material Glass(string name,Color color)
    {
        var material=Toon(name,color,true);
        material.SetFloat("_Cull",(float)CullMode.Back);
        material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite",0f);
        material.SetOverrideTag("RenderType","Transparent");
        material.renderQueue=(int)RenderQueue.Transparent;
        material.SetShaderPassEnabled("ShadowCaster",false);
        material.SetShaderPassEnabled("DepthOnly",false);
        material.SetShaderPassEnabled("DepthNormalsOnly",false);
        EditorUtility.SetDirty(material);
        return material;
    }

    public static Material Glowing(string name,Color color,float glow)
    {
        var material=Toon(name,color,true);
        material.SetColor("_GlowColor",color);
        material.SetFloat("_Glow",glow);
        EditorUtility.SetDirty(material);
        return material;
    }

    // Salinan material yang sudah gosong penuh, untuk prefab arang.
    static readonly Dictionary<Material,Material> charred=new Dictionary<Material,Material>();
    public static Material Charred(Material source)
    {
        if (charred.TryGetValue(source,out var result)) return result;
        string path=GeneratedMaterials+source.name+"_gosong.mat";
        result=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!result)
        {
            result=new Material(source);
            AssetDatabase.CreateAsset(result,path);
        }
        result.CopyPropertiesFromMaterial(source);
        result.SetFloat("_Char",1f);
        result.SetFloat("_BurnRadius",100f);
        result.SetVector("_BurnCenter",Vector4.zero);
        EditorUtility.SetDirty(result);
        charred[source]=result;
        return result;
    }

    public static void Recolor(GameObject root,Func<Material,Material> change)
    {
        foreach (var renderer in root.GetComponentsInChildren<Renderer>(true))
        {
            if (renderer is ParticleSystemRenderer) continue;
            var slots=renderer.sharedMaterials;
            for (int i=0;i<slots.Length;i++) if (slots[i]) slots[i]=change(slots[i]);
            renderer.sharedMaterials=slots;
        }
    }

    public static Material EffectMaterial()
    {
        string path=MaterialFolder+"efek.mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material) return material;
        material=new Material(Shader.Find("Universal Render Pipeline/Particles/Unlit"));
        AssetDatabase.CreateAsset(material,path);
        return material;
    }

    // Material unlit untuk kabel, garis pisau, dan zap.
    public static Material LineMaterial(string name,Color color)
    {
        string path=GeneratedMaterials+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!material)
        {
            material=new Material(Shader.Find("Universal Render Pipeline/Unlit"));
            AssetDatabase.CreateAsset(material,path);
        }
        material.SetColor("_BaseColor",color);
        EditorUtility.SetDirty(material);
        return material;
    }

    // ---------- Bentuk dasar ----------
    public static GameObject Part(GameObject root,PrimitiveType type,string name,Vector3 position,Vector3 angles,Vector3 scale,Material material,bool collider=false)
    {
        var part=GameObject.CreatePrimitive(type);
        part.name=name;
        part.transform.SetParent(root.transform,false);
        part.transform.localPosition=position;
        part.transform.localEulerAngles=angles;
        part.transform.localScale=scale;
        part.GetComponent<Renderer>().sharedMaterial=material;
        if (!collider) Object.DestroyImmediate(part.GetComponent<Collider>());
        return part;
    }

    public static TextMeshPro Label3D(GameObject root,string text,Vector3 position,Vector3 angles,float size,Color color)
    {
        var label=new GameObject("Tulisan",typeof(TextMeshPro)).GetComponent<TextMeshPro>();
        label.transform.SetParent(root.transform,false);
        label.transform.localPosition=position;
        label.transform.localEulerAngles=angles;
        label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        label.text=text;
        label.fontSize=size;
        label.fontStyle=FontStyles.Bold;
        label.alignment=TextAlignmentOptions.Center;
        label.color=color;
        label.rectTransform.sizeDelta=new Vector2(1.2f,.4f);
        label.enableWordWrapping=false;
        label.GetComponent<MeshRenderer>().shadowCastingMode=ShadowCastingMode.Off;
        return label;
    }

    public static GameObject SavePrefab(GameObject source,string path)
    {
        var prefab=PrefabUtility.SaveAsPrefabAsset(source,path);
        Object.DestroyImmediate(source);
        return prefab;
    }

    public static Bounds BoundsOf(GameObject root)
    {
        var renderers=root.GetComponentsInChildren<MeshRenderer>(true).Where(r => !r.GetComponent<TextMeshPro>()).ToArray();
        if (renderers.Length==0) return new Bounds(root.transform.position,Vector3.one*.5f);
        var bounds=renderers[0].bounds;
        foreach (var part in renderers) bounds.Encapsulate(part.bounds);
        return bounds;
    }

    // Model diskalakan sampai sisi terpanjangnya sama dengan size, lalu pivot dipindah ke tengah bawah.
    public static void Fit(GameObject model,float size,bool horizontalOnly=false)
    {
        var bounds=BoundsOf(model);
        float longest=horizontalOnly ? Mathf.Max(bounds.size.x,bounds.size.z) : Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z);
        if (longest>0f) model.transform.localScale*=size/longest;
        bounds=BoundsOf(model);
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
    }

    // Model yang berdiri dibaringkan, supaya sisi terpanjangnya sejajar meja.
    public static void LayDown(GameObject model)
    {
        var bounds=BoundsOf(model);
        if (bounds.size.y<=Mathf.Max(bounds.size.x,bounds.size.z)) return;
        var pivot=new GameObject("baring");
        pivot.transform.position=bounds.center;
        var parent=model.transform.parent;
        model.transform.SetParent(pivot.transform,true);
        pivot.transform.rotation=Quaternion.Euler(0f,0f,90f);
        model.transform.SetParent(parent,true);
        Object.DestroyImmediate(pivot);
    }

    public static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString(value,out var color);
        return color;
    }

    static string Safe(string value) => new string(value.Select(c => char.IsLetterOrDigit(c) ? char.ToLowerInvariant(c) : '_').ToArray()).Trim('_');

    // ---------- Model tim ----------
    static readonly string[] TeamModels=
    {
        "Pisang.fbx","Pisau.fbx","Blowtorch.fbx","GlassCup.fbx","Emerald.fbx","Korek.fbx","Pupuk.fbx","balloon_toon.fbx",
        "abu_lelehan_butiran_fragmen.fbx","Serbuk_Bubur_lelehan_kerak.fbx","setrum.fbx",
        "salt.fbx","egg.fbx","bohlam.fbx","camera.fbx","can.fbx","kembang_api.fbx","soap.fbx","Toothpaste.fbx",
    };

    // Kamera dan lampu dari file Blender tidak dipakai. Read/Write dibutuhkan untuk membelah mesh.
    // Material FBX diganti dengan material toon dengan warna yang sama.
    static void EnsureFolders()
    {
        bool created=false;
        foreach (var folder in new[] { GeneratedMaterials,ItemFolder,ToolFolder,"Assets/Data","Assets/Art/UI","Assets/Scenes" })
        {
            if (Directory.Exists(folder)) continue;
            Directory.CreateDirectory(folder);
            created=true;
        }
        if (created) AssetDatabase.Refresh();
    }

    static void PrepareTeamModels()
    {
        EnsureFolders();
        ColorBattery();
        foreach (var file in TeamModels)
        {
            string path=TeamFile(file);
            var importer=AssetImporter.GetAtPath(path) as ModelImporter;
            if (!importer)
            {
                Debug.LogWarning("GameBuilder: model tim tidak ditemukan: "+path);
                continue;
            }
            bool changed=false;
            if (importer.importCameras || importer.importLights || !importer.isReadable || importer.importAnimation)
            {
                importer.importCameras=false;
                importer.importLights=false;
                importer.isReadable=true;
                importer.importAnimation=false;
                changed=true;
            }
            // Remap ke material yang sudah dihapus dibuang dulu, supaya material FBX-nya muncul lagi lalu dibuat ulang.
            var broken=importer.GetExternalObjectMap().Where(pair => !pair.Value).Select(pair => pair.Key).ToList();
            foreach (var id in broken) importer.RemoveRemap(id);
            if (broken.Count>0 || changed)
            {
                importer.SaveAndReimport();
                changed=false;
            }
            var map=importer.GetExternalObjectMap();
            foreach (var material in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Material>())
            {
                var id=new AssetImporter.SourceAssetIdentifier(typeof(Material),material.name);
                if (map.TryGetValue(id,out var current) && current) continue;
                importer.AddRemap(id,TeamMaterial(material));
                changed=true;
            }
            if (changed) importer.SaveAndReimport();
        }
    }

    static Material TeamMaterial(Material source)
    {
        var color=source.HasProperty("_BaseColor") ? source.GetColor("_BaseColor") : source.color;
        string name="team_"+Safe(source.name);
        string lower=source.name.ToLowerInvariant();
        Material result;
        if (lower.Contains("water")) result=Glass(name,new Color(.55f,.8f,.95f,.72f));
        else if (lower.Contains("ice") || lower.Contains("frost")) result=Glass(name,new Color(.86f,.95f,1f,.85f));
        else if (lower.Contains("clear") || lower.StartsWith("kaca") || lower.Contains("glass")) result=Glass(name,new Color(.9f,.97f,1f,lower.Contains("bibir") ? .55f : .3f));
        else result=Toon(name,new Color(color.r,color.g,color.b,1f));
        // Tekstur dari Blender (logo, label kaleng) ikut dipakai kalau file gambarnya ada di project.
        if (source.HasProperty("_BaseMap") && source.GetTexture("_BaseMap"))
        {
            result.SetTexture("_BaseMap",source.GetTexture("_BaseMap"));
            // Warna asli texture yang dipakai. Warna dasar FBX (mis. merah kaleng) akan menimpa tulisan putih di label.
            result.SetColor("_BaseColor",Color.white);
            EditorUtility.SetDirty(result);
        }
        return result;
    }

    // Model tim boleh ditaruh di subfolder mana pun di dalam Team (Alat, Barang, Hasil), jadi dicari lewat nama file.
    public static string TeamFile(string file)
    {
        foreach (var path in Directory.GetFiles(TeamPath,file,SearchOption.AllDirectories))
            if (string.Equals(Path.GetFileName(path),file,StringComparison.OrdinalIgnoreCase)) return path.Replace('\\','/');
        return TeamPath+file;
    }

    // Mengambil bagian model tim berdasarkan nama. Hasilnya objek biasa, bukan prefab FBX.
    public static GameObject TeamNode(string file,params string[] names)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(TeamFile(file));
        if (!asset) throw new Exception("Model tim tidak ditemukan: "+file);
        var copy=Object.Instantiate(asset);
        var root=new GameObject("model");
        bool keepCopy=false;
        foreach (var name in names)
        {
            // Unity menggabungkan objek induk tunggal di FBX dengan objek akarnya.
            var node=copy.name.Replace("(Clone)","")==name ? copy.transform : FindDeep(copy.transform,name,copy.transform);
            if (!node) throw new Exception($"Bagian '{name}' tidak ditemukan di {file}");
            if (node==copy.transform) keepCopy=true;
            node.SetParent(root.transform,true);
        }
        if (keepCopy) copy.name=copy.name.Replace("(Clone)","");
        else Object.DestroyImmediate(copy);
        return root;
    }

    // Nama di FBX bisa berisi titik tengah atau spasi tambahan, jadi dicari dengan awalan juga.
    public static Transform FindDeep(Transform root,string name,Transform skip=null)
    {
        foreach (var child in root.GetComponentsInChildren<Transform>(true))
            if (child!=skip && child.name==name) return child;
        foreach (var child in root.GetComponentsInChildren<Transform>(true))
            if (child!=skip && (child.name.StartsWith(name,StringComparison.Ordinal) || child.name.Replace(" ","").Contains(name.Replace(" ","")))) return child;
        return null;
    }
}

public static partial class GameBuilder
{
    public static void PrepareTeamModelsPublic() => PrepareTeamModels();
}
