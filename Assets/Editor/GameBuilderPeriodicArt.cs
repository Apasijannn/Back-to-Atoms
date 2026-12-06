using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object=UnityEngine.Object;

// Papan kayu dan penjepit di belakang kertas panel tabel periodik. Gambarnya dirender dari papan di meja
// (model tim dengan materialnya), tanpa kertas, dari atas. Render ulang lewat menu kalau model atau warnanya diganti.
public static partial class GameBuilder
{
    const string BoardArt="Assets/Art/UI/Periodic/papan.png";
    const string ClipArt="Assets/Art/UI/Periodic/penjepit.png";
    const int BoardArtWidth=2000;
    // Layer sementara supaya kamera render hanya melihat salinan papan.
    const int BoardArtLayer=31;

    [MenuItem("Tools/Back to Atoms/Render Periodic Board Art")]
    static void RenderPeriodicBoardArtMenu()
    {
        var tools=Object.FindFirstObjectByType<ToolController>();
        if (!tools || !tools.periodicBoard) throw new InvalidOperationException("Open Gameplay (or Tutorial) to render the board art.");
        RenderPeriodicBoardArt(tools.periodicBoard.gameObject);
    }

    public static void RenderPeriodicBoardArt(GameObject desk)
    {
        var copy=Object.Instantiate(desk,desk.transform.position+Vector3.up*300f,desk.transform.rotation);
        Camera camera=null;
        var hidden=new Material(Shader.Find("Urai/Item Toon"));
        try
        {
            foreach (var part in copy.GetComponentsInChildren<Transform>(true)) part.gameObject.layer=BoardArtLayer;
            foreach (var part in copy.GetComponentsInChildren<Transform>(true).Where(t => t.name==PeriodicSheetName)) part.gameObject.SetActive(false);

            // Material bening untuk bagian yang disembunyikan di satu render.
            hidden.SetColor("_BaseColor",new Color(1f,1f,1f,0f));
            hidden.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
            hidden.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
            hidden.SetFloat("_ZWrite",0f);
            hidden.SetOverrideTag("RenderType","Transparent");
            hidden.renderQueue=(int)RenderQueue.Transparent;
            hidden.SetShaderPassEnabled("ShadowCaster",false);
            hidden.SetShaderPassEnabled("DepthOnly",false);
            hidden.SetShaderPassEnabled("DepthNormalsOnly",false);

            var renderers=copy.GetComponentsInChildren<MeshRenderer>().Where(r => r.enabled && r.gameObject.activeInHierarchy).ToArray();
            var original=renderers.ToDictionary(r => r,r => r.sharedMaterials);
            string Role(Material material)
            {
                string name=material ? material.name.ToLowerInvariant() : "";
                if (name.Contains("paper") || name.Contains("print") || name.Contains("parchment")) return "paper";
                if (name.Contains("wood") || name.Contains("walnut") || name=="board") return "wood";
                return "clip";
            }
            Bounds? Area(string role)
            {
                Bounds? area=null;
                foreach (var renderer in renderers)
                    for (int i=0;i<original[renderer].Length;i++)
                    {
                        if (Role(original[renderer][i])!=role) continue;
                        var part=SubmeshBounds(renderer,i);
                        if (area is Bounds found) { found.Encapsulate(part); part=found; }
                        area=part;
                    }
                return area;
            }
            var paper=Area("paper") ?? throw new InvalidOperationException("The desk board has no paper slot.");
            var wood=Area("wood") ?? throw new InvalidOperationException("The desk board has no wood slot.");
            var all=wood;
            if (Area("clip") is Bounds clipBounds) all.Encapsulate(clipBounds);

            // Kamera ortografis dari atas. Kanan gambar = +X dunia, atas gambar = +Z dunia, sama seperti dari kamera game.
            camera=new GameObject("Kamera papan").AddComponent<Camera>();
            camera.orthographic=true;
            camera.cullingMask=1<<BoardArtLayer;
            camera.clearFlags=CameraClearFlags.SolidColor;
            camera.transform.SetPositionAndRotation(all.center+Vector3.up*20f,Quaternion.LookRotation(Vector3.down,Vector3.forward));
            camera.nearClipPlane=.1f;
            camera.farClipPlane=60f;
            float worldWidth=all.size.x*1.06f;
            float worldHeight=all.size.z*1.06f;
            int width=BoardArtWidth;
            int height=Mathf.RoundToInt(width*worldHeight/worldWidth);
            camera.orthographicSize=worldHeight/2f;
            camera.aspect=width/(float)height;
            var data=camera.GetUniversalAdditionalCameraData();
            data.renderPostProcessing=false;
            // Tanpa bayangan: shadow map di jarak render ini bergerigi, dan tepi papan menutupi kertas di game.
            data.renderShadows=false;
            var target=new RenderTexture(width,height,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.sRGB) {antiAliasing=8};
            camera.targetTexture=target;

            Color[] Capture(Color background)
            {
                camera.backgroundColor=background;
                camera.Render();
                RenderTexture.active=target;
                var texture=new Texture2D(width,height,TextureFormat.RGBA32,false);
                texture.ReadPixels(new Rect(0,0,width,height),0,0);
                texture.Apply();
                RenderTexture.active=null;
                var pixels=texture.GetPixels();
                Object.DestroyImmediate(texture);
                return pixels;
            }
            // Bagian lain dibuat bening.
            Color[] Pass(string visible)
            {
                foreach (var renderer in renderers)
                {
                    var materials=original[renderer].Select(m => Role(m)==visible ? m : hidden).ToArray();
                    renderer.sharedMaterials=materials;
                }
                // Dirender di atas hitam dan putih. Selisihnya memberi transparansi, jadi tepinya tetap halus.
                var black=Capture(Color.black);
                var white=Capture(Color.white);
                var result=new Color[black.Length];
                for (int i=0;i<black.Length;i++)
                {
                    float alpha=Mathf.Clamp01(1f-((white[i].r-black[i].r)+(white[i].g-black[i].g)+(white[i].b-black[i].b))/3f);
                    var color=alpha>.001f ? black[i]/alpha : Color.clear;
                    color.a=alpha;
                    result[i]=color;
                }
                return result;
            }
            var board=Pass("wood");
            var clip=Pass("clip");

            RectInt Opaque(Color[] pixels)
            {
                int x0=width,y0=height,x1=-1,y1=-1;
                for (int y=0;y<height;y++)
                    for (int x=0;x<width;x++)
                        if (pixels[y*width+x].a>.02f) { x0=Mathf.Min(x0,x); x1=Mathf.Max(x1,x); y0=Mathf.Min(y0,y); y1=Mathf.Max(y1,y); }
                return new RectInt(x0,y0,x1-x0+1,y1-y0+1);
            }
            Texture2D Crop(Color[] pixels,RectInt area)
            {
                var texture=new Texture2D(area.width,area.height,TextureFormat.RGBA32,false);
                var cropped=new Color[area.width*area.height];
                for (int y=0;y<area.height;y++)
                    for (int x=0;x<area.width;x++)
                    {
                        int sx=area.x+x,sy=area.y+y;
                        cropped[y*area.width+x]=sx>=0 && sx<width && sy>=0 && sy<height ? pixels[sy*width+sx] : Color.clear;
                    }
                texture.SetPixels(cropped);
                texture.Apply();
                return texture;
            }

            var boardArea=Opaque(board);
            // Tepi kayu di tiap sisi = jarak tepi kertas ke tepi papan. Bagian ini tidak ikut melar.
            Vector2 Pixel(Vector3 world) => (Vector2)camera.WorldToScreenPoint(world);
            var paperMin=Pixel(new Vector3(paper.min.x,paper.max.y,paper.min.z));
            var paperMax=Pixel(new Vector3(paper.max.x,paper.max.y,paper.max.z));
            var rim=new Vector4(
                Mathf.Round(paperMin.x-boardArea.xMin),
                Mathf.Round(paperMin.y-boardArea.yMin),
                Mathf.Round(boardArea.xMax-paperMax.x),
                Mathf.Round(boardArea.yMax-paperMax.y));
            camera.targetTexture=null;
            Object.DestroyImmediate(target);
            if (rim.x<=0f || rim.y<=0f || rim.z<=0f || rim.w<=0f) throw new InvalidOperationException("Board rim not found: "+rim);
            WritePng(BoardArt,Crop(board,boardArea));

            // Gambar penjepit diberi ruang kosong supaya tengah gambarnya tepat di tepi kiri papan, setinggi tengah papan.
            var clipArea=Opaque(clip);
            float middle=boardArea.y+boardArea.height/2f;
            int halfWidth=Mathf.CeilToInt(Mathf.Max(boardArea.xMin-clipArea.xMin,clipArea.xMax-boardArea.xMin));
            int halfHeight=Mathf.CeilToInt(Mathf.Max(middle-clipArea.yMin,clipArea.yMax-middle));
            WritePng(ClipArt,Crop(clip,new RectInt(boardArea.xMin-halfWidth,Mathf.RoundToInt(middle)-halfHeight,halfWidth*2,halfHeight*2)));

            AssetDatabase.Refresh();
            ImportUiSprite(BoardArt,rim);
            ImportUiSprite(ClipArt,Vector4.zero);
            Debug.Log($"Periodic board art: board {boardArea.width}x{boardArea.height}, rim {rim}, clip {halfWidth*2}x{halfHeight*2}");
        }
        finally
        {
            Object.DestroyImmediate(copy);
            if (camera) Object.DestroyImmediate(camera.gameObject);
            Object.DestroyImmediate(hidden);
        }
    }

    static void WritePng(string path,Texture2D texture)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path));
        File.WriteAllBytes(path,texture.EncodeToPNG());
        Object.DestroyImmediate(texture);
    }

    // Memasang papan dan penjepit di belakang kertas panel. Papan 9-slice: tepi kayunya tetap setebal di model,
    // bagian tengah mengikuti ukuran kertas. Mengembalikan tebal tepi bawah papan (unit canvas).
    public static float AddPeriodicBoardArt(RectTransform card)
    {
        var boardSprite=AssetDatabase.LoadAssetAtPath<Sprite>(BoardArt);
        var clipSprite=AssetDatabase.LoadAssetAtPath<Sprite>(ClipArt);
        if (!boardSprite || !clipSprite) return 0f;
        var center=new Vector2(.5f,.5f);
        var rim=boardSprite.border;
        // Satu piksel gambar = scale unit canvas. Kertas di gambar papan dianggap selebar kertas panel lama
        // (1180), jadi tebal tepi kayu tetap sama walaupun lebar kertas berubah.
        float scale=1180f/(boardSprite.rect.width-rim.x-rim.z);
        var size=PanelSize+new Vector2(rim.x+rim.z,rim.y+rim.w)*scale;
        var offset=new Vector2(rim.z-rim.x,rim.w-rim.y)*scale/2f;

        Image Layer(string name)
        {
            var rect=card.Find(name) as RectTransform;
            if (!rect) rect=Rect(card,name,center,Vector2.zero,Vector2.zero,center);
            var image=rect.GetComponent<Image>();
            if (!image) image=rect.gameObject.AddComponent<Image>();
            image.color=Color.white;
            // Klik di papan tidak menutup panel.
            image.raycastTarget=true;
            return image;
        }
        var wood=Layer("Papan");
        wood.sprite=boardSprite;
        wood.type=Image.Type.Sliced;
        wood.fillCenter=true;
        wood.pixelsPerUnitMultiplier=100f/(boardSprite.pixelsPerUnit*scale);
        wood.rectTransform.anchoredPosition=offset;
        wood.rectTransform.sizeDelta=size;
        wood.rectTransform.SetAsFirstSibling();

        var clip=Layer("Penjepit");
        clip.sprite=clipSprite;
        clip.type=Image.Type.Simple;
        clip.preserveAspect=true;
        clip.rectTransform.anchoredPosition=new Vector2(offset.x-size.x/2f,offset.y);
        clip.rectTransform.sizeDelta=clipSprite.rect.size*scale;
        // Di atas kertas, di bawah kotak unsur dan teks.
        var paper=card.Find("Panel");
        clip.rectTransform.SetSiblingIndex(paper ? paper.GetSiblingIndex()+1 : 1);
        return rim.y*scale;
    }
}
