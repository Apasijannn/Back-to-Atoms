using System;
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public static class UraiSceneFactory
{
    const string P="Assets/";
    static readonly Color Ink=Hex("#2F3A40"), Paper=Hex("#F4F6F5"), Hint=Hex("#6FA8DC");
    static readonly Color Surface=Hex("#FFFFFF"), Line=Hex("#C7D8D3"), Mint=Hex("#CFE8DF");
    static readonly string[] ToolNames={"Pisau","Blender","Blowtorch","Baterai"};
    static readonly string[] ToolIds={"knife","blender","torch","battery"};
    static ItemVisualLibrary visuals;
    static TMP_FontAsset defaultFont;

    public static void BuildAssets()
    {
        AssetDatabase.Refresh();
        defaultFont=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>("Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset");
        if (!defaultFont) throw new Exception("Font bawaan TextMeshPro tidak ditemukan");
        var json=AssetDatabase.LoadAssetAtPath<TextAsset>(P+"Data/level1.json");
        if (!json) throw new Exception("Assets/Data/level1.json tidak ditemukan");
        var level=GameData.LoadLevel(json);
        var path=P+"Data/ItemVisualLibrary.asset";
        visuals=AssetDatabase.LoadAssetAtPath<ItemVisualLibrary>(path);
        if (!visuals) { visuals=ScriptableObject.CreateInstance<ItemVisualLibrary>(); AssetDatabase.CreateAsset(visuals,path); }
        var existing=new Dictionary<string,ItemView>();
        if (visuals.items!=null)
            foreach(var entry in visuals.items)
                if(!string.IsNullOrEmpty(entry.id) && entry.prefab) existing[entry.id]=entry.prefab;
        var entries=new List<ItemVisualLibrary.Entry>();
        foreach (var item in level.items)
        {
            string prefabPath=P+"Prefabs/"+item.id+".prefab";
            var prefab=CreateItemPrefab(item,prefabPath);
            var placeholder=prefab.GetComponent<ItemView>();
            entries.Add(new ItemVisualLibrary.Entry { id=item.id, prefab=existing.TryGetValue(item.id,out var custom) && custom!=placeholder ? custom : placeholder });
        }
        visuals.items=entries.ToArray();
        var oldFallbacks=new Dictionary<string,ItemView>();
        if(visuals.fallbacks!=null)
            foreach(var fallback in visuals.fallbacks)
                if(!string.IsNullOrEmpty(fallback.category) && fallback.prefab) oldFallbacks[fallback.category]=fallback.prefab;
        var fallbacks=new List<ItemVisualLibrary.CategoryFallback>();
        foreach (var category in new[]{"food","hard","liquid","gas","metal","trash","effect"})
        {
            string prefabPath=P+"Prefabs/fallback_"+category+".prefab";
            var prefab=CreateItemPrefab(new ItemDef { id="fallback_"+category,name="Barang",category=category },prefabPath);
            var placeholder=prefab.GetComponent<ItemView>();
            fallbacks.Add(new ItemVisualLibrary.CategoryFallback { category=category,prefab=oldFallbacks.TryGetValue(category,out var custom) && custom!=placeholder ? custom : placeholder });
        }
        visuals.fallbacks=fallbacks.ToArray();
        EditorUtility.SetDirty(visuals);
        var box=new GameObject("Box");
        var boxBody=GameObject.CreatePrimitive(PrimitiveType.Cube);
        boxBody.name="Bentuk"; boxBody.transform.SetParent(box.transform,false);
        boxBody.transform.localScale=new Vector3(1.65f,.7f,1.25f);
        boxBody.GetComponent<Renderer>().sharedMaterial=Material("box",Hex("#C8A27A"));
        NewWorldText(box.transform,"BOX",new Vector3(0,.58f,0));
        PrefabUtility.SaveAsPrefabAsset(box,P+"Prefabs/box.prefab");
        UnityEngine.Object.DestroyImmediate(box);
        AssetDatabase.SaveAssets();
    }

    static GameObject CreateItemPrefab(ItemDef item,string path)
    {
        var root=new GameObject(item.id);
        var view=root.AddComponent<ItemView>();
        var shape=Shape(item);
        var body=GameObject.CreatePrimitive(shape);
        body.name="Bentuk"; body.transform.SetParent(root.transform,false);
        body.transform.localScale=Scale(item);
        if (item.id=="pisang") body.transform.localRotation=Quaternion.Euler(0,0,90);
        var color=ItemColor(item);
        body.GetComponent<Renderer>().sharedMaterial=Material(item.id,color);
        view.body=body.GetComponent<Renderer>();
        view.label=NewWorldText(root.transform,item.name,new Vector3(0,1.0f,0));
        var result=PrefabUtility.SaveAsPrefabAsset(root,path);
        UnityEngine.Object.DestroyImmediate(root);
        return result;
    }

    static PrimitiveType Shape(ItemDef item)
    {
        if (item.category=="liquid") return PrimitiveType.Cylinder;
        if (item.category=="gas" || item.category=="effect" || item.category=="trash" || item.id.Contains("serbuk") || item.id.Contains("arang_gula")) return PrimitiveType.Sphere;
        if (item.id.Contains("kulit") || item.id.Contains("potongan") || item.id=="irisan_logam" || item.id=="daun") return PrimitiveType.Cube;
        if (item.category=="food") return PrimitiveType.Capsule;
        return PrimitiveType.Cube;
    }
    static Vector3 Scale(ItemDef item)
    {
        if (item.category=="gas") return new Vector3(1.05f,1.05f,1.05f);
        if (item.category=="effect") return new Vector3(1.0f,1.0f,1.0f);
        if (item.category=="trash" || item.id.Contains("serbuk")) return new Vector3(1.15f,.25f,1.15f);
        if (item.category=="liquid") return item.id=="garam_leleh" ? new Vector3(.9f,.09f,.9f) : new Vector3(.72f,.58f,.72f);
        if (item.id.Contains("kulit") || item.id.Contains("potongan") || item.id=="irisan_logam") return new Vector3(1.15f,.22f,.7f);
        if (item.category=="food") return new Vector3(.52f,.72f,.52f);
        return new Vector3(.9f,.7f,.9f);
    }
    static Color ItemColor(ItemDef item)
    {
        if (item.category=="trash") { var c=Hex("#8C7B6B"); c.a=.6f; return c; }
        if (item.id.Contains("arang") || item.id=="serbuk_arang") return Hex("#303638");
        if (item.id.Contains("pisang")) return item.id=="daging_pisang" ? Hex("#F2E9C5") : Hex("#E8D555");
        if (item.id.Contains("hijau") || item.id.Contains("daun")) return Hex("#A6D5A4");
        if (item.id.Contains("nyala") || item.id=="api_menyala_lagi") return Hex("#FFB554");
        if (item.category=="liquid" || item.category=="gas") { var c=Hex("#A9DDEA"); if(item.category=="gas") c.a=.4f; return c; }
        if (item.category=="metal") return Hex("#BAC3C8");
        if (item.id=="garam" || item.id=="gula") return Color.white;
        if (item.id=="lemon") return Hex("#EEDB70");
        return Hex("#D7C5A4");
    }

    static Material Material(string id,Color color)
    {
        string path=P+"Materials/"+id+".mat";
        var mat=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (!mat)
        {
            mat=new Material(Shader.Find("Universal Render Pipeline/Lit"));
            AssetDatabase.CreateAsset(mat,path);
        }
        mat.SetColor("_BaseColor",color);
        if (color.a<1) { mat.SetFloat("_Surface",1); mat.renderQueue=3000; }
        EditorUtility.SetDirty(mat);
        return mat;
    }
    static TextMeshPro NewWorldText(Transform parent,string value,Vector3 position)
    {
        var go=new GameObject("Nama",typeof(TextMeshPro)); go.transform.SetParent(parent,false);
        go.transform.localPosition=position;
        go.transform.localRotation=Quaternion.Euler(38,0,0);
        go.transform.localScale=Vector3.one*.34f;
        var tmp=go.GetComponent<TextMeshPro>(); tmp.text=value; tmp.fontSize=4.2f;
        tmp.font=defaultFont;
        tmp.fontStyle=FontStyles.Bold;
        tmp.alignment=TextAlignmentOptions.Center; tmp.color=Ink;
        tmp.rectTransform.sizeDelta=new Vector2(6,2);
        return tmp;
    }

    static Camera World()
    {
        var cameraObject=new GameObject("Kamera",typeof(Camera),typeof(AudioListener));
        cameraObject.tag="MainCamera";
        var camera=cameraObject.GetComponent<Camera>(); camera.orthographic=true; camera.orthographicSize=5.1f;
        camera.clearFlags=CameraClearFlags.SolidColor; camera.backgroundColor=Paper;
        camera.transform.position=new Vector3(0,10,-12.8f);
        camera.transform.rotation=Quaternion.Euler(38,0,0);
        var lightObject=new GameObject("Cahaya",typeof(Light));
        var light=lightObject.GetComponent<Light>(); light.type=LightType.Directional; light.intensity=1.3f; light.shadows=LightShadows.Soft;
        lightObject.transform.rotation=Quaternion.Euler(50,-30,0);
        var table=GameObject.CreatePrimitive(PrimitiveType.Plane); table.name="Meja";
        table.transform.localScale=new Vector3(1.7f,1,1.3f);
        table.GetComponent<Renderer>().sharedMaterial=Material("meja",Hex("#E8DCC8"));
        var mat=GameObject.CreatePrimitive(PrimitiveType.Plane); mat.name="Cutting mat";
        mat.transform.position=new Vector3(0,.015f,0); mat.transform.localScale=new Vector3(1.1f,1,.85f);
        mat.GetComponent<Renderer>().sharedMaterial=Material("cutting_mat",Hex("#CFE8DF"));
        return camera;
    }

    static Canvas Canvas()
    {
        var go=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        var canvas=go.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=go.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920,1080); scaler.matchWidthOrHeight=.5f;
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));
        return canvas;
    }
    static RectTransform Rect(Transform parent,string name,Vector2 position,Vector2 size)
    {
        var go=new GameObject(name,typeof(RectTransform)); go.transform.SetParent(parent,false);
        var rt=go.GetComponent<RectTransform>(); rt.anchorMin=rt.anchorMax=new Vector2(.5f,.5f);
        rt.anchoredPosition=position; rt.sizeDelta=size; return rt;
    }
    static Image Panel(Transform parent,string name,Vector2 pos,Vector2 size,Color color)
    {
        var rt=Rect(parent,name,pos,size); var image=rt.gameObject.AddComponent<Image>(); image.color=color; image.raycastTarget=false; return image;
    }
    static TextMeshProUGUI Text(Transform parent,string name,string value,Vector2 pos,Vector2 size,int fontSize=30)
    {
        var rt=Rect(parent,name,pos,size); var tmp=rt.gameObject.AddComponent<TextMeshProUGUI>();
        tmp.font=defaultFont;
        tmp.text=value; tmp.fontSize=fontSize; tmp.color=Ink; tmp.alignment=TextAlignmentOptions.Center;
        tmp.raycastTarget=false; tmp.textWrappingMode=TextWrappingModes.Normal; return tmp;
    }
    static Button Button(Transform parent,string name,string caption,Vector2 pos,Vector2 size)
    {
        var image=Panel(parent,name,pos,size,Surface); image.raycastTarget=true;
        var button=image.gameObject.AddComponent<Button>();
        var colors=button.colors; colors.normalColor=Color.white; colors.highlightedColor=Hex("#EDF8F5");
        colors.pressedColor=Hex("#D9EBE5"); colors.disabledColor=Hex("#D8DFDD"); button.colors=colors;
        var label=Text(image.transform,"Teks",caption,Vector2.zero,size-Vector2.one*12,26);
        label.fontStyle=FontStyles.Bold;
        Border(image);
        return button;
    }
    static void Border(Image image)
    {
        var outline=image.gameObject.AddComponent<Outline>();
        outline.effectColor=Line; outline.effectDistance=new Vector2(1,-1);
    }
    static void Pin(RectTransform rt,Vector2 anchor,Vector2 pivot,Vector2 offset)
    {
        rt.anchorMin=rt.anchorMax=anchor; rt.pivot=pivot; rt.anchoredPosition=offset;
    }
    static Slider MakeSlider(Transform parent,string name,Vector2 pos)
    {
        var rt=Rect(parent,name,pos,new Vector2(250,35));
        var bg=Panel(rt,"Latar",Vector2.zero,new Vector2(250,12),Hint);
        var fill=Panel(bg.transform,"Isi",Vector2.zero,new Vector2(240,12),Hex("#5FBF8A"));
        var handle=Panel(rt,"Pegangan",Vector2.zero,new Vector2(25,35),Ink);
        var slider=rt.gameObject.AddComponent<Slider>(); slider.fillRect=fill.rectTransform; slider.handleRect=handle.rectTransform;
        slider.targetGraphic=handle; slider.direction=Slider.Direction.LeftToRight; return slider;
    }

    public static void BuildMainMenu()
    {
        World(); var canvas=Canvas();
        var menu=new GameObject("Menu",typeof(MainMenuController)).GetComponent<MainMenuController>();
        var menuSurface=Panel(canvas.transform,"Panel menu",Vector2.zero,new Vector2(740,820),Paper);
        Border(menuSurface);
        var masthead=Panel(menuSurface.transform,"Kepala",new Vector2(0,279),new Vector2(700,230),Mint);
        var title=Text(masthead.transform,"Judul","URAI",new Vector2(0,42),new Vector2(640,115),96);
        title.fontStyle=FontStyles.Bold;
        Text(masthead.transform,"Deskripsi","Urai benda sehari-hari. Temukan unsur di dalamnya.",new Vector2(0,-57),new Vector2(640,65),24);
        string[] names={"Main","Pilih level","Koleksi","Pengaturan","Kredit","Keluar"};
        for(int i=0;i<names.Length;i++)
        {
            var b=Button(menuSurface.transform,names[i],names[i],new Vector2(0,118-i*83),new Vector2(520,65));
            if(i==0) b.image.color=Hex("#B7DFC9");
            if(i==0) UnityEventTools.AddPersistentListener(b.onClick,menu.Play);
            if(i==1) UnityEventTools.AddPersistentListener(b.onClick,menu.SelectLevel);
            if(i==2) UnityEventTools.AddPersistentListener(b.onClick,menu.Collection);
            if(i==3) UnityEventTools.AddPersistentListener(b.onClick,menu.Settings);
            if(i==4) UnityEventTools.AddPersistentListener(b.onClick,menu.Credits);
            if(i==5) { UnityEventTools.AddPersistentListener(b.onClick,menu.Exit); menu.exitButton=b.gameObject; }
        }
        menu.collectionPanel=SimplePopup(canvas.transform,"Koleksi","18 unsur menunggu ditemukan.");
        menu.collectionPanel.AddComponent<CollectionPanel>().content=menu.collectionPanel.transform.Find("Isi").GetComponent<TMP_Text>();
        menu.settingsPanel=SettingsPopup(canvas.transform,menu.SetMusic,menu.SetSfx,menu.SetFullscreen,out var music,out var sfx);
        menu.musicSlider=music; menu.sfxSlider=sfx;
        menu.creditsPanel=SimplePopup(canvas.transform,"Kredit","Tim Urai\nAset final dan kredit sumber akan dilengkapi tim.");
    }

    public static void BuildLevelSelect()
    {
        World(); var canvas=Canvas();
        var menu=new GameObject("Pilih Level",typeof(LevelSelectController)).GetComponent<LevelSelectController>();
        var heading=Panel(canvas.transform,"Kepala pilih level",new Vector2(0,350),new Vector2(1160,150),Paper);
        Border(heading);
        var title=Text(heading.transform,"Judul","PILIH LEVEL",new Vector2(0,21),new Vector2(1000,84),59);
        title.fontStyle=FontStyles.Bold;
        Text(heading.transform,"Deskripsi","Temukan unsur dari benda di setiap tempat.",new Vector2(0,-42),new Vector2(1000,43),24);
        menu.levelButtons=new Button[4]; menu.levelLabels=new TMP_Text[4];
        for(int i=0;i<4;i++)
        {
            var b=Button(canvas.transform,"Level "+(i+1),"",new Vector2(-555+i*370,-25),new Vector2(320,380));
            b.image.color=i==0 ? Mint : Paper;
            menu.levelButtons[i]=b; menu.levelLabels[i]=b.GetComponentInChildren<TMP_Text>();
            menu.levelLabels[i].fontSize=33;
            if(i==0) UnityEventTools.AddPersistentListener(b.onClick,menu.PlayLevel1);
        }
        var back=Button(canvas.transform,"Kembali","Menu utama",new Vector2(0,-350),new Vector2(300,65));
        UnityEventTools.AddPersistentListener(back.onClick,menu.MainMenu);
    }

    public static void BuildGameplay()
    {
        var camera=World(); var canvas=Canvas();
        var root=new GameObject("Sistem");
        var flow=root.AddComponent<LevelFlow>();
        var table=root.AddComponent<TableManager>(); table.visuals=visuals; table.itemsRoot=new GameObject("Barang di meja").transform;
        var resolver=root.AddComponent<InteractionResolver>(); resolver.table=table;
        var boxes=root.AddComponent<BoxSpawner>(); boxes.table=table;
        boxes.boxPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(P+"Prefabs/box.prefab");
        var drag=root.AddComponent<DragController>(); drag.gameCamera=camera; drag.resolver=resolver;
        var tools=root.AddComponent<ToolBar>(); tools.drag=drag; drag.tools=tools;
        var hints=root.AddComponent<HintSystem>(); hints.table=table; hints.tools=tools;
        var hud=root.AddComponent<HUDController>();
        var cards=root.AddComponent<ElementCardPopup>();
        var audio=root.AddComponent<AudioManager>(); audio.sfxSource=root.AddComponent<AudioSource>();
        flow.audioManager=audio;
        flow.level1Json=AssetDatabase.LoadAssetAtPath<TextAsset>(P+"Data/level1.json");
        flow.trashJson=AssetDatabase.LoadAssetAtPath<TextAsset>(P+"Data/trash_rules.json");
        flow.table=table; flow.interactions=resolver; flow.boxes=boxes; flow.hints=hints; flow.hud=hud; flow.cardPopup=cards;

        var header=Panel(canvas.transform,"Panel status",Vector2.zero,new Vector2(1920,150),Paper);
        var headerRect=header.rectTransform;
        headerRect.anchorMin=new Vector2(0,1); headerRect.anchorMax=new Vector2(1,1);
        headerRect.pivot=new Vector2(.5f,1); headerRect.anchoredPosition=Vector2.zero;
        headerRect.sizeDelta=new Vector2(0,150);
        Panel(header.transform,"Garis bawah",new Vector2(0,-74),new Vector2(1920,2),Line);
        var discovery=Panel(header.transform,"Kartu penemuan",new Vector2(-795,0),new Vector2(190,70),Mint);
        Border(discovery);
        hud.discoveryText=Text(discovery.transform,"Penemuan","0 / 18",Vector2.zero,new Vector2(175,60),30);
        hud.discoveryText.fontStyle=FontStyles.Bold;
        hud.titleText=Text(header.transform,"Level","Dapur pagi",new Vector2(0,29),new Vector2(700,54),35);
        hud.titleText.fontStyle=FontStyles.Bold;
        hud.slots=new TMP_Text[5]; hud.slotBackgrounds=new Image[5];
        for(int i=0;i<5;i++)
        {
            var slot=Panel(header.transform,"Unsur "+i,new Vector2(-264+i*132,-37),new Vector2(118,67),Surface);
            Border(slot); hud.slotBackgrounds[i]=slot;
            hud.slots[i]=Text(slot.transform,"Simbol","?",Vector2.zero,new Vector2(108,61),27);
        }
        var help=Button(header.transform,"Bantuan","?",new Vector2(608,0),new Vector2(76,60));
        UnityEventTools.AddPersistentListener(help.onClick,hints.ShowHint);
        var collect=Button(header.transform,"Koleksi","18",new Vector2(704,0),new Vector2(76,60));
        UnityEventTools.AddPersistentListener(collect.onClick,hud.ToggleCollection);
        var pause=Button(header.transform,"Menu","Menu",new Vector2(824,0),new Vector2(118,60));
        UnityEventTools.AddPersistentListener(pause.onClick,hud.TogglePause);

        var boxLabel=Panel(canvas.transform,"Label bahan",Vector2.zero,new Vector2(220,48),Paper);
        Pin(boxLabel.rectTransform,new Vector2(0,1),new Vector2(0,1),new Vector2(24,-175));
        Border(boxLabel);
        var boxText=Text(boxLabel.transform,"Teks","BAHAN AWAL",Vector2.zero,new Vector2(202,42),22);
        boxText.fontStyle=FontStyles.Bold;

        var collection=Panel(canvas.transform,"Koleksi mini",Vector2.zero,new Vector2(356,238),Surface);
        Pin(collection.rectTransform,new Vector2(1,0),new Vector2(1,0),new Vector2(-24,144));
        Border(collection);
        hud.collectionText=Text(collection.transform,"Judul","",new Vector2(0,92),new Vector2(320,42),22);
        hud.collectionText.fontStyle=FontStyles.Bold;
        hud.collectionSlots=new TMP_Text[18]; hud.collectionBackgrounds=new Image[18];
        for(int i=0;i<18;i++)
        {
            float x; float y;
            if(i==0) { x=-142; y=46; }
            else if(i==1) { x=142; y=46; }
            else { int row=(i-2)/8; int column=(i-2)%8; x=-142+column*40.5f; y=0-row*43; }
            var cell=Panel(collection.transform,"Kotak unsur "+i,new Vector2(x,y),new Vector2(36,36),Paper);
            hud.collectionBackgrounds[i]=cell;
            hud.collectionSlots[i]=Text(cell.transform,"Simbol","",Vector2.zero,new Vector2(34,32),18);
            hud.collectionSlots[i].fontStyle=FontStyles.Bold;
        }

        var note=Panel(canvas.transform,"Sticky note",Vector2.zero,new Vector2(430,166),Paper);
        Pin(note.rectTransform,new Vector2(0,0),new Vector2(0,0),new Vector2(24,144));
        Border(note);
        var hintTitle=Text(note.transform,"Judul","PETUNJUK",new Vector2(0,57),new Vector2(392,36),21);
        hintTitle.fontStyle=FontStyles.Bold;
        hints.notePanel=note.gameObject;
        hints.noteText=Text(note.transform,"Hint","",new Vector2(0,-14),new Vector2(392,103),24);
        note.gameObject.SetActive(false);

        var dock=Panel(canvas.transform,"Rak alat",Vector2.zero,new Vector2(1000,118),Paper);
        Pin(dock.rectTransform,new Vector2(.5f,0),new Vector2(.5f,0),new Vector2(0,14));
        Border(dock);
        var dockTitle=Text(dock.transform,"Petunjuk alat","SERET ALAT KE BARANG  ·  ATAU TEKAN 1–4 LALU KLIK",new Vector2(0,43),new Vector2(930,28),18);
        dockTitle.fontStyle=FontStyles.Bold;
        tools.buttons=new Button[4];
        tools.baseColors=new[]{Hex("#E6E6E6"),Hex("#DAD0F4"),Hex("#BDEBFA"),Hex("#CDEEF5")};
        for(int i=0;i<4;i++)
        {
            var button=Button(dock.transform,"Alat "+ToolNames[i],(i+1)+"  "+ToolNames[i],new Vector2(-360+i*240,-10),new Vector2(220,66));
            button.image.color=tools.baseColors[i];
            var toolButton=button.gameObject.AddComponent<ToolButton>(); toolButton.toolId=ToolIds[i]; toolButton.bar=tools;
            UnityEventTools.AddPersistentListener(button.onClick,toolButton.Select);
            tools.buttons[i]=button;
        }

        var card=Panel(canvas.transform,"Kartu unsur",Vector2.zero,new Vector2(600,440),Paper);
        card.raycastTarget=true; Border(card);
        cards.panel=card.gameObject;
        cards.numberText=Text(card.transform,"Nomor","",new Vector2(-235,160),new Vector2(100,60),30);
        cards.symbolText=Text(card.transform,"Simbol","",new Vector2(0,55),new Vector2(350,150),100);
        cards.nameText=Text(card.transform,"Nama","",new Vector2(0,-45),new Vector2(500,70),40);
        cards.factText=Text(card.transform,"Fakta","",new Vector2(0,-125),new Vector2(540,110),24);
        var close=Button(card.transform,"Tutup","Tutup",new Vector2(0,-190),new Vector2(150,50));
        UnityEventTools.AddPersistentListener(close.onClick,cards.Close);
        card.gameObject.SetActive(false);

        var complete=Panel(canvas.transform,"Level selesai",Vector2.zero,new Vector2(720,460),Paper);
        complete.raycastTarget=true; Border(complete);
        flow.completePanel=complete.gameObject;
        flow.completeText=Text(complete.transform,"Hasil","",new Vector2(0,110),new Vector2(650,150),42);
        var next=Button(complete.transform,"Level berikutnya","Level berikutnya",new Vector2(0,-65),new Vector2(320,65));
        UnityEventTools.AddPersistentListener(next.onClick,flow.NextLevel);
        var home=Button(complete.transform,"Menu utama","Menu utama",new Vector2(0,-150),new Vector2(320,65));
        UnityEventTools.AddPersistentListener(home.onClick,flow.MainMenu);
        complete.gameObject.SetActive(false);

        var pausePanel=Panel(canvas.transform,"Menu jeda",Vector2.zero,new Vector2(550,440),Paper);
        pausePanel.raycastTarget=true; Border(pausePanel);
        hud.pausePanel=pausePanel.gameObject;
        Text(pausePanel.transform,"Judul","MENU JEDA",new Vector2(0,145),new Vector2(450,70),40);
        var resume=Button(pausePanel.transform,"Lanjut","Lanjut",new Vector2(0,50),new Vector2(320,60));
        UnityEventTools.AddPersistentListener(resume.onClick,hud.TogglePause);
        var settings=Button(pausePanel.transform,"Pengaturan","Pengaturan",new Vector2(0,-30),new Vector2(320,60));
        UnityEventTools.AddPersistentListener(settings.onClick,hud.ToggleSettings);
        var main=Button(pausePanel.transform,"Menu utama","Menu utama",new Vector2(0,-110),new Vector2(320,60));
        UnityEventTools.AddPersistentListener(main.onClick,hud.MainMenu);
        pausePanel.gameObject.SetActive(false);
        hud.collectionPanel=SimplePopup(canvas.transform,"Koleksi","Koleksi unsur: lihat tabel periodik mini di kanan bawah.");
        hud.collectionPanel.AddComponent<CollectionPanel>().content=hud.collectionPanel.transform.Find("Isi").GetComponent<TMP_Text>();
        hud.settingsPanel=SettingsPopup(canvas.transform,hud.SetMusic,hud.SetSfx,hud.SetFullscreen,out var m,out var s);
        hud.musicSlider=m; hud.sfxSlider=s;
    }

    static GameObject SimplePopup(Transform canvas,string title,string content)
    {
        var panel=Panel(canvas,title,Vector2.zero,new Vector2(650,420),Paper);
        panel.raycastTarget=true; Border(panel);
        Panel(panel.transform,"Kepala",new Vector2(0,130),new Vector2(620,90),Mint);
        Text(panel.transform,"Judul",title,new Vector2(0,130),new Vector2(550,70),45);
        Text(panel.transform,"Isi",content,new Vector2(0,0),new Vector2(570,180),27);
        var close=Button(panel.transform,"Tutup","Tutup",new Vector2(0,-155),new Vector2(180,55));
        var controls=panel.gameObject.AddComponent<PopupControls>();
        UnityEventTools.AddPersistentListener(close.onClick,controls.Close);
        panel.gameObject.SetActive(false); return panel.gameObject;
    }
    static GameObject SettingsPopup(Transform canvas,UnityEngine.Events.UnityAction<float> music,UnityEngine.Events.UnityAction<float> sfx,UnityEngine.Events.UnityAction<bool> fullscreen,out Slider musicSlider,out Slider sfxSlider)
    {
        var panel=Panel(canvas,"Pengaturan",Vector2.zero,new Vector2(650,500),Paper);
        panel.raycastTarget=true; Border(panel);
        Panel(panel.transform,"Kepala",new Vector2(0,190),new Vector2(620,90),Mint);
        Text(panel.transform,"Judul","PENGATURAN",new Vector2(0,190),new Vector2(560,70),44);
        Text(panel.transform,"Musik","Volume musik",new Vector2(-150,95),new Vector2(260,50));
        musicSlider=MakeSlider(panel.transform,"Volume musik",new Vector2(110,95));
        UnityEventTools.AddPersistentListener(musicSlider.onValueChanged,music);
        Text(panel.transform,"SFX","Volume SFX",new Vector2(-150,25),new Vector2(260,50));
        sfxSlider=MakeSlider(panel.transform,"Volume SFX",new Vector2(110,25));
        UnityEventTools.AddPersistentListener(sfxSlider.onValueChanged,sfx);
        var full=Button(panel.transform,"Layar penuh","Layar penuh",new Vector2(0,-70),new Vector2(280,60));
        var controls=panel.gameObject.AddComponent<PopupControls>();
        UnityEventTools.AddPersistentListener(full.onClick,controls.ToggleFullscreen);
        var close=Button(panel.transform,"Tutup","Tutup",new Vector2(0,-175),new Vector2(180,55));
        UnityEventTools.AddPersistentListener(close.onClick,controls.Close);
        panel.gameObject.SetActive(false); return panel.gameObject;
    }
    static Color Hex(string hex) { ColorUtility.TryParseHtmlString(hex,out var color); return color; }
}

