using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

public static class UraiSetup
{
    const string Root = "Assets/";
    static readonly string[] Scenes = { "MainMenu", "LevelSelect", "Gameplay" };

    [MenuItem("Tools/Urai/Build Project")]
    public static void BuildProject()
    {
        foreach (var folder in new[] { "Scripts", "Data", "Prefabs", "Scenes", "UI", "Materials", "Audio", "Editor", "Tests/EditMode" })
            Directory.CreateDirectory(Path.Combine(Application.dataPath, folder));

        UraiSceneFactory.BuildAssets();
        foreach (var sceneName in Scenes)
        {
            var scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            if (sceneName == "Gameplay") UraiSceneFactory.BuildGameplay();
            else if (sceneName == "MainMenu") UraiSceneFactory.BuildMainMenu();
            else UraiSceneFactory.BuildLevelSelect();
            EditorSceneManager.SaveScene(scene, Root + "Scenes/" + sceneName + ".unity");
        }
        EditorBuildSettings.scenes = System.Array.ConvertAll(Scenes, name =>
            new EditorBuildSettingsScene(Root + "Scenes/" + name + ".unity", true));
        PlayerSettings.defaultScreenWidth = 1920;
        PlayerSettings.defaultScreenHeight = 1080;
        PlayerSettings.defaultWebScreenWidth = 1920;
        PlayerSettings.defaultWebScreenHeight = 1080;
        PlayerSettings.WebGL.compressionFormat = WebGLCompressionFormat.Gzip;
        PlayerSettings.WebGL.decompressionFallback = true;
        PlayerSettings.WebGL.template = "PROJECT:UraiResponsive";
        AssetDatabase.SaveAssets();
    }
}
