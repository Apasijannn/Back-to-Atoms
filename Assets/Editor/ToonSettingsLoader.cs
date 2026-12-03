using UnityEditor;
using UnityEditor.SceneManagement;

// Di editor, ToonSettings dipasang begitu Unity dibuka dan tiap scene dibuka,
// jadi scene tanpa objek ToonLook (misalnya scene tes lama) tetap memakai pengaturan yang sama.
[InitializeOnLoad]
static class ToonSettingsLoader
{
    static ToonSettingsLoader()
    {
        EditorApplication.delayCall+=Apply;
        EditorSceneManager.sceneOpened+=(scene,mode) => Apply();
    }

    static void Apply()
    {
        var settings=AssetDatabase.LoadAssetAtPath<ToonSettings>(GameBuilder.ToonSettingsPath);
        if (settings) settings.Apply();
    }
}
