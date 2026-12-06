using System.Linq;
using UnityEditor;
using UnityEngine;

// Build WebGL dan Windows untuk dikumpulkan ke itch.io. Hasilnya di luar folder proyek: ARKAVIDIA/Builds.
public static partial class GameBuilder
{
    const string BuildFolder="../Builds/";

    [MenuItem("Tools/Back to Atoms/Build WebGL")]
    public static void BuildWebGL()
    {
        // Gzip dengan cadangan dekompresi supaya tetap jalan di itch.io tanpa pengaturan server.
        PlayerSettings.WebGL.compressionFormat=WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback=true;
        PlayerSettings.WebGL.template="PROJECT:UraiResponsive";
        Build(BuildTarget.WebGL,BuildFolder+"WebGL");
    }

    [MenuItem("Tools/Back to Atoms/Build Windows")]
    public static void BuildWindows() => Build(BuildTarget.StandaloneWindows64,BuildFolder+"Windows/BitsAndBonds.exe");

    static void Build(BuildTarget target,string path)
    {
        var scenes=EditorBuildSettings.scenes.Where(s => s.enabled).Select(s => s.path).ToArray();
        var report=BuildPipeline.BuildPlayer(scenes,path,target,BuildOptions.None);
        Debug.Log($"GameBuilder: build {target} {report.summary.result}, {report.summary.totalSize/1048576f:F1} MB, {report.summary.totalErrors} error → {path}");
        if (Application.isBatchMode && report.summary.result!=UnityEditor.Build.Reporting.BuildResult.Succeeded) EditorApplication.Exit(1);
    }
}
