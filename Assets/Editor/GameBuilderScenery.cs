using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Latar: meja dan pemandangan di sekitarnya, dalam satu prefab yang dipasang di Gameplay dan Tutorial.
// Prefab dan tekstur grid hanya dibuat kalau belum ada. Setelah itu isinya milikmu: Build Game tidak menimpanya.
public static partial class GameBuilder
{
    public const string SceneryPath="Assets/Prefabs/Scenery/Latar.prefab";
    const string TableGridPath="Assets/Art/Scenery/meja_grid.png";
    // Satu ulangan tekstur berisi 4 x 4 kotak 0,4 unit. Alas 10,4 x 9,6 jadi pas 26 x 24 kotak.
    const float GridTile=1.6f;
    const int GridPixels=512;

    // Objek di root scene yang dibuat Build Game. Objek lain dianggap pemandangan buatanmu.
    // "Meja" adalah meja lama sebelum ada Latar.
    static readonly string[] BuilderRoots=
    {
        "Kamera","Cahaya","Pengaturan toon","Suasana","Audio","Sistem","Barang","Garis pisau","Canvas","EventSystem","Tempat alat","Latar","Meja",
    };

    static GameObject PlaceScenery() => (GameObject)PrefabUtility.InstantiatePrefab(SceneryPrefab());

    public static GameObject SceneryPrefab()
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(SceneryPath);
        if (prefab) return prefab;
        Directory.CreateDirectory(Path.GetDirectoryName(SceneryPath));

        var root=new GameObject("Latar");
        var table=new GameObject("Meja");
        table.transform.SetParent(root.transform,false);
        Part(table,PrimitiveType.Cube,"Permukaan",new Vector3(0f,-.25f,0f),Vector3.zero,new Vector3(17.6f,.5f,13.2f),Toon("meja_kayu","#E8DCC8"),true);
        Part(table,PrimitiveType.Cube,"Tepi depan",new Vector3(0f,-.62f,-6.62f),Vector3.zero,new Vector3(17.8f,.3f,.3f),Toon("meja_tepi","#D6C3A3"));
        var board=Toon("alas_potong","#CFE8DF");
        board.SetTexture("_BaseMap",TableGrid());
        board.SetTextureScale("_BaseMap",new Vector2(10.4f/GridTile,9.6f/GridTile));
        EditorUtility.SetDirty(board);
        Part(table,PrimitiveType.Cube,"Alas potong",new Vector3(0f,.012f,-.25f),Vector3.zero,new Vector3(10.4f,.025f,9.6f),board);

        prefab=PrefabUtility.SaveAsPrefabAsset(root,SceneryPath);
        Object.DestroyImmediate(root);
        return prefab;
    }

    // Garis tipis dengan pinggir halus satu piksel. Mipmap dan anisotropic menjaga garis jauh tetap rapi di kamera miring.
    static Texture2D TableGrid()
    {
        var texture=AssetDatabase.LoadAssetAtPath<Texture2D>(TableGridPath);
        if (texture) return texture;
        Directory.CreateDirectory(Path.GetDirectoryName(TableGridPath));
        const float halfWidth=5.5f;
        float Line(int pixel)
        {
            float u=(pixel+.5f)/GridPixels;
            float distance=Mathf.Abs(u-Mathf.Round(u*4f)/4f)*GridPixels;
            return Mathf.Clamp01(halfWidth+.5f-distance);
        }
        var image=new Texture2D(GridPixels,GridPixels,TextureFormat.RGBA32,false);
        var pixels=new Color32[GridPixels*GridPixels];
        for (int y=0;y<GridPixels;y++)
            for (int x=0;x<GridPixels;x++)
            {
                // Sama terangnya dengan grid lama: dasar 97%, garis 90%. Warnanya dari material alas_potong.
                float shade=1f-(.03f+.07f*Mathf.Max(Line(x),Line(y)));
                pixels[y*GridPixels+x]=new Color(shade,shade,shade,1f);
            }
        image.SetPixels32(pixels);
        File.WriteAllBytes(TableGridPath,image.EncodeToPNG());
        Object.DestroyImmediate(image);
        AssetDatabase.ImportAsset(TableGridPath);
        var importer=(TextureImporter)AssetImporter.GetAtPath(TableGridPath);
        importer.textureType=TextureImporterType.Default;
        importer.wrapMode=TextureWrapMode.Repeat;
        importer.mipmapEnabled=true;
        importer.filterMode=FilterMode.Trilinear;
        importer.anisoLevel=8;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Texture2D>(TableGridPath);
    }

    // Build Game membuat ulang Gameplay dan Tutorial dari nol. Sebelum itu, isi Latar di kedua scene disimpan ke prefab-nya.
    // Objek baru yang ditaruh langsung di root scene ikut dipindah ke dalam Latar, jadi pemandangan buatanmu tidak hilang.
    static void KeepScenery()
    {
        foreach (var path in new[] { GameScene,TutorialScene })
        {
            if (!File.Exists(path)) continue;
            var scene=EditorSceneManager.OpenScene(path,OpenSceneMode.Single);
            var roots=scene.GetRootGameObjects();
            var scenery=roots.FirstOrDefault(root => root.name=="Latar" && PrefabUtility.IsAnyPrefabInstanceRoot(root));
            if (!scenery) continue;
            foreach (var root in roots)
            {
                if (BuilderRoots.Contains(root.name)) continue;
                root.transform.SetParent(scenery.transform,true);
                Debug.Log($"GameBuilder: {root.name} di {path} dipindah ke dalam Latar supaya tidak hilang.");
            }
            if (PrefabUtility.HasPrefabInstanceAnyOverrides(scenery,false))
                PrefabUtility.ApplyPrefabInstance(scenery,InteractionMode.AutomatedAction);
        }
    }
}
