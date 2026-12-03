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

// Scene MainMenu, Gameplay, dan MechanicTest beserta seluruh UI-nya.
public static partial class GameBuilder
{
    public const string MenuScene="Assets/Scenes/MainMenu.unity";
    public const string GameScene="Assets/Scenes/Gameplay.unity";
    public const string TestScene="Assets/Scenes/MechanicTest.unity";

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
        BuildGameplay(library,tools,GameScene,false);
        BuildGameplay(library,tools,TestScene,true);
        BuildMenu(library);
        EditorBuildSettings.scenes=new[]
        {
            new EditorBuildSettingsScene(MenuScene,true),
            new EditorBuildSettingsScene(GameScene,true),
        };
    }

    // ---------- Lingkungan meja ----------
    static Camera Environment(Color background)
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
        light.shadows=LightShadows.Soft;
        light.shadowStrength=.45f;
        light.transform.rotation=Quaternion.Euler(52f,-28f,0f);

        // Pengaturan toon diubah di Assets/Art/Shaders/ToonSettings.asset. Objek ini hanya memasangnya saat scene dibuka.
        var look=new GameObject("Pengaturan toon").AddComponent<ToonLook>();
        look.settings=ToonSettingsAsset();
        look.settings.Apply();

        // Post-processing (Assets/Art/PostProcess/Suasana.asset), berkas cahaya, dan debu.
        Atmosphere(camera);

        var wood=Toon("meja_kayu","#E8DCC8");
        var edge=Toon("meja_tepi","#D6C3A3");
        var table=new GameObject("Meja");
        Part(table,PrimitiveType.Cube,"Permukaan",new Vector3(0f,-.25f,0f),Vector3.zero,new Vector3(17.6f,.5f,13.2f),wood,true);
        Part(table,PrimitiveType.Cube,"Tepi depan",new Vector3(0f,-.62f,-6.62f),Vector3.zero,new Vector3(17.8f,.3f,.3f),edge);
        var mat=Toon("alas_potong",Hex("#CFE8DF"),true);
        mat.SetTexture("_BaseMap",LoadSprite("ui_grid") ? LoadSprite("ui_grid").texture : null);
        mat.SetTextureScale("_BaseMap",new Vector2(5.2f,4.8f));
        Part(table,PrimitiveType.Cube,"Alas potong",new Vector3(0f,.012f,-.25f),Vector3.zero,new Vector3(10.4f,.025f,9.6f),mat);
        // Tempat alat dan blender diberi alas kecil supaya terlihat sebagai rak.
        var tray=Toon("alas_rak","#DCCDB3");
        Part(table,PrimitiveType.Cylinder,"Alas blender",new Vector3(-6.6f,.006f,0f),Vector3.zero,new Vector3(2.6f,.006f,2.6f),tray);
        foreach (var z in new[] { 2.3f,-.2f,-2.7f })
            Part(table,PrimitiveType.Cylinder,"Alas alat",new Vector3(6.7f,.006f,z),Vector3.zero,new Vector3(1.9f,.006f,1.9f),tray);

        return camera;
    }

    // Percobaan tampilan, hanya di scene MechanicTest: lampu putih dan kamera perspective dari atas.
    // Kalau sudah cocok, nilainya bisa dipindah ke Environment supaya scene Gameplay ikut.
    const float TestPitch=60f;     // sudut kamera dari bidang meja, 50 sampai 75
    const float TestFov=35f;       // field of view vertikal
    const float TestFrame=11f;     // tinggi area yang terlihat di tengah meja. Besar = kamera mundur

    static void TestView(Camera camera)
    {
        camera.orthographic=false;
        camera.fieldOfView=TestFov;
        camera.nearClipPlane=.3f;
        camera.farClipPlane=60f;
        var rotation=Quaternion.Euler(TestPitch,0f,0f);
        float distance=TestFrame*.5f/Mathf.Tan(TestFov*.5f*Mathf.Deg2Rad);
        camera.transform.SetPositionAndRotation(-(rotation*Vector3.forward)*distance,rotation);

        var light=GameObject.Find("Cahaya").GetComponent<Light>();
        light.color=Color.white;
        light.intensity=1f;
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
    static void BuildGameplay(ItemLibrary library,ToolSet tools,string path,bool sandbox)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=Environment(Hex("#DDEBE6"));
        if (sandbox) TestView(camera);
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

        var hud=BuildHud(canvas,controller,camera,sandbox);
        var card=BuildCard(canvas,controller);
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

    static Hud BuildHud(Transform canvas,ToolController controller,Camera camera,bool sandbox)
    {
        var root=Stretch(canvas,"HUD");
        var hud=root.gameObject.AddComponent<Hud>();
        hud.gameCamera=camera;

        // Kiri atas: kiriman dan unsur target.
        var info=Card(root,"Kiriman",new Vector2(0f,1f),new Vector2(32f,-28f),new Vector2(596f,176f),new Vector2(0f,1f));
        hud.title=Text(info,"Judul",sandbox ? "Uji mekanik" : "Kiriman 1",40f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(28f,-18f),new Vector2(360f,52f),new Vector2(0f,1f));
        hud.counter=Text(info,"Jumlah","0/6 unsur",24f,Muted,TextAlignmentOptions.Right,FontStyles.Normal,new Vector2(1f,1f),new Vector2(-28f,-28f),new Vector2(200f,36f),new Vector2(1f,1f));
        var slots=new ElementTile[6];
        for (int i=0;i<6;i++) slots[i]=Tile(info,new Vector2(0f,1f),new Vector2(28f+i*92f,-82f),new Vector2(80f,80f),false,false,new Vector2(0f,1f));
        hud.slots=slots;

        // Tengah atas: petunjuk alat.
        var hint=Card(root,"Petunjuk alat",new Vector2(.5f,1f),new Vector2(40f,-36f),new Vector2(720f,64f),new Vector2(.5f,1f));
        controller.status=Text(hint,"Teks","",24f,Ink,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,.5f),Vector2.zero,new Vector2(690f,56f),new Vector2(.5f,.5f));

        // Kanan atas: koleksi dan menu.
        hud.collectionButton=IconButton(root,"Koleksi","icon_collection",new Vector2(1f,1f),new Vector2(-142f,-32f),Panel,Ink);
        hud.hintButton=IconButton(root,"Petunjuk",null,new Vector2(1f,1f),new Vector2(-252f,-32f),Butter,Ink);
        Text(hud.hintButton.transform,"Tanda","?",48f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),new Vector2(0f,2f),new Vector2(92f,92f),new Vector2(.5f,.5f));
        hud.pauseButton=IconButton(root,"Menu","icon_menu",new Vector2(1f,1f),new Vector2(-32f,-32f),Panel,Ink);

        // Bawah: toolbar alat.
        var bar=Card(root,"Toolbar",new Vector2(.5f,0f),new Vector2(0f,22f),new Vector2(840f,156f),new Vector2(.5f,0f));
        controller.knifeButton=ToolSlot(bar,"Pisau","icon_knife","1",-330f);
        controller.torchButton=ToolSlot(bar,"Blowtorch","icon_torch","2",-180f);
        controller.blenderButton=ToolSlot(bar,"Blender","icon_blender","3",-30f);
        controller.batteryButton=ToolSlot(bar,"Setrum","icon_battery","4",120f);
        var divider=Rect(bar,"Garis",new Vector2(.5f,.5f),new Vector2(215f,0f),new Vector2(3f,96f),new Vector2(.5f,.5f));
        divider.gameObject.AddComponent<Image>().color=LineColor;
        var clean=ToolSlot(bar,"Bersihkan","icon_clean","",315f);
        clean.ring.enabled=false;
        clean.dot.enabled=false;
        hud.cleanButton=clean.button;
        Object.DestroyImmediate(clean);

        // Nama barang yang mengikuti kursor.
        var label=Rect(root,"Nama barang",new Vector2(0f,0f),Vector2.zero,new Vector2(260f,44f),new Vector2(0f,1f));
        var labelImage=label.gameObject.AddComponent<Image>();
        labelImage.sprite=RoundSprite;
        labelImage.type=Image.Type.Sliced;
        labelImage.pixelsPerUnitMultiplier=2.2f;
        labelImage.color=new Color(.18f,.23f,.25f,.9f);
        labelImage.raycastTarget=false;
        var fit=label.gameObject.AddComponent<HorizontalLayoutGroup>();
        fit.padding=new RectOffset(18,18,6,6);
        fit.childControlWidth=fit.childControlHeight=true;
        label.gameObject.AddComponent<ContentSizeFitter>().horizontalFit=ContentSizeFitter.FitMode.PreferredSize;
        Text(label,"Teks","Pisang",22f,Color.white,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(220f,34f),new Vector2(.5f,.5f));
        label.gameObject.SetActive(false);
        controller.hoverLabel=label;
        return hud;
    }

    static ToolButton ToolSlot(RectTransform bar,string name,string icon,string key,float x)
    {
        var slot=Rect(bar,name,new Vector2(.5f,.5f),new Vector2(x,10f),new Vector2(112f,112f),new Vector2(.5f,.5f));
        var back=slot.gameObject.AddComponent<Image>();
        back.sprite=CircleSprite;
        back.color=Panel2;
        var button=slot.gameObject.AddComponent<Button>();
        button.targetGraphic=back;
        Style(button);
        var tool=slot.gameObject.AddComponent<ToolButton>();
        tool.button=button;
        var ring=Rect(slot,"Cincin",new Vector2(.5f,.5f),Vector2.zero,new Vector2(122f,122f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        ring.sprite=RingSprite;
        ring.color=Terra;
        ring.raycastTarget=false;
        ring.enabled=false;
        tool.ring=ring;
        var iconRect=Rect(slot,"Ikon",new Vector2(.5f,.5f),new Vector2(0f,4f),new Vector2(96f,96f),new Vector2(.5f,.5f));
        var iconImage=iconRect.gameObject.AddComponent<Image>();
        iconImage.sprite=LoadSprite(icon);
        iconImage.preserveAspect=true;
        iconImage.raycastTarget=false;
        if (icon=="icon_clean") { iconImage.color=Terra; iconRect.sizeDelta=new Vector2(64f,64f); }
        tool.icon=iconRect;
        var dot=Rect(slot,"Di meja",new Vector2(1f,1f),new Vector2(-12f,-12f),new Vector2(20f,20f),new Vector2(.5f,.5f)).gameObject.AddComponent<Image>();
        dot.sprite=CircleSprite;
        dot.color=Hex("#5FBF95");
        dot.raycastTarget=false;
        dot.enabled=false;
        tool.dot=dot;
        Text(slot,"Nama",name,19f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,0f),new Vector2(0f,-22f),new Vector2(150f,28f),new Vector2(.5f,.5f));
        if (key.Length>0)
        {
            var badge=Rect(slot,"Tombol",new Vector2(0f,1f),new Vector2(10f,-10f),new Vector2(28f,28f),new Vector2(.5f,.5f));
            var badgeImage=badge.gameObject.AddComponent<Image>();
            badgeImage.sprite=CircleSprite;
            badgeImage.color=Ink;
            badgeImage.raycastTarget=false;
            Text(badge,"Angka",key,17f,Color.white,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(28f,28f),new Vector2(.5f,.5f));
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
        popup.group=Text(header,"Golongan","NONLOGAM",18f,Ink,TextAlignmentOptions.Right,FontStyles.Bold,new Vector2(1f,1f),new Vector2(-26f,-26f),new Vector2(300f,30f),new Vector2(1f,1f));
        var badge=Card(card,"Label baru",new Vector2(.5f,1f),new Vector2(0f,22f),new Vector2(250f,52f),new Vector2(.5f,.5f),Butter);
        Text(badge,"Teks","UNSUR BARU!",24f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(240f,44f),new Vector2(.5f,.5f));
        popup.badge=badge.GetComponentInChildren<TMP_Text>();
        popup.badge.transform.parent.SetAsLastSibling();
        popup.elementName=Text(card,"Nama","Karbon",56f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-336f),new Vector2(480f,70f),new Vector2(.5f,1f));
        Text(card,"Label ditemukan","DITEMUKAN DARI",17f,Muted,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-414f),new Vector2(480f,26f),new Vector2(.5f,1f));
        popup.found=Text(card,"Ditemukan","",25f,Ink,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-442f),new Vector2(460f,70f),new Vector2(.5f,1f));
        var noteBox=Card(card,"Catatan",new Vector2(.5f,1f),new Vector2(0f,-522f),new Vector2(470f,74f),new Vector2(.5f,1f),Panel2,false);
        popup.note=Text(noteBox,"Teks","",19f,Muted,TextAlignmentOptions.Center,FontStyles.Italic,new Vector2(.5f,.5f),Vector2.zero,new Vector2(440f,66f),new Vector2(.5f,.5f));
        var (button,label)=Button(card,"Tutup","Simpan ke koleksi",new Vector2(.5f,0f),new Vector2(0f,30f),new Vector2(330f,70f),true);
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
        panel.title=Text(card,"Judul","Kiriman 1 selesai!",54f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-124f),new Vector2(740f,66f),new Vector2(.5f,1f));
        panel.subtitle=Text(card,"Subjudul","Keenam unsur sudah ditemukan.",26f,Muted,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-192f),new Vector2(740f,40f),new Vector2(.5f,1f));
        var tiles=new ElementTile[6];
        for (int i=0;i<6;i++) tiles[i]=Tile(card,new Vector2(.5f,1f),new Vector2((i-2.5f)*112f,-250f),new Vector2(96f,96f),false,false,new Vector2(.5f,1f));
        panel.tiles=tiles;
        var (next,nextLabel)=Button(card,"Lanjut","Buka kiriman 2",new Vector2(.5f,0f),new Vector2(150f,40f),new Vector2(330f,72f),true);
        panel.next=next;
        panel.nextLabel=nextLabel;
        panel.stay=Button(card,"Tetap","Tetap di meja",new Vector2(.5f,0f),new Vector2(-200f,40f),new Vector2(250f,72f),false).Item1;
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
        Text(box,"Judul","Koleksi unsur",48f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(48f,-34f),new Vector2(600f,60f),new Vector2(0f,1f));
        panel.counter=Text(box,"Jumlah","",24f,Muted,TextAlignmentOptions.Left,FontStyles.Normal,new Vector2(0f,1f),new Vector2(50f,-94f),new Vector2(600f,34f),new Vector2(0f,1f));
        panel.close=IconButton(box,"Tutup","icon_close",new Vector2(1f,1f),new Vector2(-28f,-28f),Panel2,Ink);
        var tiles=new List<ElementTile>();
        for (int row=0;row<3;row++)
        {
            Text(box,"Baris "+(row+1),"Kiriman "+(row+1),22f,Muted,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(50f,-196f-row*168f),new Vector2(160f,30f),new Vector2(0f,.5f));
            for (int i=0;i<6;i++)
                tiles.Add(Tile(box,new Vector2(0f,1f),new Vector2(214f+i*144f,-146f-row*168f),new Vector2(128f,148f),true,true,new Vector2(0f,1f)));
        }
        panel.tiles=tiles.ToArray();
        return panel;
    }

    static SettingsPanel BuildSettings(Transform canvas)
    {
        var (overlay,card)=Overlay(canvas,"Pengaturan",new Vector2(600f,520f));
        var panel=overlay.gameObject.AddComponent<SettingsPanel>();
        panel.overlay=overlay;
        panel.card=card;
        Text(card,"Judul","Pengaturan",48f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-36f),new Vector2(520f,60f),new Vector2(.5f,1f));
        Text(card,"Label musik","Musik",26f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(-230f,-140f),new Vector2(200f,40f),new Vector2(0f,.5f));
        panel.music=Slider(card,new Vector2(80f,-140f));
        Text(card,"Label efek","Efek suara",26f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(-230f,-220f),new Vector2(200f,40f),new Vector2(0f,.5f));
        panel.effects=Slider(card,new Vector2(80f,-220f));
        var (reset,resetLabel)=Button(card,"Hapus progres","Hapus progres",new Vector2(.5f,1f),new Vector2(0f,-310f),new Vector2(300f,64f),false);
        panel.reset=reset;
        panel.resetLabel=resetLabel;
        panel.close=Button(card,"Selesai","Selesai",new Vector2(.5f,0f),new Vector2(0f,36f),new Vector2(300f,72f),true).Item1;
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
        Text(card,"Judul","Jeda",52f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-40f),new Vector2(420f,64f),new Vector2(.5f,1f));
        panel.resume=Button(card,"Lanjutkan","Lanjutkan",new Vector2(.5f,1f),new Vector2(0f,-150f),new Vector2(360f,72f),true).Item1;
        panel.restart=Button(card,"Ulangi","Ulangi kiriman",new Vector2(.5f,1f),new Vector2(0f,-240f),new Vector2(360f,72f),false).Item1;
        panel.settings=Button(card,"Pengaturan","Pengaturan",new Vector2(.5f,1f),new Vector2(0f,-330f),new Vector2(360f,72f),false).Item1;
        panel.menu=Button(card,"Menu","Ke menu utama",new Vector2(.5f,1f),new Vector2(0f,-420f),new Vector2(360f,72f),false).Item1;
        return panel;
    }

    // ---------- Menu utama ----------
    static void BuildMenu(ItemLibrary library)
    {
        EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var camera=Environment(Hex("#E3EEE9"));
        Audio();
        new GameObject("Efek",typeof(Effects)).GetComponent<Effects>().particleMaterial=EffectMaterial();

        // Barang dari ketiga kiriman mengapung di sisi kanan.
        var backdrop=new GameObject("Latar").AddComponent<MenuBackdrop>();
        backdrop.view=camera;
        var floaters=new List<Transform>();
        var spots=new (string id,Vector3 position,float turn)[]
        {
            ("pisang",new Vector3(.6f,0f,1.9f),20f),("segelas_es",new Vector3(5.5f,0f,2.3f),0f),("garam",new Vector3(1.3f,0f,-.7f),-15f),
            ("telur",new Vector3(4.7f,0f,-1.1f),0f),("zamrud",new Vector3(6.4f,0f,.1f),30f),("kaleng_soda",new Vector3(2.5f,0f,3f),10f),
            ("korek",new Vector3(.5f,0f,-2.7f),-25f),("balon",new Vector3(6.6f,0f,3.6f),0f),("kamera",new Vector3(3.3f,0f,-2.6f),0f),
        };
        foreach (var (id,position,turn) in spots)
        {
            var prefab=AssetDatabase.LoadAssetAtPath<GameObject>(ItemFolder+id+".prefab");
            if (!prefab) continue;
            var copy=(GameObject)PrefabUtility.InstantiatePrefab(prefab);
            copy.transform.SetPositionAndRotation(position,Quaternion.Euler(0f,turn,0f));
            copy.transform.SetParent(backdrop.transform,true);
            floaters.Add(copy.transform);
        }
        var box=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ToolFolder+"kardus.prefab"));
        box.transform.SetPositionAndRotation(new Vector3(3.3f,0f,.8f),Quaternion.Euler(0f,-12f,0f));
        box.transform.SetParent(backdrop.transform,true);
        backdrop.floaters=floaters.ToArray();

        var canvas=Canvas("Canvas");
        var controller=new GameObject("Menu").AddComponent<MainMenuController>();
        var main=Card(canvas,"Panel utama",new Vector2(0f,.5f),new Vector2(90f,0f),new Vector2(640f,900f),new Vector2(0f,.5f),new Color(1f,1f,1f,.94f));
        main.gameObject.AddComponent<CanvasGroup>();
        controller.mainPanel=main;
        var logo=Rect(main,"Logo",new Vector2(.5f,1f),new Vector2(0f,-56f),new Vector2(132f,132f),new Vector2(.5f,1f)).gameObject.AddComponent<Image>();
        logo.sprite=LoadSprite("logo_atom");
        logo.color=Terra;
        Text(main,"Judul","Back to Atoms",80f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-196f),new Vector2(600f,96f),new Vector2(.5f,1f));
        Text(main,"Tagline","Urai benda sehari-hari sampai ketemu unsur di dalamnya.",27f,Muted,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-290f),new Vector2(520f,76f),new Vector2(.5f,1f));
        var (play,playLabel)=Button(main,"Main","Mulai main",new Vector2(.5f,1f),new Vector2(0f,-400f),new Vector2(500f,84f),true);
        controller.play=play;
        controller.playLabel=playLabel;
        controller.choose=Button(main,"Pilih kiriman","Pilih kiriman",new Vector2(.5f,1f),new Vector2(0f,-500f),new Vector2(500f,76f),false).Item1;
        controller.collection=Button(main,"Koleksi","Koleksi unsur",new Vector2(.5f,1f),new Vector2(0f,-590f),new Vector2(500f,76f),false).Item1;
        controller.settings=Button(main,"Pengaturan","Pengaturan",new Vector2(.5f,1f),new Vector2(0f,-680f),new Vector2(500f,76f),false).Item1;
        controller.quit=Button(main,"Keluar","Keluar",new Vector2(.5f,1f),new Vector2(0f,-770f),new Vector2(500f,76f),false).Item1;
        Text(canvas,"Kredit","Gamevidia · Arkavidia 11.0 · Tema Back to Basics",20f,new Color(.18f,.23f,.25f,.6f),TextAlignmentOptions.Right,FontStyles.Normal,new Vector2(1f,0f),new Vector2(-36f,26f),new Vector2(800f,32f),new Vector2(1f,0f));

        // Pilih kiriman.
        var (packages,packagesCard)=Overlay(canvas,"Pilih kiriman",new Vector2(1500f,760f));
        controller.packagesOverlay=packages;
        controller.packagesCard=packagesCard;
        Text(packagesCard,"Judul","Pilih kiriman",50f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,1f),new Vector2(56f,-36f),new Vector2(700f,62f),new Vector2(0f,1f));
        controller.packagesClose=IconButton(packagesCard,"Tutup","icon_close",new Vector2(1f,1f),new Vector2(-28f,-28f),Panel2,Ink);
        var colors=new[] { Butter,Mint,Hex("#DCD3F2") };
        controller.packages=new MainMenuController.PackageCard[3];
        for (int i=0;i<3;i++)
        {
            var item=Card(packagesCard,"Kiriman "+(i+1),new Vector2(.5f,.5f),new Vector2((i-1)*470f,-40f),new Vector2(440f,560f),new Vector2(.5f,.5f),Panel2,false);
            var band=Rect(item,"Pita",new Vector2(.5f,1f),new Vector2(0f,-10f),new Vector2(420f,120f),new Vector2(.5f,1f)).gameObject.AddComponent<Image>();
            band.sprite=RoundSprite;
            band.type=Image.Type.Sliced;
            band.color=colors[i];
            var entry=new MainMenuController.PackageCard();
            entry.title=Text(band.rectTransform,"Judul","Kiriman "+(i+1),40f,Ink,TextAlignmentOptions.Left,FontStyles.Bold,new Vector2(0f,.5f),new Vector2(26f,14f),new Vector2(380f,50f),new Vector2(0f,.5f));
            entry.progress=Text(band.rectTransform,"Progres","",22f,Ink,TextAlignmentOptions.Left,FontStyles.Normal,new Vector2(0f,.5f),new Vector2(28f,-26f),new Vector2(380f,30f),new Vector2(0f,.5f));
            entry.items=Text(item,"Barang","",22f,Muted,TextAlignmentOptions.Center,FontStyles.Italic,new Vector2(.5f,1f),new Vector2(0f,-146f),new Vector2(390f,64f),new Vector2(.5f,1f));
            entry.tiles=new ElementTile[6];
            for (int k=0;k<6;k++)
                entry.tiles[k]=Tile(item,new Vector2(.5f,1f),new Vector2((k%3-1)*112f,-230f-(k/3)*112f),new Vector2(96f,96f),false,false,new Vector2(.5f,1f));
            entry.play=Button(item,"Main","Mainkan",new Vector2(.5f,0f),new Vector2(0f,28f),new Vector2(360f,72f),true).Item1;
            controller.packages[i]=entry;
        }

        var card=BuildCard(canvas,null);
        controller.collectionPanel=BuildCollection(canvas,card,null);
        controller.settingsPanel=BuildSettings(canvas);
        card.overlay.transform.SetAsLastSibling();

        // Peringatan keamanan konten.
        var (warning,warningCard)=Overlay(canvas,"Peringatan",new Vector2(680f,460f));
        controller.warning=warning;
        controller.warningCard=warningCard;
        var icon=Rect(warningCard,"Ikon",new Vector2(.5f,1f),new Vector2(0f,-34f),new Vector2(84f,84f),new Vector2(.5f,1f)).gameObject.AddComponent<Image>();
        icon.sprite=LoadSprite("logo_atom");
        icon.color=Terra;
        Text(warningCard,"Judul","Sebelum mulai",44f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,1f),new Vector2(0f,-128f),new Vector2(600f,56f),new Vector2(.5f,1f));
        Text(warningCard,"Isi","Semua percobaan di game ini fiktif dan sudah disederhanakan.\nJangan meniru memotong, membakar, atau menyetrum benda di rumah.",25f,Muted,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,1f),new Vector2(0f,-196f),new Vector2(600f,120f),new Vector2(.5f,1f));
        controller.warningOk=Button(warningCard,"Mengerti","Saya mengerti",new Vector2(.5f,0f),new Vector2(0f,36f),new Vector2(320f,72f),true).Item1;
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
        var card=Card(dim,"Kartu",new Vector2(.5f,.5f),Vector2.zero,size,new Vector2(.5f,.5f));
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
        image.color=primary ? Terra : Panel;
        if (!primary)
        {
            var outline=rect.gameObject.AddComponent<Outline>();
            outline.effectColor=LineColor;
            outline.effectDistance=new Vector2(2f,-2f);
        }
        else
        {
            var shadow=rect.gameObject.AddComponent<Shadow>();
            shadow.effectColor=new Color(.55f,.32f,.22f,.5f);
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
