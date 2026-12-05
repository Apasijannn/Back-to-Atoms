using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;

public static partial class GameBuilder
{
    const string MenuFontFolder="Assets/Art/Fonts/";
    static readonly Color MenuCream=Hex("#FFF0D3");
    static readonly Color MenuForest=Hex("#485334");
    static readonly Color MenuSage=Hex("#9CA772");

    [MenuItem("Tools/Back to Atoms/Build Main Menu")]
    public static void BuildMainMenu()
    {
        if (!Application.isBatchMode && !EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        ToonSettingsAsset().Apply();
        BuildMenu();
        AssetDatabase.SaveAssets();
    }

    static void BuildMenuSet()
    {
        var camera=Environment(Hex("#17162F"),makeTable:false);
        camera.orthographicSize=4.5f;
        camera.transform.SetPositionAndRotation(new Vector3(0f,5.8f,-15f),Quaternion.Euler(13f,0f,0f));
        GameObject.Find("Cahaya").transform.rotation=Quaternion.Euler(39f,-32f,0f);

        var room=new GameObject("Lab malam");
        var wall=Toon("menu_wall","#201B39");
        var trim=Toon("menu_trim","#2B274C");
        var top=Toon("menu_bench","#376779");
        var wood=Toon("menu_wood","#854749");
        var drawer=Toon("menu_drawer","#613544");
        var copper=Toon("menu_copper","#C78760");
        var sky=Toon("menu_sky","#7766B1");
        var skyline=Toon("menu_skyline","#494171");

        void Block(string name,float x,float y,float z,float w,float h,float d,Material material)
            => Part(room,PrimitiveType.Cube,name,new Vector3(x,y,z),Vector3.zero,new Vector3(w,h,d),material);

        Block("Dinding",0f,3f,4.8f,28f,12f,.3f,wall);
        Block("Kusen",4.45f,4.24f,4.5f,6f,3f,.32f,trim);
        Block("Langit senja",4.45f,4.24f,4.3f,5.6f,2.55f,.08f,sky);
        var moon=Glowing("menu_moon",Hex("#E0C7FF"),.35f);
        Part(room,PrimitiveType.Cylinder,"Bulan",new Vector3(2.64f,4.82f,4.22f),
            new Vector3(90f,0f,0f),new Vector3(.49f,.025f,.49f),moon);
        var roofline=new[] { .55f,.76f,.42f,.95f,.67f,.54f,.84f,.49f,.72f };
        for (int i=0;i<roofline.Length;i++)
            Block("Siluet gedung",1.95f+i*.62f,2.97f+roofline[i]*.5f,4.24f,.56f,roofline[i],.04f,skyline);
        for (int i=-1;i<=1;i++)
            Block("Sekat jendela",4.45f+i*1.4f,4.24f,4.14f,.095f,2.56f,.16f,trim);
        Block("Ambang jendela",4.45f,2.90f,4.1f,6.15f,.15f,.55f,trim);

        Block("Permukaan meja",0f,-.12f,-.1f,24f,.24f,7.5f,top);
        Block("Tepi meja",0f,-.37f,-3.8f,24f,.32f,.24f,wood);
        Block("Badan meja",0f,-1.2f,-3.55f,24f,1.5f,.5f,drawer);
        for (int i=-2;i<=2;i++)
        {
            Block("Panel laci",i*4.1f,-.91f,-3.87f,3.98f,.68f,.12f,wood);
            Block("Gagang",i*4.1f,-.91f,-3.98f,.62f,.09f,.13f,copper);
        }

        Block("Papan alas",4.9f,.073f,-1.6f,3f,.146f,1.5f,copper);
        var blender=MenuProp(room,"Blender tim",ToolFolder+"blender.prefab",new Vector3(6.25f,0f,.5f),3.7f,16f);
        var enamel=Toon("menu_blender_enamel","#83B5A6");
        var applianceButton=Toon("menu_blender_button","#DC644E");
        Recolor(blender,material => material.name switch
        {
            "blender_base" or "blender_badan" => enamel,
            "blender_button" or "blender_tombol" => applianceButton,
            _ => material
        });
        MenuProp(room,"Kardus kiriman",ToolFolder+"kardus.prefab",new Vector3(3.60f,0f,1.15f),2.65f,-16f);
        MenuProp(room,"Pisang",ItemFolder+"pisang.prefab",new Vector3(4.7f,.15f,-1.52f),1.75f,23f);
        MenuProp(room,"Kaleng soda",ItemFolder+"kaleng_soda.prefab",new Vector3(2.33f,0f,-.65f),1.48f,-9f);
        MenuProp(room,"Gelas",ItemFolder+"segelas_es.prefab",new Vector3(7.24f,0f,-1.35f),1.12f,0f);

        var paper=Toon("menu_notebook_paper","#EACFA2");
        var notebook=new GameObject("Buku catatan");
        notebook.transform.SetParent(room.transform,false);
        notebook.transform.SetLocalPositionAndRotation(new Vector3(2.15f,0f,-2.64f),Quaternion.Euler(0f,-14f,0f));
        Part(notebook,PrimitiveType.Cube,"Sampul",new Vector3(0f,.06f,0f),Vector3.zero,new Vector3(2.22f,.12f,1.36f),drawer);
        Part(notebook,PrimitiveType.Cube,"Halaman",new Vector3(0f,.14f,0f),Vector3.zero,new Vector3(2.12f,.09f,1.25f),paper);
        for (int i=0;i<4;i++)
            Part(notebook,PrimitiveType.Cube,"Garis halaman",new Vector3(.13f,.188f,-.42f+i*.25f),Vector3.zero,new Vector3(1.56f,.006f,.018f),copper);

        var frame=Toon("menu_lamp_frame","#403556");
        var glow=Glowing("menu_lamp_bulb",Hex("#FFD088"),.65f);
        Block("Kaki lampu",1.05f,.09f,2.24f,1.08f,.18f,.88f,frame);
        Part(room,PrimitiveType.Cube,"Lengan lampu",new Vector3(1.07f,2.25f,2.24f),
            new Vector3(0f,0f,-14f),new Vector3(.15f,4.3f,.16f),frame);
        Part(room,PrimitiveType.Cylinder,"Kap lampu",new Vector3(1.19f,4.35f,2.23f),
            new Vector3(15f,0f,-23f),new Vector3(1.18f,.25f,1.18f),frame);
        Part(room,PrimitiveType.Cylinder,"Piring lampu",new Vector3(1.17f,4.1f,2.18f),
            new Vector3(15f,0f,-23f),new Vector3(1.03f,.045f,1.03f),glow);
    }

    static GameObject MenuProp(GameObject room,string name,string path,Vector3 position,float size,float yaw)
    {
        var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(path);
        if (!prefab) throw new InvalidOperationException("Prop main menu tidak ditemukan: "+path);
        var prop=new GameObject(name);
        Bounds bounds=default;
        bool hasMesh=false;

        // Salin hierarki mesh saja agar prop tidak menjalankan mekanik gameplay.
        void CopyMeshes(Transform source,Transform parent)
        {
            if (!source.gameObject.activeSelf || source.name=="Isi" || source.name=="Gundukan") return;
            var copy=new GameObject(source.name);
            copy.transform.SetParent(parent,false);
            copy.transform.SetLocalPositionAndRotation(source.localPosition,source.localRotation);
            copy.transform.localScale=source.localScale;
            if (source.TryGetComponent<MeshRenderer>(out var renderer) && renderer.enabled &&
                source.TryGetComponent<MeshFilter>(out var filter) && filter.sharedMesh)
            {
                copy.AddComponent<MeshFilter>().sharedMesh=filter.sharedMesh;
                var mesh=copy.AddComponent<MeshRenderer>();
                mesh.sharedMaterials=renderer.sharedMaterials;
                if (hasMesh) bounds.Encapsulate(mesh.bounds);
                else { bounds=mesh.bounds; hasMesh=true; }
            }
            foreach (Transform child in source) CopyMeshes(child,copy.transform);
            if (copy.transform.childCount==0 && !copy.GetComponent<MeshRenderer>())
                UnityEngine.Object.DestroyImmediate(copy);
        }

        prop.transform.rotation=Quaternion.Euler(0f,yaw,0f);
        CopyMeshes(prefab.transform,prop.transform);
        if (!hasMesh) throw new InvalidOperationException("Prop main menu tidak memiliki mesh: "+path);
        float scale=size/Mathf.Max(bounds.size.x,bounds.size.y,bounds.size.z);
        var foot=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        prop.transform.position=position+(prop.transform.position-foot)*scale;
        prop.transform.localScale*=scale;
        prop.transform.SetParent(room.transform,true);
        return prop;
    }

    static TMP_FontAsset MenuFont()
    {
        const string path=MenuFontFolder+"Grandstander SDF.asset";
        var asset=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(path);
        if (asset) return asset;
        var source=AssetDatabase.LoadAssetAtPath<Font>(MenuFontFolder+"Grandstander-SemiBold.ttf");
        if (!source) throw new InvalidOperationException("Font Grandstander SemiBold tidak ditemukan.");
        asset=TMP_FontAsset.CreateFontAsset(source,90,12,UnityEngine.TextCore.LowLevel.GlyphRenderMode.SDFAA,1024,1024,AtlasPopulationMode.Dynamic);
        asset.atlasTexture.name="Grandstander Atlas";
        asset.material.name="Grandstander Toon";
        asset.material.SetColor(ShaderUtilities.ID_OutlineColor,Hex("#181124"));
        asset.material.SetFloat(ShaderUtilities.ID_OutlineWidth,.19f);
        asset.material.SetColor(ShaderUtilities.ID_UnderlayColor,Hex("#181124"));
        asset.material.SetFloat(ShaderUtilities.ID_UnderlayOffsetX,.22f);
        asset.material.SetFloat(ShaderUtilities.ID_UnderlayOffsetY,-.32f);
        asset.material.SetFloat(ShaderUtilities.ID_UnderlayDilate,.16f);
        asset.material.EnableKeyword("UNDERLAY_ON");
        asset.TryAddCharacters("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789 /");
        AssetDatabase.CreateAsset(asset,path);
        AssetDatabase.AddObjectToAsset(asset.atlasTexture,asset);
        AssetDatabase.AddObjectToAsset(asset.material,asset);
        return asset;
    }

    static void MenuHeader(RectTransform panel,string title,float height,string subtitle=null)
    {
        var top=new Vector2(.5f,1f);
        var header=Card(panel,"Olive header",top,Vector2.zero,new Vector2(panel.sizeDelta.x,height),top,MenuForest,false);
        header.Find("Isi").GetComponent<Image>().raycastTarget=false;
        var edge=Rect(header,"Straight lower edge",new Vector2(.5f,0f),Vector2.zero,new Vector2(panel.sizeDelta.x,20f),new Vector2(.5f,0f)).gameObject.AddComponent<Image>();
        edge.color=MenuForest;
        edge.raycastTarget=false;
        var heading=Text(header,"Title",title,54f,MenuCream,TextAlignmentOptions.Center,FontStyles.Bold,top,new Vector2(0f,-13f),new Vector2(panel.sizeDelta.x-160f,64f),top);
        ApplyHudFont(heading.transform);
        if (subtitle!=null)
            Text(header,"Subtitle",subtitle,28f,MenuCream,TextAlignmentOptions.Center,FontStyles.Normal,top,new Vector2(0f,-79f),new Vector2(panel.sizeDelta.x-140f,44f),top);
    }

    static void MenuIllustration(Transform parent,string icon,Vector2 anchor,Vector2 position,Vector2 size)
    {
        var image=Rect(parent,icon,anchor,position,size,new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        image.sprite=LoadSprite(icon);
        image.preserveAspect=true;
        image.raycastTarget=false;
    }

    static void BuildMenuFront(Transform canvas,MainMenuController controller)
    {
        var main=Stretch(canvas,"Layar utama");
        main.gameObject.AddComponent<CanvasGroup>();
        controller.mainPanel=main;
        controller.introCards=Array.Empty<RectTransform>();
        var font=MenuFont();
        var anchor=new Vector2(.5f,.5f);
        var left=new Vector2(0f,.5f);
        var panel=Rect(main,"Judul dan navigasi",new Vector2(.078f,.5f),new Vector2(0f,82f),new Vector2(650f,700f),left);

        TMP_Text Label(Transform parent,string name,string value,float size,Color color,Vector2 position,Vector2 box)
        {
            var text=Text(parent,name,value,size,color,TextAlignmentOptions.MidlineLeft,FontStyles.Normal,left,position,box,left);
            text.font=font;
            text.fontSharedMaterial=font.material;
            text.textWrappingMode=TextWrappingModes.NoWrap;
            text.extraPadding=true;
            return text;
        }

        var title=Label(panel,"Judul","Back to\nAtoms",128f,MenuCream,new Vector2(0f,230f),new Vector2(645f,252f));
        title.lineSpacing=-14f;
        title.rectTransform.localRotation=Quaternion.Euler(0f,0f,5f);
        var atom=Rect(panel,"Atom",left,new Vector2(430f,193f),new Vector2(74f,74f),anchor).gameObject.AddComponent<Image>();
        atom.sprite=LoadSprite("logo_atom");
        atom.color=MenuCream;
        atom.raycastTarget=false;
        var rule=Rect(panel,"Garis judul",left,new Vector2(9f,103f),new Vector2(274f,7f),left).gameObject.AddComponent<Image>();
        rule.sprite=RoundSprite;
        rule.type=Image.Type.Sliced;
        rule.color=MenuSage;
        rule.raycastTarget=false;
        rule.rectTransform.localRotation=Quaternion.Euler(0f,0f,4f);

        (Button,TMP_Text) Row(string name,string label,int index,string icon=null)
        {
            var row=Rect(panel,name,left,new Vector2(0f,-24f-index*63f),new Vector2(430f,62f),left);
            var hit=row.gameObject.AddComponent<Image>();
            hit.color=Color.clear;
            var text=Label(row,"Teks",label,43f,MenuCream,new Vector2(67f,0f),new Vector2(360f,60f));
            var button=row.gameObject.AddComponent<Button>();
            var colors=button.colors;
            if (index==0)
            {
                row.sizeDelta=new Vector2(405f,67f);
                hit.sprite=RoundSprite;
                hit.type=Image.Type.Sliced;
                hit.pixelsPerUnitMultiplier=2.1f;
                hit.color=Color.white;
                button.targetGraphic=hit;
                colors.normalColor=MenuForest;
                colors.highlightedColor=colors.selectedColor=Hex("#566440");
                colors.pressedColor=Hex("#39432B");
                colors.disabledColor=Hex("#666B5E");
                var arrow=Rect(row,"Play icon",left,new Vector2(40f,0f),new Vector2(33f,33f),anchor).gameObject.AddComponent<Image>();
                arrow.sprite=LoadSprite("icon_back");
                arrow.rectTransform.localRotation=Quaternion.Euler(0f,0f,180f);
                arrow.color=MenuCream;
                arrow.raycastTarget=false;
            }
            else
            {
                button.targetGraphic=text;
                colors.highlightedColor=colors.selectedColor=Hex("#E2E9C8");
                colors.pressedColor=Hex("#C8D7A2");
                colors.disabledColor=Hex("#82788C");
                var glyph=Rect(row,"Ikon",left,new Vector2(21f,0f),new Vector2(38f,38f),left).gameObject.AddComponent<Image>();
                glyph.sprite=LoadSprite(icon);
                glyph.color=MenuCream;
                glyph.raycastTarget=false;
            }
            button.colors=colors;
            return (button,text);
        }

        (controller.play,controller.playLabel)=Row("Mulai main","Start Game",0);
        (controller.choose,_)=Row("Pilih kiriman","Choose shipment",1,"icon_menu");
        (controller.collection,_)=Row("Koleksi","Collection",2,"icon_collection");
        (controller.settings,_)=Row("Pengaturan","Settings",3,"icon_settings");
        (controller.quit,_)=Row("Keluar","Quit",4,"icon_close");
        canvas.GetComponent<CanvasScaler>().screenMatchMode=CanvasScaler.ScreenMatchMode.Expand;
    }
}

