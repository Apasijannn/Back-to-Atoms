using System.Linq;
using System.Text;
using UnityEditor;
using UnityEngine;

// Mencatat nama bagian dan ukuran model tim setelah diimpor. Dipakai saat menambah model baru.
public static class BuilderProbe
{
    [MenuItem("Tools/Back to Atoms/Debug/Log Team Models")]
    public static void Probe()
    {
        GameBuilder.PrepareTeamModelsPublic();
        var log=new StringBuilder();
        foreach (var path in AssetDatabase.FindAssets("t:Model",new[] { GameBuilder.TeamPath }).Select(AssetDatabase.GUIDToAssetPath))
        {
            var copy=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(path));
            log.AppendLine("== "+path);
            foreach (var renderer in copy.GetComponentsInChildren<Renderer>(true))
            {
                var b=renderer.bounds;
                log.AppendLine($"   {Path(renderer.transform)} size={b.size:F3} center={b.center:F3} mats={string.Join("|",renderer.sharedMaterials.Select(m => m ? m.name : "null"))}");
            }
            Object.DestroyImmediate(copy);
        }
        Debug.Log(log.ToString());
    }

    static string Path(Transform t) => t.parent ? Path(t.parent)+"/"+t.name : t.name;
}
