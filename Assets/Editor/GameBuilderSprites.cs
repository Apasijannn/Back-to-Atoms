using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Sprite UI digambar lewat kode (bentuk geometri), dan ikon alat dirender dari model 3D buatan tim.
// Tidak ada gambar dari AI.
public static partial class GameBuilder
{
    public const string SpriteFolder="Assets/Art/UI/Generated/";

    public static Sprite RoundSprite => LoadSprite("ui_round");
    public static Sprite ShadowSprite => LoadSprite("ui_shadow");
    public static Sprite CircleSprite => LoadSprite("ui_circle");
    public static Sprite RingSprite => LoadSprite("ui_ring");

    public static Sprite LoadSprite(string name) => AssetDatabase.LoadAssetAtPath<Sprite>(SpriteFolder+name+".png");

    static void BuildUiSprites()
    {
        Directory.CreateDirectory(SpriteFolder);
        // Panel bersudut bulat untuk 9-slice.
        Save("ui_round",128,(x,y) => Fill(RoundRect(x,y,.5f,.5f,.5f,.5f,.34f),128),44);
        Save("ui_shadow",128,(x,y) => Mathf.Pow(Mathf.Clamp01(1f-Mathf.Max(0f,RoundRect(x,y,.5f,.5f,.3f,.3f,.2f))/.2f),2.2f)*.55f,56);
        Save("ui_circle",128,(x,y) => Fill(Circle(x,y,.5f,.5f,.49f),128));
        // Garis tepi bersudut bulat untuk menyorot tombol di tutorial.
        Save("ui_outline",128,(x,y) => Fill(Mathf.Abs(RoundRect(x,y,.5f,.5f,.45f,.45f,.32f))-.03f,128),46);
        Save("ui_ring",128,(x,y) => Fill(Mathf.Abs(Circle(x,y,.5f,.5f,.44f))-.045f,128));
        Save("ui_grid",64,(x,y) => .03f+.07f*Mathf.Max(Line1D(x),Line1D(y)),0,true);

        // Ikon garis sederhana.
        Save("icon_menu",128,(x,y) => Fill(Mathf.Min(Mathf.Min(
            Capsule(x,y,.26f,.3f,.74f,.3f,.055f),Capsule(x,y,.26f,.5f,.74f,.5f,.055f)),Capsule(x,y,.26f,.7f,.74f,.7f,.055f)),128));
        Save("icon_close",128,(x,y) => Fill(Mathf.Min(Capsule(x,y,.3f,.3f,.7f,.7f,.06f),Capsule(x,y,.3f,.7f,.7f,.3f,.06f)),128));
        Save("icon_back",128,(x,y) => Fill(Mathf.Min(Capsule(x,y,.6f,.25f,.35f,.5f,.06f),Capsule(x,y,.35f,.5f,.6f,.75f,.06f)),128));
        Save("icon_collection",128,(x,y) => Fill(Mathf.Min(Mathf.Min(
            RoundRect(x,y,.35f,.35f,.12f,.12f,.04f),RoundRect(x,y,.65f,.35f,.12f,.12f,.04f)),Mathf.Min(
            RoundRect(x,y,.35f,.65f,.12f,.12f,.04f),RoundRect(x,y,.65f,.65f,.12f,.12f,.04f))),128));
        Save("icon_check",128,(x,y) => Fill(Mathf.Min(Capsule(x,y,.22f,.52f,.42f,.3f,.08f),Capsule(x,y,.42f,.3f,.78f,.72f,.08f)),128));
        // Bola lampu untuk kartu petunjuk.
        Save("icon_bulb",128,(x,y) => Fill(Mathf.Min(Mathf.Min(Circle(x,y,.5f,.6f,.24f),RoundRect(x,y,.5f,.3f,.11f,.1f,.04f)),
            Capsule(x,y,.42f,.15f,.58f,.15f,.035f)),128));
        Save("icon_clean",128,(x,y) => Fill(Mathf.Min(Star(x,y,.42f,.44f,.3f),Star(x,y,.74f,.74f,.14f)),128));
        Save("icon_settings",128,(x,y) =>
        {
            float gear=Circle(x,y,.5f,.5f,.27f);
            for (int i=0;i<8;i++)
            {
                float angle=i*Mathf.PI/4f;
                gear=Mathf.Min(gear,Capsule(x,y,.5f,.5f,.5f+Mathf.Cos(angle)*.34f,.5f+Mathf.Sin(angle)*.34f,.065f));
            }
            return Fill(Mathf.Max(gear,-Circle(x,y,.5f,.5f,.11f)),128);
        });
        Save("icon_hand",128,(x,y) => Fill(Mathf.Min(RoundRect(x,y,.5f,.62f,.2f,.2f,.1f),Mathf.Min(Mathf.Min(
            Capsule(x,y,.36f,.5f,.36f,.18f,.055f),Capsule(x,y,.47f,.5f,.47f,.13f,.055f)),Mathf.Min(
            Capsule(x,y,.58f,.5f,.58f,.16f,.055f),Capsule(x,y,.7f,.62f,.82f,.42f,.055f)))),128));
        // Logo atom: tiga orbit dan inti.
        Save("logo_atom",256,(x,y) =>
        {
            float d=Circle(x,y,.5f,.5f,.085f);
            for (int i=0;i<3;i++) d=Mathf.Min(d,Mathf.Abs(Ellipse(x,y,.5f,.5f,.42f,.15f,i*Mathf.PI/3f))-.018f);
            return Fill(d,256);
        });
        AssetDatabase.Refresh();
        foreach (var name in new[] { "ui_round","ui_shadow" }) SetBorder(name,name=="ui_round" ? 44 : 56);
    }

    // ---------- Bentuk (jarak bertanda, satuan 0–1) ----------
    static float Fill(float distance,int size) => Mathf.Clamp01(.5f-distance*size);
    static float Circle(float x,float y,float cx,float cy,float r) => Mathf.Sqrt((x-cx)*(x-cx)+(y-cy)*(y-cy))-r;

    static float RoundRect(float x,float y,float cx,float cy,float hw,float hh,float r)
    {
        float qx=Mathf.Abs(x-cx)-hw+r;
        float qy=Mathf.Abs(y-cy)-hh+r;
        return Mathf.Sqrt(Mathf.Max(qx,0f)*Mathf.Max(qx,0f)+Mathf.Max(qy,0f)*Mathf.Max(qy,0f))+Mathf.Min(Mathf.Max(qx,qy),0f)-r;
    }

    static float Capsule(float x,float y,float ax,float ay,float bx,float by,float r)
    {
        var p=new Vector2(x-ax,y-ay);
        var b=new Vector2(bx-ax,by-ay);
        float h=Mathf.Clamp01(Vector2.Dot(p,b)/Vector2.Dot(b,b));
        return (p-b*h).magnitude-r;
    }

    static float Star(float x,float y,float cx,float cy,float r)
    {
        // Bintang empat sudut dari dua belah ketupat yang dilengkungkan.
        float dx=Mathf.Abs(x-cx)/r;
        float dy=Mathf.Abs(y-cy)/r;
        float shape=Mathf.Pow(dx,.55f)+Mathf.Pow(dy,.55f);
        return (shape-1f)*r*.35f;
    }

    static float Ellipse(float x,float y,float cx,float cy,float a,float b,float angle)
    {
        float dx=x-cx;
        float dy=y-cy;
        float rx=dx*Mathf.Cos(angle)+dy*Mathf.Sin(angle);
        float ry=-dx*Mathf.Sin(angle)+dy*Mathf.Cos(angle);
        float k=Mathf.Sqrt(rx*rx/(a*a)+ry*ry/(b*b));
        return (k-1f)*Mathf.Min(a,b);
    }

    static float Line1D(float v)
    {
        float d=Mathf.Abs(v-Mathf.Round(v*4f)/4f)*64f;
        return Mathf.Clamp01(1.2f-d);
    }

    static void Save(string name,int size,Func<float,float,float> alpha,int border=0,bool opaque=false)
    {
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        var pixels=new Color32[size*size];
        for (int y=0;y<size;y++)
            for (int x=0;x<size;x++)
            {
                float a=Mathf.Clamp01(alpha((x+.5f)/size,(y+.5f)/size));
                pixels[y*size+x]=opaque ? new Color(1f-a,1f-a,1f-a,1f) : new Color(1f,1f,1f,a);
            }
        texture.SetPixels32(pixels);
        texture.Apply();
        File.WriteAllBytes(SpriteFolder+name+".png",texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        string path=SpriteFolder+name+".png";
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.alphaIsTransparency=true;
        importer.mipmapEnabled=opaque;
        importer.wrapMode=opaque ? TextureWrapMode.Repeat : TextureWrapMode.Clamp;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        if (border>0) importer.spriteBorder=new Vector4(border,border,border,border);
        importer.SaveAndReimport();
    }

    static void SetBorder(string name,int border)
    {
        var importer=(TextureImporter)AssetImporter.GetAtPath(SpriteFolder+name+".png");
        if (importer.spriteBorder.x==border) return;
        importer.spriteBorder=new Vector4(border,border,border,border);
        importer.SaveAndReimport();
    }

    // ---------- Ikon dari model 3D ----------
    [MenuItem("Tools/Back to Atoms/Render Front Tool Icons")]
    public static void RenderOrthographicToolIcons() => RenderOrthographicToolIcons(LoadTools());

    static void RenderOrthographicToolIcons(ToolSet tools)
    {
        if (EditorApplication.isPlayingOrWillChangePlaymode)
            throw new InvalidOperationException("Exit Play Mode before rendering tool icons.");
        if (!tools.knife || !tools.torch || !tools.blender || !tools.battery)
            throw new InvalidOperationException("The four tool prefabs are required to render the icons.");

        RenderIcon("icon_knife",tools.knife.gameObject,Quaternion.identity,512,0f);
        RenderIcon("icon_torch",tools.torch.gameObject,Quaternion.identity,512,0f);
        RenderIcon("icon_blender",tools.blender.gameObject,Quaternion.identity,512,0f);
        RenderIcon("icon_battery",tools.battery.gameObject,Quaternion.identity,512,0f);
    }

    static void RenderBoxIcon()
    {
        RenderIcon("icon_box",AssetDatabase.LoadAssetAtPath<GameObject>(ToolFolder+"kardus.prefab"),Quaternion.Euler(0f,-25f,0f));
    }

    public static void RenderIcon(string name,GameObject prefab,Quaternion turn,int size=256,float pitch=22f)
    {
        var holder=new GameObject("ikon");
        holder.transform.position=new Vector3(500f,0f,500f);
        var copy=Object.Instantiate(prefab,holder.transform);
        copy.transform.localPosition=Vector3.zero;
        copy.transform.localRotation=turn;
        foreach (var system in copy.GetComponentsInChildren<ParticleSystem>()) system.gameObject.SetActive(false);
        foreach (var line in copy.GetComponentsInChildren<LineRenderer>()) line.enabled=false;
        var bounds=BoundsOf(copy);

        var camera=new GameObject("kamera ikon",typeof(Camera)).GetComponent<Camera>();
        camera.transform.SetParent(holder.transform,false);
        camera.orthographic=true;
        camera.orthographicSize=Mathf.Max(bounds.extents.x,bounds.extents.y,bounds.extents.z)*1.15f;
        camera.transform.rotation=Quaternion.Euler(pitch,0f,0f);
        camera.transform.position=bounds.center-camera.transform.forward*20f;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=new Color(0f,0f,0f,0f);
        camera.nearClipPlane=.1f;
        camera.farClipPlane=60f;
        var light=new GameObject("cahaya ikon",typeof(Light)).GetComponent<Light>();
        light.transform.SetParent(holder.transform,false);
        light.type=LightType.Directional;
        light.intensity=1.2f;
        light.transform.rotation=Quaternion.Euler(45f,-30f,0f);

        var target=new RenderTexture(size,size,24,RenderTextureFormat.ARGB32);
        target.antiAliasing=1;
        camera.targetTexture=target;
        camera.Render();
        var previousTarget=RenderTexture.active;
        RenderTexture.active=target;
        var texture=new Texture2D(size,size,TextureFormat.RGBA32,false);
        texture.ReadPixels(new Rect(0,0,size,size),0,0);
        texture.Apply();
        RenderTexture.active=previousTarget;
        camera.targetTexture=null;
        var pixels=texture.GetPixels32();
        bool visible=Array.Exists(pixels,pixel => pixel.a!=0);
        if (visible) File.WriteAllBytes(SpriteFolder+name+".png",texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
        Object.DestroyImmediate(target);
        Object.DestroyImmediate(holder);
        if (!visible) throw new InvalidOperationException($"The render of {name} was empty.");

        string path=SpriteFolder+name+".png";
        AssetDatabase.ImportAsset(path);
        var importer=(TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType=TextureImporterType.Sprite;
        importer.alphaIsTransparency=true;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.SaveAndReimport();
    }
}
