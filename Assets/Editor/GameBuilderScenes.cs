using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.UI;
using Object=UnityEngine.Object;

// Scene MainMenu, Gameplay, dan Tutorial beserta seluruh UI-nya.
public static partial class GameBuilder
{
    public const string MenuScene="Assets/Scenes/MainMenu.unity";
    public const string GameScene="Assets/Scenes/Gameplay.unity";

    // Palet (DESIGN_SYSTEM 8.1).
    static readonly Color Panel=Hex("#FFFFFF");
    static readonly Color Panel2=Hex("#F4F6F5");
    static readonly Color LineColor=Hex("#C7D8D3");
    static readonly Color Mint=Hex("#CFE8DF");
    static readonly Color Butter=Hex("#F3D58A");
    static readonly Color Terra=Hex("#D98B6A");
    static readonly Color Muted=Hex("#6B7A80");

    static void BuildScenes(ItemLibrary library,ToolSet tools)
    {
        KeepScenery();
        BuildGameplay(library,tools,GameScene,false);
        BuildGameplay(library,tools,TutorialScene,false,true);
        BuildMenu();
        // Urutan harus sama dengan Progress.MenuScene, GameplayScene, dan TutorialScene.
        EditorBuildSettings.scenes=new[]
        {
            new EditorBuildSettingsScene(MenuScene,true),
            new EditorBuildSettingsScene(GameScene,true),
            new EditorBuildSettingsScene(TutorialScene,true),
        };
    }

    public static void RebuildUiScenes()
    {
        var library=AssetDatabase.LoadAssetAtPath<ItemLibrary>(LibraryPath);
        BuildScenes(library,LoadTools());
        AssetDatabase.SaveAssets();
    }

    // ---------- Lingkungan meja ----------
    static Camera Environment(Color background,bool makeTable=true)
    {
        RenderSettings.ambientMode=AmbientMode.Trilight;
        RenderSettings.ambientSkyColor=Hex("#F3F1EA");
        RenderSettings.ambientEquatorColor=Hex("#D9D4CA");
        RenderSettings.ambientGroundColor=Hex("#B9B2A6");
        RenderSettings.defaultReflectionMode=DefaultReflectionMode.Custom;
        var camera=new GameObject("Kamera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
        camera.tag="MainCamera";
        camera.orthographic=true;
        camera.orthographicSize=4.4f;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=background;
        camera.transform.SetPositionAndRotation(new Vector3(0f,10f,-12.8f),Quaternion.Euler(38f,0f,0f));
        var data=camera.GetUniversalAdditionalCameraData();
        data.antialiasing=AntialiasingMode.SubpixelMorphologicalAntiAliasing;

        var light=new GameObject("Cahaya",typeof(Light)).GetComponent<Light>();
        light.type=LightType.Directional;
        light.color=Hex("#FFF3E2");
        light.intensity=1.15f;
        // Bayangan tegas, sesuai lampu di scene VisualTest. Gelapnya diatur Cast Shadow di ToonSettings.
        light.shadows=LightShadows.Hard;
        light.shadowStrength=1f;
        light.transform.rotation=Quaternion.Euler(52f,-28f,0f);

        // Pengaturan toon diubah di Assets/Art/Shaders/ToonSettings.asset. Objek ini hanya memasangnya saat scene dibuka.
        var look=new GameObject("Pengaturan toon").AddComponent<ToonLook>();
        look.settings=ToonSettingsAsset();
        look.settings.Apply();

        // Menu utama (lab malam) memakai ruangan sendiri, tanpa meja dan suasana gameplay.
        if (!makeTable) return camera;

        // Post-processing (Assets/Art/PostProcess/Suasana.asset), berkas cahaya, dan debu.
        Atmosphere(camera);

        // Meja dan pemandangan ada di prefab Latar (GameBuilderScenery.cs). Alat ditaruh bebas, jadi tidak ada alas rak.
        PlaceScenery();
        return camera;
    }

    // Kamera perspective Gameplay dan Tutorial, dari scene MechanicTest yang sudah dihapus.
    static readonly Vector3 GameCameraPosition=new Vector3(0f,7.3f,-10f);
    static readonly Vector3 GameCameraAngle=new Vector3(40f,0f,0f);
    const float GameFov=35f;       // field of view vertikal
    // Warna dan kekuatan lampu, diatur di scene Gameplay. Sudutnya tetap 52°, supaya bayangan tidak memanjang melintasi meja.
    static readonly Color GameLight=Hex("#FFC89A");
    const float GameLightIntensity=1f;

    static void GameView(Camera camera)
    {
        camera.orthographic=false;
        camera.fieldOfView=GameFov;
        camera.nearClipPlane=.3f;
        camera.farClipPlane=60f;
        camera.transform.SetPositionAndRotation(GameCameraPosition,Quaternion.Euler(GameCameraAngle));
        var light=GameObject.Find("Cahaya").GetComponent<Light>();
        light.color=GameLight;
        light.intensity=GameLightIntensity;
    }

    static Sfx Audio()
    {
        var sfx=new GameObject("Audio",typeof(Sfx)).GetComponent<Sfx>();
        AudioClip Clip(string name) => AssetDatabase.LoadAssetAtPath<AudioClip>("Assets/Audio/"+name+".wav");
        sfx.soft=Clip("soft");
        sfx.clink=Clip("clink");
        sfx.pop=Clip("pop");
        sfx.bubble=Clip("bubble");
        sfx.zap=Clip("battery");
        sfx.sizzle=Clip("sizzle");
        sfx.chime=Clip("chime");
        sfx.knife=Clip("knife");
        sfx.blender=Clip("blender");
        sfx.torch=Clip("torch");
        sfx.discover=Clip("discovered");
        sfx.click=Clip("click");
        sfx.open=Clip("open");
        sfx.whoosh=Clip("whoosh");
        sfx.music=Clip("music");
        return sfx;
    }

    // ---------- Gameplay ----------
    static void BuildGameplay(ItemLibrary library,ToolSet tools,string path,bool sandbox,bool tutorial=false)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=Environment(Hex("#DDEBE6"));
        GameView(camera);
        Audio();
        var systems=new GameObject("Sistem");
        var effects=systems.AddComponent<Effects>();
        effects.particleMaterial=EffectMaterial();
        var interactions=systems.AddComponent<Interactions>();
        interactions.library=library;
        interactions.itemsRoot=new GameObject("Barang").transform;

        var slash=new GameObject("Garis pisau",typeof(LineRenderer),typeof(SlashLine));
        var line=slash.GetComponent<LineRenderer>();
        line.sharedMaterial=LineMaterial("garis_pisau",Color.white);
        line.numCapVertices=4;
        line.numCornerVertices=4;
        line.shadowCastingMode=ShadowCastingMode.Off;
        line.receiveShadows=false;
        line.enabled=false;

        var canvas=Canvas("Canvas");
        var controller=systems.AddComponent<ToolController>();
        controller.gameCamera=camera;
        controller.slash=slash.GetComponent<SlashLine>();
        controller.knifePrefab=tools.knife;
        controller.torchPrefab=tools.torch;
        controller.batteryPrefab=tools.battery;
        controller.blenderPrefab=tools.blender;
        controller.itemsRoot=interactions.itemsRoot;

        var hud=BuildHud(canvas,controller,sandbox);
        FreeToolTable(controller);
        var card=BuildCard(canvas,controller);
        hud.periodic=BuildPeriodicPanel(canvas,card,controller);
        controller.periodicBoard=PlacePeriodicBoard(systems.transform);
        controller.periodicPanel=hud.periodic;
        var complete=BuildComplete(canvas,controller);
        var collection=BuildCollection(canvas,card,controller);
        var settings=BuildSettings(canvas);
        var pause=BuildPause(canvas,settings,controller);
        hud.collection=collection;
        hud.pause=pause;
        // Kartu harus di atas koleksi.
        card.overlay.transform.SetAsLastSibling();
        settings.overlay.transform.SetAsLastSibling();

        var session=systems.AddComponent<GameSession>();
        session.library=library;
        session.tools=controller;
        session.interactions=interactions;
        session.hud=hud;
        session.cards=card;
        session.complete=complete;
        session.sandbox=sandbox;
        session.tutorial=tutorial;
        if (!sandbox) BuildTutorialUi(canvas,session,controller,hud,card,collection,camera,interactions);
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),path);
    }

    static Transform Canvas(string name)
    {
        var canvasObject=new GameObject(name,typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920f,1080f);
        scaler.matchWidthOrHeight=.5f;
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        return canvasObject.transform;
    }

    // Palet HUD: panel kayu gelap bertepi emas, kertas krem untuk petunjuk dan tabel.
    static readonly Color Wood=Hex("#3A2A20");
    static readonly Color WoodDeep=Hex("#394433");
    static readonly Color Gold=Hex("#E3B867");
    static readonly Color GoldSoft=Hex("#D9B06A");
    static readonly Color Cream=Hex("#FFF2D8");
    static readonly Color BrownInk=Hex("#3A2A20");
    static readonly Color Frame=Hex("#8C5A33");
    static readonly Color FrameEdge=Hex("#5A3820");
    static readonly Color SlotLine=Hex("#68674E");

    static Hud BuildHud(Transform canvas,ToolController controller,bool sandbox)
    {
        var root=Stretch(canvas,"HUD");
        var hud=root.gameObject.AddComponent<Hud>();
        // Keep shipment progress available to the session without a second on-screen grid.
        var info=Rect(root,"Shipment progress",Vector2.zero,Vector2.zero,Vector2.one,Vector2.zero);
        hud.title=Text(info,"Title",sandbox ? "Mechanics test" : "Shipment 1",40f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,Vector2.zero,Vector2.zero,Vector2.one,Vector2.zero);
        hud.counter=Text(info,"Count","0/6 elements",24f,Ink,TextAlignmentOptions.Left,FontStyles.Normal,Vector2.zero,Vector2.zero,Vector2.one,Vector2.zero);
        info.gameObject.SetActive(false);

        // Feedback is shown only after an action, above the tool tray.
        var feedback=Card(root,"Tool feedback",new Vector2(.5f,0f),new Vector2(0f,176f),new Vector2(650f,60f),new Vector2(.5f,0f),Cream,false);
        feedback.Find("Isi").GetComponent<Image>().raycastTarget=false;
        controller.status=Text(feedback,"Text","",23f,BrownInk,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,.5f),Vector2.zero,new Vector2(620f,56f),new Vector2(.5f,.5f));
        feedback.gameObject.SetActive(false);

        // Kanan atas: petunjuk, koleksi, dan menu.
        hud.collectionButton=HudButton(root,"Koleksi","icon_collection",new Vector2(-142f,-32f));
        hud.hintButton=HudButton(root,"Petunjuk",null,new Vector2(-252f,-32f));
        Text(hud.hintButton.transform,"Tanda","?",52f,BrownInk,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),new Vector2(0f,2f),new Vector2(92f,92f),new Vector2(.5f,.5f));
        hud.pauseButton=HudButton(root,"Menu","icon_menu",new Vector2(-32f,-32f));

        // Bawah: toolbar alat dengan bingkai kayu.
        var bar=Framed(root,"Toolbar",new Vector2(.5f,0f),new Vector2(0f,22f),new Vector2(900f,164f),new Vector2(.5f,0f),FrameEdge,Frame,6f);
        controller.knifeButton=ToolSlot(bar,"Pisau","Knife","icon_knife","1",-340f);
        controller.torchButton=ToolSlot(bar,"Blowtorch","Blowtorch","icon_torch","2",-184f);
        controller.blenderButton=ToolSlot(bar,"Blender","Blender","icon_blender","3",-28f);
        controller.batteryButton=ToolSlot(bar,"Setrum","Battery","icon_battery","4",128f);
        var divider=Rect(bar,"Garis",new Vector2(.5f,.5f),new Vector2(228f,0f),new Vector2(4f,104f),new Vector2(.5f,.5f));
        divider.gameObject.AddComponent<Image>().color=Hex("#C1A687");
        var clean=ToolSlot(bar,"Bersihkan","Clear table","icon_clean","",330f);
        clean.ring.enabled=false;
        clean.dot.enabled=false;
        hud.cleanButton=clean.button;
        Object.DestroyImmediate(clean);

        // Kiri atas: kartu petunjuk, muncul saat tombol ? ditekan. Tidak menghalangi klik ke meja.
        var hintCard=Framed(root,"Kartu petunjuk",new Vector2(0f,1f),new Vector2(36f,-32f),new Vector2(360f,200f),new Vector2(0f,1f),Hex("#B8A481"),Cream,3f);
        var hintGroup=hintCard.gameObject.AddComponent<CanvasGroup>();
        hintGroup.blocksRaycasts=false;
        var bulb=Rect(hintCard,"Lampu",new Vector2(.5f,1f),new Vector2(-46f,-38f),new Vector2(42f,42f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        bulb.sprite=LoadSprite("icon_bulb");
        bulb.color=Hex("#E8A33A");
        bulb.raycastTarget=false;
        Text(hintCard,"Judul","Hint",32f,BrownInk,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(-18f,-38f),new Vector2(120f,44f),new Vector2(0f,.5f));
        var rule=Rect(hintCard,"Garis",new Vector2(.5f,1f),new Vector2(0f,-68f),new Vector2(280f,3f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        rule.color=Hex("#A49B78");
        rule.raycastTarget=false;
        hud.hintText=Text(hintCard,"Teks","",24f,BrownInk,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-80f),new Vector2(320f,104f),new Vector2(.5f,1f));
        hud.hintCard=hintGroup;

        // Nama barang yang mengikuti kursor.
        var label=Rect(root,"Nama barang",new Vector2(0f,0f),Vector2.zero,new Vector2(260f,44f),new Vector2(0f,1f));
        var labelImage=label.gameObject.AddComponent<Image>();
        labelImage.sprite=RoundSprite;
        labelImage.type=Image.Type.Sliced;
        labelImage.pixelsPerUnitMultiplier=2.2f;
        labelImage.color=Cream;
        labelImage.raycastTarget=false;
        var labelLine=label.gameObject.AddComponent<Outline>();
        labelLine.effectColor=Hex("#B8A481");
        labelLine.effectDistance=new Vector2(2f,-2f);
        var fit=label.gameObject.AddComponent<HorizontalLayoutGroup>();
        fit.padding=new RectOffset(18,18,6,6);
        fit.childControlWidth=fit.childControlHeight=true;
        label.gameObject.AddComponent<ContentSizeFitter>().horizontalFit=ContentSizeFitter.FitMode.PreferredSize;
        Text(label,"Teks","Banana",24f,BrownInk,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(220f,34f),new Vector2(.5f,.5f));
        label.gameObject.SetActive(false);
        controller.hoverLabel=label;
        ApplyHudFont(root);
        return hud;
    }

    // Panel bertepi: Card berwarna tepi, lalu isi yang lebih kecil di dalamnya (anak bernama "Dalam").
    static RectTransform Framed(Transform parent,string name,Vector2 anchor,Vector2 position,Vector2 size,Vector2 pivot,Color edge,Color fill,float width,bool shadow=true)
    {
        var rect=Card(parent,name,anchor,position,size,pivot,edge,shadow);
        var inner=Rect(rect,"Dalam",new Vector2(.5f,.5f),Vector2.zero,size-Vector2.one*(width*2f),new Vector2(.5f,.5f));
        var image=inner.gameObject.AddComponent<Image>();
        image.sprite=RoundSprite;
        image.type=Image.Type.Sliced;
        image.pixelsPerUnitMultiplier=1.4f*size.y/Mathf.Max(1f,size.y-width*2f);
        image.color=fill;
        image.raycastTarget=false;
        return rect;
    }

    static Button HudButton(Transform parent,string name,string icon,Vector2 position)
    {
        var rect=Framed(parent,name,new Vector2(1f,1f),position,new Vector2(92f,92f),new Vector2(1f,1f),Hex("#B8A481"),Cream,3f);
        var button=rect.gameObject.AddComponent<Button>();
        button.targetGraphic=rect.Find("Dalam").GetComponent<Image>();
        Style(button);
        if (icon==null) return button;
        var glyph=Rect(rect,"Ikon",new Vector2(.5f,.5f),Vector2.zero,new Vector2(54f,54f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        glyph.sprite=LoadSprite(icon);
        glyph.color=BrownInk;
        glyph.raycastTarget=false;
        return button;
    }

    // HUD memakai Grandstander tanpa garis tepi (material terpisah dari menu utama), dengan LiberationSans sebagai cadangan glyph.
    static void ApplyHudFont(Transform root)
    {
        var font=MenuFont();
        const string materialPath=MenuFontFolder+"Grandstander Plain.mat";
        var plain=AssetDatabase.LoadAssetAtPath<Material>(materialPath);
        if (!plain)
        {
            plain=new Material(font.material) { name="Grandstander Plain" };
            plain.SetFloat(ShaderUtilities.ID_OutlineWidth,0f);
            plain.SetFloat(ShaderUtilities.ID_UnderlayDilate,0f);
            plain.DisableKeyword("UNDERLAY_ON");
            plain.DisableKeyword("OUTLINE_ON");
            AssetDatabase.CreateAsset(plain,materialPath);
        }
        var fallback=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        font.fallbackFontAssetTable??=new List<TMP_FontAsset>();
        if (fallback && !font.fallbackFontAssetTable.Contains(fallback))
        {
            font.fallbackFontAssetTable.Add(fallback);
            EditorUtility.SetDirty(font);
        }
        foreach (var label in root.GetComponentsInChildren<TMP_Text>(true))
        {
            label.font=font;
            label.fontSharedMaterial=plain;
        }
    }

    static ToolButton ToolSlot(RectTransform bar,string name,string caption,string icon,string key,float x)
    {
        var slot=Framed(bar,name,new Vector2(.5f,.5f),new Vector2(x,0f),new Vector2(146f,132f),new Vector2(.5f,.5f),SlotLine,WoodDeep,3f,false);
        var button=slot.gameObject.AddComponent<Button>();
        button.targetGraphic=slot.Find("Dalam").GetComponent<Image>();
        Style(button);
        var tool=slot.gameObject.AddComponent<ToolButton>();
        tool.button=button;
        var ring=Rect(slot,"Cincin",new Vector2(.5f,.5f),Vector2.zero,new Vector2(166f,152f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        ring.sprite=LoadSprite("ui_outline");
        ring.type=Image.Type.Sliced;
        ring.pixelsPerUnitMultiplier=1.6f;
        ring.color=Gold;
        ring.raycastTarget=false;
        ring.enabled=false;
        tool.ring=ring;
        if (icon=="icon_clean")
        {
            var pad=Rect(slot,"Alas ikon",new Vector2(.5f,.5f),new Vector2(0f,14f),new Vector2(76f,76f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
            pad.sprite=RoundSprite;
            pad.type=Image.Type.Sliced;
            pad.pixelsPerUnitMultiplier=2.4f;
            pad.color=Hex("#FBE3C2");
            pad.raycastTarget=false;
        }
        var iconRect=Rect(slot,"Ikon",new Vector2(.5f,.5f),new Vector2(0f,14f),new Vector2(86f,86f),new Vector2(.5f,.5f));
        var iconImage=iconRect.gameObject.AddComponent<Image>();
        iconImage.sprite=LoadSprite(icon);
        iconImage.preserveAspect=true;
        iconImage.raycastTarget=false;
        if (icon=="icon_clean") { iconImage.color=Terra; iconRect.sizeDelta=new Vector2(54f,54f); }
        tool.icon=iconRect;
        var dot=Rect(slot,"Di meja",new Vector2(1f,1f),new Vector2(-16f,-16f),new Vector2(18f,18f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        dot.sprite=CircleSprite;
        dot.color=Hex("#6BD49A");
        dot.raycastTarget=false;
        dot.enabled=false;
        tool.dot=dot;
        Text(slot,"Nama",caption,20f,Cream,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,0f),new Vector2(0f,20f),new Vector2(140f,28f),new Vector2(.5f,.5f));
        if (key.Length>0)
        {
            var badge=Rect(slot,"Tombol",new Vector2(0f,1f),new Vector2(20f,-20f),new Vector2(28f,28f),new Vector2(.5f,.5f));
            var badgeImage=badge.gameObject.AddComponent<Image>();
            badgeImage.sprite=RoundSprite;
            badgeImage.type=Image.Type.Sliced;
            badgeImage.pixelsPerUnitMultiplier=4f;
            badgeImage.color=Cream;
            badgeImage.raycastTarget=false;
            Text(badge,"Angka",key,18f,BrownInk,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(28f,28f),new Vector2(.5f,.5f));
        }
        return tool;
    }

    // ---------- Kartu unsur ----------
    static CardPopup BuildCard(Transform canvas,ToolController controller)
    {
        var (overlay,card)=Overlay(canvas,"Kartu unsur",new Vector2(540f,700f));
        var popup=overlay.gameObject.AddComponent<CardPopup>();
        popup.overlay=overlay;
        popup.card=card;
        popup.tools=controller;
        var header=Rect(card,"Kepala",new Vector2(.5f,1f),new Vector2(0f,-14f),new Vector2(512f,300f),new Vector2(.5f,1f));
        popup.header=header.gameObject.AddComponent<Image>();
        popup.header.sprite=RoundSprite;
        popup.header.type=Image.Type.Sliced;
        var circle=Rect(header,"Lingkaran",new Vector2(.5f,.5f),new Vector2(0f,-6f),new Vector2(200f,200f),new Vector2(.5f,.5f));
        popup.symbolBack=circle.gameObject.AddComponent<Image>();
        popup.symbolBack.sprite=CircleSprite;
        popup.symbol=Text(circle,"Simbol","C",112f,Color.white,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),new Vector2(0f,4f),new Vector2(200f,160f),new Vector2(.5f,.5f));
        popup.number=Text(header,"Nomor","6",34f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(26f,-18f),new Vector2(120f,46f),new Vector2(0f,1f));
        popup.group=Text(header,"Golongan","NONMETAL",18f,Ink,TextAlignmentOptions.Right,FontStyles.Bold,new Vector2(1f,1f),new Vector2(-26f,-26f),new Vector2(300f,30f),new Vector2(1f,1f));
        var badge=Card(card,"Label baru",new Vector2(.5f,1f),new Vector2(0f,22f),new Vector2(250f,52f),new Vector2(.5f,.5f),Butter);
        Text(badge,"Teks","NEW ELEMENT!",24f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(240f,44f),new Vector2(.5f,.5f));
        popup.badge=badge.GetComponentInChildren<TMP_Text>();
        popup.badge.transform.parent.SetAsLastSibling();
        popup.elementName=Text(card,"Nama","Carbon",56f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-336f),new Vector2(480f,70f),new Vector2(.5f,1f));
        Text(card,"Label ditemukan","FOUND IN",17f,Muted,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-414f),new Vector2(480f,26f),new Vector2(.5f,1f));
        popup.found=Text(card,"Ditemukan","",25f,Ink,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-442f),new Vector2(460f,70f),new Vector2(.5f,1f));
        var noteBox=Card(card,"Catatan",new Vector2(.5f,1f),new Vector2(0f,-522f),new Vector2(470f,74f),new Vector2(.5f,1f),Panel2,false);
        popup.note=Text(noteBox,"Teks","",19f,Muted,TextAlignmentOptions.Center,FontStyles.Italic,new Vector2(.5f,.5f),Vector2.zero,new Vector2(440f,66f),new Vector2(.5f,.5f));
        var (button,label)=Button(card,"Tutup","Save to collection",new Vector2(.5f,0f),new Vector2(0f,30f),new Vector2(330f,70f),true);
        popup.close=button;
        popup.buttonLabel=label;
        // Badge dipindah ke depan setelah semua isi kartu dibuat.
        badge.SetAsLastSibling();
        return popup;
    }

    static CompletePanel BuildComplete(Transform canvas,ToolController controller)
    {
        var (overlay,card)=Overlay(canvas,"Kiriman selesai",new Vector2(800f,520f));
        var panel=overlay.gameObject.AddComponent<CompletePanel>();
        panel.overlay=overlay;
        panel.card=card;
        panel.tools=controller;
        var logo=Rect(card,"Logo",new Vector2(.5f,1f),new Vector2(0f,-28f),new Vector2(90f,90f),new Vector2(.5f,1f)).gameObject.AddComponent<Image>();
        logo.sprite=LoadSprite("logo_atom");
        logo.color=Terra;
        panel.title=Text(card,"Judul","Shipment 1 complete!",54f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-124f),new Vector2(740f,66f),new Vector2(.5f,1f));
        panel.subtitle=Text(card,"Subjudul","You found all six elements.",26f,Muted,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-192f),new Vector2(740f,40f),new Vector2(.5f,1f));
        var tiles=new ElementTile[6];
        for (int i=0;i<6;i++) tiles[i]=Tile(card,new Vector2(.5f,1f),new Vector2((i-2.5f)*112f,-250f),new Vector2(96f,96f),false,false,new Vector2(.5f,1f));
        panel.tiles=tiles;
        var (next,nextLabel)=Button(card,"Lanjut","Open shipment 2",new Vector2(.5f,0f),new Vector2(150f,40f),new Vector2(330f,72f),true);
        panel.next=next;
        panel.nextLabel=nextLabel;
        panel.stay=Button(card,"Tetap","Stay at the table",new Vector2(.5f,0f),new Vector2(-200f,40f),new Vector2(250f,72f),false).Item1;
        return panel;
    }

    static CollectionPanel BuildCollection(Transform canvas,CardPopup card,ToolController controller)
    {
        var (overlay,box)=Overlay(canvas,"Koleksi",new Vector2(1120f,700f));
        var panel=overlay.gameObject.AddComponent<CollectionPanel>();
        panel.overlay=overlay;
        panel.card=box;
        panel.cardPopup=card;
        panel.tools=controller;
        Text(box,"Judul","Element collection",48f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(48f,-34f),new Vector2(600f,60f),new Vector2(0f,1f));
        panel.counter=Text(box,"Jumlah","",24f,Muted,TextAlignmentOptions.Left,FontStyles.Normal,new Vector2(0f,1f),new Vector2(50f,-94f),new Vector2(600f,34f),new Vector2(0f,1f));
        panel.close=IconButton(box,"Tutup","icon_close",new Vector2(1f,1f),new Vector2(-28f,-28f),Panel2,Ink);
        var tiles=new List<ElementTile>();
        for (int row=0;row<3;row++)
        {
            Text(box,"Baris "+(row+1),"Shipment "+(row+1),22f,Muted,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(50f,-196f-row*168f),new Vector2(160f,30f),new Vector2(0f,.5f));
            for (int i=0;i<6;i++)
                tiles.Add(Tile(box,new Vector2(0f,1f),new Vector2(214f+i*144f,-146f-row*168f),new Vector2(128f,148f),true,true,new Vector2(0f,1f)));
        }
        panel.tiles=tiles.ToArray();
        return panel;
    }

    static SettingsPanel BuildSettings(Transform canvas,bool menu=false)
    {
        var (overlay,card)=Overlay(canvas,"Pengaturan",new Vector2(menu ? 690f : 600f,600f));
        var panel=overlay.gameObject.AddComponent<SettingsPanel>();
        panel.overlay=overlay;
        panel.card=card;
        var top=new Vector2(.5f,1f);
        if (menu) MenuHeader(card,"Settings",86f);
        else Text(card,"Judul","Settings",48f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,top,new Vector2(0f,-36f),new Vector2(520f,60f),top);
        Text(card,"Label musik","Music",26f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,top,new Vector2(-244f,-142f),new Vector2(200f,40f),new Vector2(0f,.5f));
        panel.music=Slider(card,new Vector2(80f,-142f));
        Text(card,"Label efek","Sound effects",26f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,top,new Vector2(-244f,-215f),new Vector2(200f,40f),new Vector2(0f,.5f));
        panel.effects=Slider(card,new Vector2(80f,-215f));
        if (menu)
        {
            foreach (var slider in new[] { panel.music,panel.effects })
            {
                slider.GetComponent<RectTransform>().sizeDelta=new Vector2(220f,23f);
                slider.fillRect.GetComponent<Image>().color=MenuForest;
                slider.handleRect.GetComponent<Image>().color=MenuForest;
                slider.transform.Find("Background").GetComponent<Image>().color=Hex("#D3C4A5");
            }
            panel.musicPercent=Text(card,"Music amount","",24f,Ink,TextAlignmentOptions.Right,FontStyles.Bold,top,new Vector2(249f,-142f),new Vector2(78f,40f),new Vector2(.5f,.5f));
            panel.effectsPercent=Text(card,"Effects amount","",24f,Ink,TextAlignmentOptions.Right,FontStyles.Bold,top,new Vector2(249f,-215f),new Vector2(78f,40f),new Vector2(.5f,.5f));
            var rule=Rect(card,"Rule",top,new Vector2(0f,-266f),new Vector2(580f,2f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
            rule.color=Hex("#A89D7E");
            rule.raycastTarget=false;
        }
        var (reset,resetLabel)=Button(card,"Hapus progres","Reset progress",top,new Vector2(0f,menu ? -400f : -310f),new Vector2(340f,64f),false);
        panel.reset=reset;
        panel.resetLabel=resetLabel;
        panel.tutorial=Button(card,"Ulangi tutorial","Replay tutorial",top,new Vector2(0f,menu ? -318f : -390f),new Vector2(340f,64f),false).Item1;
        panel.close=Button(card,"Selesai","Done",new Vector2(.5f,0f),new Vector2(0f,36f),new Vector2(340f,72f),true).Item1;
        return panel;
    }

    static PausePanel BuildPause(Transform canvas,SettingsPanel settings,ToolController controller)
    {
        var (overlay,card)=Overlay(canvas,"Jeda",new Vector2(500f,560f));
        var panel=overlay.gameObject.AddComponent<PausePanel>();
        panel.overlay=overlay;
        panel.card=card;
        panel.settingsPanel=settings;
        panel.tools=controller;
        Text(card,"Judul","Paused",52f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-40f),new Vector2(420f,64f),new Vector2(.5f,1f));
        panel.resume=Button(card,"Lanjutkan","Continue",new Vector2(.5f,1f),new Vector2(0f,-150f),new Vector2(360f,72f),true).Item1;
        panel.restart=Button(card,"Ulangi","Replay shipment",new Vector2(.5f,1f),new Vector2(0f,-240f),new Vector2(360f,72f),false).Item1;
        panel.settings=Button(card,"Pengaturan","Settings",new Vector2(.5f,1f),new Vector2(0f,-330f),new Vector2(360f,72f),false).Item1;
        panel.menu=Button(card,"Menu","Main menu",new Vector2(.5f,1f),new Vector2(0f,-420f),new Vector2(360f,72f),false).Item1;
        return panel;
    }

    // ---------- Menu utama ----------
    static void BuildMenu()
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        BuildMenuSet();
        Audio();
        new GameObject("Efek",typeof(Effects)).GetComponent<Effects>().particleMaterial=EffectMaterial();

        var canvas=Canvas("Canvas");
        var controller=new GameObject("Menu").AddComponent<MainMenuController>();
        BuildMenuFront(canvas,controller);

        // Choose a shipment using the same box illustration as the in-game delivery.
        var top=new Vector2(.5f,1f);
        var (packages,packagesCard)=Overlay(canvas,"Pilih kiriman",new Vector2(1500f,750f));
        controller.packagesOverlay=packages;
        controller.packagesCard=packagesCard;
        MenuHeader(packagesCard,"Choose Shipment",160f,"Pick a shipment to open and discover elements.");
        controller.packagesClose=IconButton(packagesCard,"Tutup","icon_close",new Vector2(1f,1f),new Vector2(-31f,-32f),MenuCream,Ink);
        controller.packages=new MainMenuController.PackageCard[3];
        for (int i=0;i<3;i++)
        {
            var item=Framed(packagesCard,"Kiriman "+(i+1),top,new Vector2((i-1)*460f,-185f),new Vector2(430f,522f),top,Hex("#A3987B"),Hex("#F5E5C4"),2f);
            var entry=new MainMenuController.PackageCard();
            entry.title=Text(item,"Judul","Shipment "+(i+1),38f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,top,new Vector2(0f,-22f),new Vector2(380f,55f),top);
            MenuIllustration(item,"icon_box",top,new Vector2(0f,-204f),new Vector2(310f,260f));
            var badge=Card(item,"Progress badge",top,new Vector2(0f,-337f),new Vector2(294f,49f),top,Hex("#DECAA4"),false);
            entry.progress=Text(badge,"Progres","Unopened",25f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(286f,46f),new Vector2(.5f,.5f));
            entry.progressBackground=badge.Find("Isi").GetComponent<Image>();
            (entry.play,entry.playLabel)=Button(item,"Main","Play",new Vector2(.5f,0f),new Vector2(0f,32f),new Vector2(344f,70f),true);
            controller.packages[i]=entry;
        }

        var card=BuildCard(canvas,null);
        controller.collectionPanel=BuildCollection(canvas,card,null);
        controller.settingsPanel=BuildSettings(canvas,menu:true);
        card.overlay.transform.SetAsLastSibling();

        // First-launch note framed like the other menu panels.
        var (warning,warningCard)=Overlay(canvas,"Peringatan",new Vector2(1010f,560f));
        controller.warning=warning;
        controller.warningCard=warningCard;
        MenuHeader(warningCard,"Before You Begin",106f);
        MenuIllustration(warningCard,"icon_blender",top,new Vector2(-300f,-267f),new Vector2(215f,225f));
        var line=Rect(warningCard,"Rule",top,new Vector2(-145f,-268f),new Vector2(2f,235f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        line.color=Hex("#AA9C7D");
        line.raycastTarget=false;
        Text(warningCard,"Isi","The experiments in this game are fictional and simplified.\n\nDo not try cutting, burning, or applying electricity to objects at home.",31f,Ink,TextAlignmentOptions.MidlineLeft,FontStyles.Normal,top,new Vector2(164f,-267f),new Vector2(540f,250f),new Vector2(.5f,.5f));
        controller.warningOk=Button(warningCard,"Mengerti","I understand",new Vector2(.5f,0f),new Vector2(0f,35f),new Vector2(410f,76f),true).Item1;
        warning.transform.SetAsLastSibling();
        EditorSceneManager.SaveScene(UnityEngine.SceneManagement.SceneManager.GetActiveScene(),MenuScene);
    }

    // ---------- Komponen UI ----------
    static RectTransform Rect(Transform parent,string name,Vector2 anchor,Vector2 position,Vector2 size,Vector2 pivot)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.anchorMin=rect.anchorMax=anchor;
        rect.pivot=pivot;
        rect.anchoredPosition=position;
        rect.sizeDelta=size;
        return rect;
    }

    static RectTransform Stretch(Transform parent,string name)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.anchorMin=Vector2.zero;
        rect.anchorMax=Vector2.one;
        rect.offsetMin=rect.offsetMax=Vector2.zero;
        return rect;
    }

    // Panel putih bersudut bulat dengan bayangan lembut.
    static RectTransform Card(Transform parent,string name,Vector2 anchor,Vector2 position,Vector2 size,Vector2 pivot,Color? color=null,bool shadow=true)
    {
        var rect=Rect(parent,name,anchor,position,size,pivot);
        if (shadow)
        {
            var glow=Rect(rect,"Bayangan",new Vector2(.5f,.5f),new Vector2(0f,-8f),size+new Vector2(56f,56f),new Vector2(.5f,.5f));
            var shade=glow.gameObject.AddComponent<Image>();
            shade.sprite=ShadowSprite;
            shade.type=Image.Type.Sliced;
            shade.color=new Color(.18f,.23f,.25f,.35f);
            shade.raycastTarget=false;
            glow.SetAsFirstSibling();
        }
        var body=Rect(rect,"Isi",new Vector2(.5f,.5f),Vector2.zero,size,new Vector2(.5f,.5f));
        var image=body.gameObject.AddComponent<Image>();
        image.sprite=RoundSprite;
        image.type=Image.Type.Sliced;
        image.pixelsPerUnitMultiplier=1.4f;
        image.color=color ?? Panel;
        // Isi panel memakai RectTransform luar supaya anchor anak tetap mudah dibaca.
        body.SetAsFirstSibling();
        if (shadow) rect.GetChild(1).SetAsFirstSibling();
        return rect;
    }

    static (CanvasGroup,RectTransform) Overlay(Transform canvas,string name,Vector2 size)
    {
        var dim=Stretch(canvas,name);
        var image=dim.gameObject.AddComponent<Image>();
        image.color=new Color(.14f,.18f,.2f,.55f);
        var group=dim.gameObject.AddComponent<CanvasGroup>();
        var card=Card(dim,"Kartu",new Vector2(.5f,.5f),Vector2.zero,size,new Vector2(.5f,.5f),Cream);
        dim.gameObject.SetActive(false);
        return (group,card);
    }

    static TMP_Text Text(Transform parent,string name,string text,float size,Color color,TextAlignmentOptions alignment,FontStyles style,Vector2 anchor,Vector2 position,Vector2 box,Vector2 pivot)
    {
        var label=Rect(parent,name,anchor,position,box,pivot).gameObject.AddComponent<TextMeshProUGUI>();
        label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        label.text=text;
        label.fontSize=size;
        label.color=color;
        label.alignment=alignment;
        label.fontStyle=style;
        label.enableWordWrapping=true;
        label.overflowMode=TextOverflowModes.Overflow;
        label.raycastTarget=false;
        return label;
    }

    static void Style(Button button)
    {
        var colors=button.colors;
        colors.normalColor=Color.white;
        colors.highlightedColor=new Color(.94f,.94f,.94f);
        colors.pressedColor=new Color(.84f,.84f,.84f);
        colors.selectedColor=Color.white;
        colors.disabledColor=new Color(.8f,.8f,.8f,.6f);
        colors.fadeDuration=.08f;
        button.colors=colors;
        button.navigation=new Navigation { mode=Navigation.Mode.None };
    }

    static (Button,TMP_Text) Button(Transform parent,string name,string caption,Vector2 anchor,Vector2 position,Vector2 size,bool primary)
    {
        var rect=Rect(parent,name,anchor,position,size,new Vector2(.5f,anchor.y));
        var image=rect.gameObject.AddComponent<Image>();
        image.sprite=RoundSprite;
        image.type=Image.Type.Sliced;
        image.pixelsPerUnitMultiplier=1.6f;
        image.color=primary ? Hex("#37482F") : Hex("#F4E8CD");
        if (!primary)
        {
            var outline=rect.gameObject.AddComponent<Outline>();
            outline.effectColor=LineColor;
            outline.effectDistance=new Vector2(2f,-2f);
        }
        else
        {
            var shadow=rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor=new Color(.19f,.23f,.14f,.35f);
            shadow.effectDistance=new Vector2(0f,-5f);
        }
        var button=rect.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        Style(button);
        var label=Text(rect,"Teks",caption,primary ? 30f : 28f,primary ? Color.white : Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,size-new Vector2(24f,8f),new Vector2(.5f,.5f));
        return (button,label);
    }

    static Button IconButton(Transform parent,string name,string icon,Vector2 anchor,Vector2 position,Color back,Color tint)
    {
        var rect=Rect(parent,name,anchor,position,new Vector2(92f,92f),anchor);
        var shadow=Rect(rect,"Bayangan",new Vector2(.5f,.5f),new Vector2(0f,-5f),new Vector2(130f,130f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        shadow.sprite=ShadowSprite;
        shadow.type=Image.Type.Sliced;
        shadow.color=new Color(.18f,.23f,.25f,.3f);
        shadow.raycastTarget=false;
        var image=rect.gameObject.AddComponent<Image>();
        image.sprite=CircleSprite;
        image.color=back;
        var button=rect.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        Style(button);
        if (icon==null) return button;
        var glyph=Rect(rect,"Ikon",new Vector2(.5f,.5f),Vector2.zero,new Vector2(52f,52f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        glyph.sprite=LoadSprite(icon);
        glyph.color=tint;
        glyph.raycastTarget=false;
        return button;
    }

    static ElementTile Tile(Transform parent,Vector2 anchor,Vector2 position,Vector2 size,bool caption,bool clickable,Vector2 pivot)
    {
        var rect=Rect(parent,"Unsur",anchor,position,size,pivot);
        var border=rect.gameObject.AddComponent<Image>();
        border.sprite=RoundSprite;
        border.type=Image.Type.Sliced;
        border.pixelsPerUnitMultiplier=2.4f;
        var inner=Rect(rect,"Isi",new Vector2(.5f,.5f),Vector2.zero,size-new Vector2(6f,6f),new Vector2(.5f,.5f));
        var background=inner.gameObject.AddComponent<Image>();
        background.sprite=RoundSprite;
        background.type=Image.Type.Sliced;
        background.pixelsPerUnitMultiplier=2.6f;
        background.raycastTarget=false;
        var tile=rect.gameObject.AddComponent<ElementTile>();
        tile.border=border;
        tile.background=background;
        float symbolSize=Mathf.Min(size.x,size.y)*(caption ? .38f : .44f);
        tile.symbol=Text(rect,"Simbol","?",symbolSize,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),new Vector2(0f,caption ? 14f : 0f),size,new Vector2(.5f,.5f));
        if (caption) tile.caption=Text(rect,"Nama","",17f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,0f),new Vector2(0f,22f),new Vector2(size.x-8f,26f),new Vector2(.5f,.5f));
        if (clickable)
        {
            tile.button=rect.gameObject.AddComponent<Button>();
            tile.button.targetGraphic=border;
            Style(tile.button);
        }
        else border.raycastTarget=false;
        return tile;
    }

    static Slider Slider(Transform parent,Vector2 position)
    {
        var resources=new DefaultControls.Resources { standard=RoundSprite,background=RoundSprite,knob=CircleSprite };
        var slider=DefaultControls.CreateSlider(resources).GetComponent<Slider>();
        var rect=(RectTransform)slider.transform;
        rect.SetParent(parent,false);
        rect.anchorMin=rect.anchorMax=new Vector2(.5f,1f);
        rect.pivot=new Vector2(.5f,.5f);
        rect.anchoredPosition=position;
        rect.sizeDelta=new Vector2(300f,28f);
        foreach (var image in slider.GetComponentsInChildren<Image>())
        {
            image.type=image.sprite==RoundSprite ? Image.Type.Sliced : Image.Type.Simple;
            image.pixelsPerUnitMultiplier=4f;
            image.color=image.name=="Background" ? Mint : image.name=="Fill" ? Terra : Panel;
        }
        var handle=slider.handleRect;
        handle.sizeDelta=new Vector2(40f,0f);
        handle.gameObject.AddComponent<Shadow>().effectDistance=new Vector2(0f,-3f);
        slider.navigation=new Navigation { mode=Navigation.Mode.None };
        return slider;
    }
}
