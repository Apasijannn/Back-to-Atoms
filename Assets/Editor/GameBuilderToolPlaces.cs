using TMPro;
using UnityEditor;
using UnityEngine;

// Gameplay dan Tutorial memakai mode bebas di ToolController: tombol mengambil alat ke tangan,
// klik kanan menjatuhkannya ke meja di bawah kursor, dan alat di meja bisa digeser atau diklik untuk dipakai lagi.
// Toolbar dibuat lebih kecil. Penanda ToolPlace menentukan tempat badan baterai pertama kali muncul,
// dan tempat alat lain turun kalau diganti sebelum sempat ditaruh.
// Posisi awal penanda sama dengan posisi bawaan alat. Bayangannya salinan mesh alat bertanda EditorOnly.
public static partial class GameBuilder
{
    public const float FreeToolbarScale=.8f;
    // Badan baterai muncul lebih ke tengah supaya terlihat jelas dari kamera game.
    static readonly Vector3 FreeBatterySpot=new Vector3(3.8f,0f,-3f);
    // Tempat pisau, blowtorch, dan blender, diatur di scene Gameplay. Tempat lama di pinggir meja kini tertutup dinding Latar.
    static readonly Vector3 FreeKnifeSpot=new Vector3(.46f,.1f,-2.29f);
    static readonly Vector3 FreeTorchSpot=new Vector3(.72f,0f,-.2f);
    static readonly Vector3 FreeBlenderSpot=new Vector3(-3.98f,0f,0f);

    // Dipanggil setelah HUD dibuat. Prefab alat dimuat ulang di sini, karena membuat scene baru bisa melepas aset yang dimuat sebelumnya.
    static void FreeToolTable(ToolController controller)
    {
        controller.freeTools=true;
        controller.knifeButton.transform.parent.localScale=Vector3.one*FreeToolbarScale;
        var tools=LoadTools();
        var root=new GameObject("Tempat alat").transform;
        AddToolPlace(root,"Tempat pisau",ToolType.Knife,tools.knife.gameObject,FreeKnifeSpot);
        AddToolPlace(root,"Tempat blowtorch",ToolType.Torch,tools.torch.gameObject,FreeTorchSpot);
        AddToolPlace(root,"Tempat baterai",ToolType.Battery,tools.battery.gameObject,FreeBatterySpot);
        AddToolPlace(root,"Tempat blender",ToolType.Blender,tools.blender.gameObject,FreeBlenderSpot);
    }

    // Membangun ulang prefab alat saja (pisau, blowtorch, baterai, dan blender), misalnya setelah FBX alat diganti.
    // Scene tidak disentuh. Bayangan di penanda Gameplay dan Tutorial tidak ikut berubah.
    [MenuItem("Tools/Back to Atoms/Build Tools Only")]
    public static void BuildToolsOnly()
    {
        ToonSettingsAsset().Apply();
        PrepareTeamModels();
        BuildTools();
        AssetDatabase.SaveAssets();
        Debug.Log("Prefab alat selesai dibangun ulang.");
    }

    static void AddToolPlace(Transform root,string name,ToolType type,GameObject prefab,Vector3 position)
    {
        var place=new GameObject(name).AddComponent<ToolPlace>();
        place.type=type;
        place.transform.SetParent(root,false);
        place.transform.SetPositionAndRotation(position,prefab.transform.rotation);

        var look=new GameObject("Bayangan") { tag="EditorOnly" };
        look.transform.SetParent(place.transform,false);
        // Salinan sementara diletakkan di penanda, lalu tiap mesh disalin dengan posisi dunia yang sama.
        var copy=Object.Instantiate(prefab,position,prefab.transform.rotation);
        foreach (var renderer in copy.GetComponentsInChildren<MeshRenderer>())
        {
            var filter=renderer.GetComponent<MeshFilter>();
            if (!renderer.enabled || !filter || !filter.sharedMesh || renderer.GetComponent<TMP_Text>()) continue;
            var part=new GameObject(renderer.name,typeof(MeshFilter),typeof(MeshRenderer));
            part.transform.SetPositionAndRotation(renderer.transform.position,renderer.transform.rotation);
            part.transform.localScale=renderer.transform.lossyScale;
            part.transform.SetParent(look.transform,true);
            part.GetComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
            part.GetComponent<MeshRenderer>().sharedMaterials=renderer.sharedMaterials;
        }
        Object.DestroyImmediate(copy);
    }
}
