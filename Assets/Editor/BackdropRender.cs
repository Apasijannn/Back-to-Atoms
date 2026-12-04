using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Merender latar 3D menu utama tanpa UI, misalnya untuk dipakai di file desain Figma.
public static class BackdropRender
{
    [MenuItem("Tools/Back to Atoms/Debug/Render Menu Backdrop")]
    public static void Run()
    {
        EditorSceneManager.OpenScene(GameBuilder.MenuScene);
        var camera=Camera.main;
        var target=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32) { antiAliasing=8 };
        camera.targetTexture=target;
        camera.Render();
        RenderTexture.active=target;
        var texture=new Texture2D(1920,1080,TextureFormat.RGB24,false);
        texture.ReadPixels(new Rect(0,0,1920,1080),0,0);
        texture.Apply();
        RenderTexture.active=null;
        camera.targetTexture=null;
        Directory.CreateDirectory("Logs");
        File.WriteAllBytes("Logs/menu_backdrop.png",texture.EncodeToPNG());
    }
}
