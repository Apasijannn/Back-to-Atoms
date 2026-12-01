using System;
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Rendering;
using UnityEngine.UI;

// Membuat scene untuk mencoba mekanik. Scene dan prefab game utama tidak diubah.
// Pisau, blowtorch, abu, barang tes, dan hasil blender masih memakai bentuk bawaan Unity.
// Ganti semuanya dengan model buatan tim.
public static class MechanicTestBuilder
{
    const string ModelPath="Assets/Art/Models/box.fbx";
    const string BlenderPath="Assets/Art/Models/blender.fbx";
    const string MaterialFolder="Assets/Art/Materials/";
    const string PrefabFolder="Assets/Prefabs/Test/";
    const string ScenePath="Assets/Scenes/MechanicTest.unity";
    const string FontPath="Assets/TextMesh Pro/Resources/Fonts & Materials/LiberationSans SDF.asset";
    // Sisi terpanjang kardus di meja.
    const float BoxSize=1.4f;
    const float BlenderHeight=2.2f;

    // Bagian dalam gelas pada model blender sekarang: tinggi dasar, lebar dasar, dan titik di atas mata pisau.
    const float GlassFloor=.54f;
    const float GlassWidth=.87f;
    const float AboveBlade=.69f;

    // Jarak tombol masuk dibanding tinggi tombol. Tombol sekarang menonjol sekitar 0,23 dari tingginya.
    const float PressDepth=.19f;

    static readonly Color Ink=Hex("#2F3A40");

    [MenuItem("Tools/Urai/Build Mechanic Test")]
    public static void BuildFromMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        if (File.Exists(ScenePath) && !EditorUtility.DisplayDialog("Buat ulang scene tes?",
            "Scene MechanicTest dan prefab di Prefabs/Test akan ditimpa. Warna materialnya tidak berubah.","Buat ulang","Batal")) return;
        Build();
    }

    public static void Build()
    {
        Directory.CreateDirectory(MaterialFolder);
        Directory.CreateDirectory(PrefabFolder);
        AssetDatabase.Refresh();

        var scene=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene,NewSceneMode.Single);
        var effect=EffectMaterial();
        var smoke=SavePrefab(Smoke(effect),"asap").GetComponent<ParticleSystem>();
        var ash=SavePrefab(Ash(),"abu").GetComponent<TableItem>();
        var box=SavePrefab(Box(ash,smoke),"kardus").GetComponent<TableItem>();
        var knife=SavePrefab(Knife(),"pisau").GetComponent<TableTool>();
        var torch=SavePrefab(Torch(effect),"blowtorch").GetComponent<TableTool>();
        var banana=SavePrefab(Banana(),"pisang").GetComponent<TableItem>();
        var emerald=SavePrefab(Emerald(),"zamrud").GetComponent<TableItem>();
        var can=SavePrefab(CanPiece(),"potongan_kaleng").GetComponent<TableItem>();
        var slurry=SavePrefab(Slurry(),"bubur").GetComponent<BlendResult>();
        var powder=SavePrefab(Powder(),"serbuk").GetComponent<BlendResult>();
        var fragments=SavePrefab(Fragments(),"fragmen").GetComponent<BlendResult>();
        var blender=SavePrefab(Blender(effect,slurry,powder,fragments),"blender").GetComponent<BlenderMachine>();
        BuildScene(effect,new[] { banana,emerald,can,box },knife,torch,blender);
        EditorSceneManager.SaveScene(scene,ScenePath);
        AssetDatabase.SaveAssets();
    }

    static void BuildScene(Material effect,TableItem[] items,TableTool knife,TableTool torch,BlenderMachine blender)
    {
        // Posisi kamera dan meja mengikuti scene Gameplay. Cahayanya dibuat netral supaya warnanya tidak kebiruan.
        RenderSettings.ambientMode=AmbientMode.Flat;
        RenderSettings.ambientLight=new Color(.5f,.49f,.48f);
        RenderSettings.defaultReflectionMode=DefaultReflectionMode.Custom;
        var camera=new GameObject("Kamera",typeof(Camera),typeof(AudioListener)).GetComponent<Camera>();
        camera.tag="MainCamera";
        camera.orthographic=true;
        camera.orthographicSize=5.1f;
        camera.clearFlags=CameraClearFlags.SolidColor;
        camera.backgroundColor=Hex("#F4F6F5");
        camera.transform.SetPositionAndRotation(new Vector3(0f,10f,-12.8f),Quaternion.Euler(38f,0f,0f));
        var light=new GameObject("Cahaya",typeof(Light)).GetComponent<Light>();
        light.type=LightType.Directional;
        light.intensity=1.1f;
        light.shadows=LightShadows.Soft;
        light.shadowStrength=.55f;
        light.transform.rotation=Quaternion.Euler(50f,-30f,0f);
        Surface("Meja",Vector3.zero,new Vector3(1.7f,1f,1.3f),"meja");
        Surface("Alas",new Vector3(0f,.015f,0f),new Vector3(1.1f,1f,.85f),"cutting_mat");

        var slash=new GameObject("Garis pisau",typeof(LineRenderer),typeof(SlashLine));
        var line=slash.GetComponent<LineRenderer>();
        line.sharedMaterial=effect;
        line.startColor=line.endColor=Color.white;
        line.numCapVertices=4;
        line.numCornerVertices=4;
        line.shadowCastingMode=ShadowCastingMode.Off;
        line.receiveShadows=false;
        line.enabled=false;

        var canvasObject=new GameObject("Canvas",typeof(RectTransform),typeof(Canvas),typeof(CanvasScaler),typeof(GraphicRaycaster));
        canvasObject.GetComponent<Canvas>().renderMode=RenderMode.ScreenSpaceOverlay;
        var scaler=canvasObject.GetComponent<CanvasScaler>();
        scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution=new Vector2(1920f,1080f);
        scaler.matchWidthOrHeight=.5f;
        new GameObject("EventSystem",typeof(EventSystem),typeof(StandaloneInputModule));

        var controller=new GameObject("Mekanik",typeof(ToolController)).GetComponent<ToolController>();
        controller.gameCamera=camera;
        controller.slash=slash.GetComponent<SlashLine>();
        controller.knifePrefab=knife;
        controller.torchPrefab=torch;
        controller.blenderPrefab=blender;
        controller.itemsRoot=new GameObject("Barang").transform;
        controller.startingItems=items;
        controller.status=Label(canvasObject.transform,"Petunjuk",new Vector2(.5f,1f),new Vector2(0f,-70f),new Vector2(1200f,60f),34);
        controller.knifeButton=Button(canvasObject.transform,"Pisau",-390f);
        controller.torchButton=Button(canvasObject.transform,"Blowtorch",-130f);
        controller.blenderButton=Button(canvasObject.transform,"Blender",130f);
        controller.resetButton=Button(canvasObject.transform,"Ulangi",390f);
    }

    static GameObject Box(TableItem ash,ParticleSystem smoke)
    {
        var importer=AssetImporter.GetAtPath(ModelPath) as ModelImporter;
        if (!importer) throw new Exception(ModelPath+" tidak ditemukan");
        if (importer.importCameras || importer.importLights || !importer.isReadable)
        {
            // Kamera dan lampu Blender tidak dipakai. Read/Write dibutuhkan untuk membelah mesh.
            importer.importCameras=false;
            importer.importLights=false;
            importer.isReadable=true;
            importer.SaveAndReimport();
        }

        var root=new GameObject("kardus");
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(ModelPath));
        model.transform.SetParent(root.transform,false);
        var material=ToonMaterial("kardus","#C8A27A");
        var renderers=model.GetComponentsInChildren<MeshRenderer>();
        foreach (var part in renderers)
        {
            var slots=part.sharedMaterials;
            // Material toon yang sudah dipasang lewat FBX tidak diganti.
            for (int i=0;i<slots.Length;i++)
                if (!slots[i] || slots[i].shader!=material.shader) slots[i]=material;
            part.sharedMaterials=slots;
        }

        // Ukuran dan posisi model disesuaikan supaya pivot prefab ada di tengah bawah.
        var bounds=BoundsOf(renderers);
        model.transform.localScale*=BoxSize/Mathf.Max(bounds.size.x,bounds.size.z);
        bounds=BoundsOf(renderers);
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);

        root.AddComponent<BoxOpener>();
        root.AddComponent<TableItem>();
        root.AddComponent<Cuttable>();
        var burnable=root.AddComponent<Burnable>();
        burnable.ashPrefab=ash;
        burnable.smokePrefab=smoke;
        // Kardus utuh tidak muat, tetapi potongannya bisa diblender.
        Blend(root,Blendable.Result.Fragments,material).tooBig=true;
        return root;
    }

    static GameObject Blender(Material effect,BlendResult slurry,BlendResult powder,BlendResult fragments)
    {
        var importer=AssetImporter.GetAtPath(BlenderPath) as ModelImporter;
        if (!importer) throw new Exception(BlenderPath+" tidak ditemukan");
        importer.importCameras=false;
        importer.importLights=false;
        // Nama di kiri adalah nama slot material di file Blender.
        var buttonMaterial=ToonMaterial("blender_button","#FAFCFF");
        Remap(importer,"base",ToonMaterial("blender_base","#E7E7E7"));
        var accent=AccentMaterial();
        Remap(importer,"accent",accent);
        Remap(importer,"button",buttonMaterial);
        Remap(importer,"glass",GlassMaterial());
        importer.SaveAndReimport();

        var root=new GameObject("blender");
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(BlenderPath));
        model.transform.SetParent(root.transform,false);
        // Di file Blender, tombol ada di sisi kiri. Model diputar supaya tombolnya menghadap pemain.
        model.transform.localRotation=Quaternion.Euler(0f,-90f,0f)*model.transform.localRotation;
        var renderers=model.GetComponentsInChildren<MeshRenderer>();
        model.transform.localScale*=BlenderHeight/BoundsOf(renderers).size.y;

        var machine=root.AddComponent<BlenderMachine>();
        var body=Find(renderers,"base");
        machine.glass=Find(renderers,"glass").transform;
        machine.lid=Find(renderers,"lid").transform;
        var blade=Find(renderers,"blade");
        machine.blade=blade.transform;
        // Mata pisau dan dasar gelas memakai slot accent yang sama, jadi putarannya tidak terlihat.
        // Kalau mata pisau sudah punya slot sendiri di Blender, materialnya tidak diganti.
        var bladeSlots=blade.sharedMaterials;
        for (int i=0;i<bladeSlots.Length;i++)
            if (bladeSlots[i]==accent) bladeSlots[i]=ToonMaterial("blender_blade","#DCE4E6");
        blade.sharedMaterials=bladeSlots;
        var button=Array.Find(renderers,part => Array.IndexOf(part.sharedMaterials,buttonMaterial)>=0);
        if (!button) throw new Exception("Object dengan material 'button' tidak ditemukan di "+BlenderPath);
        machine.button=button.transform;

        // Badan blender ada di tengah prefab. Gagang dan tombol tidak ikut dihitung.
        var center=body.bounds.center;
        model.transform.position-=new Vector3(center.x,BoundsOf(renderers).min.y,center.z);
        machine.pressOffset=PressOffset(button,body);

        foreach (var part in new[] { body,Find(renderers,"glass"),Find(renderers,"lid") }) part.gameObject.AddComponent<BoxCollider>();
        // Tombolnya kecil, jadi area kliknya dibuat lebih besar.
        button.gameObject.AddComponent<BoxCollider>().size*=2f;

        var label=new GameObject("Status",typeof(TextMeshPro)).GetComponent<TextMeshPro>();
        label.transform.SetParent(root.transform,false);
        label.transform.localPosition=new Vector3(0f,.3f,-1.75f);
        label.transform.localRotation=Quaternion.Euler(38f,0f,0f);
        label.rectTransform.sizeDelta=new Vector2(3f,.6f);
        label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        label.fontSize=4f;
        label.fontStyle=FontStyles.Bold;
        label.alignment=TextAlignmentOptions.Center;
        label.color=Ink;
        label.text="MATI";
        machine.status=label;

        var contents=root.AddComponent<BlenderContents>();
        contents.slurryPrefab=slurry;
        contents.powderPrefab=powder;
        contents.fragmentsPrefab=fragments;
        contents.holder=Child(root,"Titik barang",new Vector3(0f,AboveBlade,0f));
        contents.fill=Child(root,"Isi",new Vector3(0f,GlassFloor,0f));
        contents.fill.localScale=new Vector3(GlassWidth,.3f,GlassWidth);
        var fill=Part(contents.fill.gameObject,PrimitiveType.Cube,"Isi gelas",new Vector3(0f,.5f,0f),Vector3.zero,Vector3.one,buttonMaterial);
        UnityEngine.Object.DestroyImmediate(fill.GetComponent<Collider>());
        // Gundukan hanya tampil saat isinya serbuk.
        contents.mound=Part(contents.fill.gameObject,PrimitiveType.Sphere,"Gundukan",new Vector3(0f,1f,0f),Vector3.zero,new Vector3(.9f,1.1f,.9f),buttonMaterial);
        UnityEngine.Object.DestroyImmediate(contents.mound.GetComponent<Collider>());
        contents.chips=Chips(root,effect);

        root.transform.position=new Vector3(-6.6f,0f,0f);
        return root;
    }

    static Transform Child(GameObject root,string name,Vector3 position)
    {
        var child=new GameObject(name).transform;
        child.SetParent(root.transform,false);
        child.localPosition=position;
        return child;
    }

    static ParticleSystem Chips(GameObject root,Material effect)
    {
        var system=Particles("Serpihan",effect);
        system.transform.SetParent(root.transform,false);
        system.transform.localPosition=new Vector3(0f,AboveBlade,0f);
        system.GetComponent<ParticleSystemRenderer>().mesh=Resources.GetBuiltinResource<Mesh>("Cube.fbx");
        var main=system.main;
        main.simulationSpace=ParticleSystemSimulationSpace.Local;
        main.startLifetime=new ParticleSystem.MinMaxCurve(.3f,.5f);
        main.startSpeed=0f;
        main.startSize=new ParticleSystem.MinMaxCurve(.05f,.11f);
        main.startRotation=new ParticleSystem.MinMaxCurve(0f,Mathf.PI*2f);
        main.maxParticles=120;
        var emission=system.emission;
        emission.rateOverTime=0f;
        // Serpihan naik sambil mengelilingi mata pisau, dan radiusnya tetap di dalam gelas.
        var shape=system.shape;
        shape.shapeType=ParticleSystemShapeType.Circle;
        shape.rotation=new Vector3(90f,0f,0f);
        shape.radius=.34f;
        var velocity=system.velocityOverLifetime;
        velocity.enabled=true;
        velocity.space=ParticleSystemSimulationSpace.Local;
        velocity.x=new ParticleSystem.MinMaxCurve(0f,0f);
        velocity.y=new ParticleSystem.MinMaxCurve(.4f,1.8f);
        velocity.z=new ParticleSystem.MinMaxCurve(0f,0f);
        velocity.orbitalX=velocity.orbitalZ=new ParticleSystem.MinMaxCurve(0f,0f);
        velocity.orbitalY=new ParticleSystem.MinMaxCurve(6f,12f);
        return system;
    }

    static void Remap(ModelImporter importer,string slot,Material material)
    {
        // Material yang sudah dipasang sendiri di tab Materials tidak diganti.
        var id=new AssetImporter.SourceAssetIdentifier(typeof(Material),slot);
        if (!importer.GetExternalObjectMap().TryGetValue(id,out var current) || !current) importer.AddRemap(id,material);
    }

    static MeshRenderer Find(MeshRenderer[] renderers,string name)
    {
        var result=Array.Find(renderers,part => part.name==name);
        if (!result) throw new Exception("Object '"+name+"' tidak ditemukan di "+BlenderPath);
        return result;
    }

    // Tombol masuk searah kemiringan sisi depannya. Sebagian kecil tetap menonjol supaya masih terlihat.
    static Vector3 PressOffset(MeshRenderer button,MeshRenderer body)
    {
        var mesh=button.GetComponent<MeshFilter>().sharedMesh;
        var vertices=Array.ConvertAll(mesh.vertices,button.transform.TransformPoint);
        var outward=button.bounds.center-body.bounds.center;
        outward.y=0f;
        outward.Normalize();
        var triangles=mesh.triangles;
        var normal=outward;
        float largest=0f;
        for (int i=0;i<triangles.Length;i+=3)
        {
            var cross=Vector3.Cross(vertices[triangles[i+1]]-vertices[triangles[i]],vertices[triangles[i+2]]-vertices[triangles[i]]);
            if (cross.magnitude<=largest || Vector3.Dot(cross.normalized,outward)<.7f) continue;
            largest=cross.magnitude;
            normal=cross.normalized;
        }
        return -normal*(PressDepth*button.bounds.size.y);
    }

    static Material AccentMaterial()
    {
        // Hitam pekat tidak bisa menampilkan bayangan toon, jadi dipakai warna gelap dari palet.
        // Face luar gagang masih terbalik, jadi sisi dalamnya tidak digelapkan.
        bool isNew=!AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder+"blender_accent.mat");
        var material=ToonMaterial("blender_accent","#2F3A40");
        if (isNew) material.SetFloat("_Inside",0f);
        return material;
    }

    static Material GlassMaterial(string name="blender_glass",string color="#F4FFFF80")
    {
        bool isNew=!AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder+name+".mat");
        var material=ToonMaterial(name,color);
        if (!isNew) return material;
        // Dinding kaca punya lapisan luar dan dalam. Hanya sisi yang menghadap kamera yang digambar.
        material.SetFloat("_Cull",(float)CullMode.Back);
        material.SetFloat("_SrcBlend",(float)BlendMode.SrcAlpha);
        material.SetFloat("_DstBlend",(float)BlendMode.OneMinusSrcAlpha);
        material.SetFloat("_ZWrite",0f);
        material.SetOverrideTag("RenderType","Transparent");
        material.renderQueue=(int)RenderQueue.Transparent;
        material.SetShaderPassEnabled("ShadowCaster",false);
        material.SetShaderPassEnabled("DepthOnly",false);
        material.SetShaderPassEnabled("DepthNormalsOnly",false);
        EditorUtility.SetDirty(material);
        return material;
    }

    static GameObject Ash()
    {
        var root=new GameObject("abu");
        var material=ToonMaterial("abu","#6E6A68");
        Part(root,PrimitiveType.Sphere,"Tumpukan",new Vector3(0f,.02f,0f),Vector3.zero,new Vector3(1.1f,.42f,.95f),material);
        Part(root,PrimitiveType.Sphere,"Tumpukan kecil",new Vector3(.38f,.01f,-.2f),Vector3.zero,new Vector3(.55f,.24f,.5f),material);
        root.AddComponent<TableItem>();
        root.AddComponent<Burnable>().result=Burnable.Result.Glow;
        Blend(root,Blendable.Result.None,material);
        return root;
    }

    static GameObject Banana()
    {
        var root=new GameObject("pisang");
        var material=ToonMaterial("pisang","#F2CF5B");
        Part(root,PrimitiveType.Capsule,"Tengah",new Vector3(0f,.17f,-.08f),new Vector3(0f,0f,90f),new Vector3(.34f,.34f,.34f),material);
        Part(root,PrimitiveType.Capsule,"Kiri",new Vector3(-.34f,.16f,.04f),new Vector3(0f,35f,90f),new Vector3(.29f,.28f,.29f),material);
        Part(root,PrimitiveType.Capsule,"Kanan",new Vector3(.34f,.16f,.04f),new Vector3(0f,-35f,90f),new Vector3(.29f,.28f,.29f),material);
        root.AddComponent<TableItem>();
        Blend(root,Blendable.Result.Slurry,material);
        return root;
    }

    static GameObject Emerald()
    {
        var root=new GameObject("zamrud");
        var material=ToonMaterial("zamrud","#3FA877");
        Part(root,PrimitiveType.Cube,"Besar",new Vector3(-.05f,.2f,0f),new Vector3(0f,20f,0f),new Vector3(.55f,.4f,.45f),material);
        Part(root,PrimitiveType.Cube,"Kecil",new Vector3(.27f,.13f,-.13f),new Vector3(0f,-30f,0f),new Vector3(.3f,.26f,.28f),material);
        root.AddComponent<TableItem>();
        Blend(root,Blendable.Result.Powder,material);
        return root;
    }

    static GameObject CanPiece()
    {
        var root=new GameObject("potongan_kaleng");
        var material=ToonMaterial("kaleng_cat","#D9635B");
        Part(root,PrimitiveType.Cylinder,"Badan",new Vector3(0f,.28f,0f),Vector3.zero,new Vector3(.6f,.28f,.6f),material);
        Part(root,PrimitiveType.Cylinder,"Tepi",new Vector3(0f,.58f,0f),Vector3.zero,new Vector3(.52f,.03f,.52f),ToonMaterial("kaleng_logam","#C9D2D6"));
        root.AddComponent<TableItem>();
        Blend(root,Blendable.Result.Fragments,material);
        return root;
    }

    // Bubur tidak punya Blendable, jadi tidak bisa diblender lagi.
    static GameObject Slurry()
    {
        var root=new GameObject("bubur");
        var material=ToonMaterial("pisang","#F2CF5B");
        return Result(root,Beaker(root),
            Part(root,PrimitiveType.Cylinder,"Isi",new Vector3(0f,.23f,0f),Vector3.zero,new Vector3(.64f,.2f,.64f),material),
            Part(root,PrimitiveType.Sphere,"Gumpalan 1",new Vector3(-.1f,.43f,-.06f),Vector3.zero,new Vector3(.3f,.1f,.26f),material),
            Part(root,PrimitiveType.Sphere,"Gumpalan 2",new Vector3(.13f,.43f,.08f),Vector3.zero,new Vector3(.22f,.08f,.2f),material));
    }

    static GameObject Powder()
    {
        var root=new GameObject("serbuk");
        var material=ToonMaterial("zamrud","#3FA877");
        Result(root,Beaker(root),
            Part(root,PrimitiveType.Cylinder,"Dasar",new Vector3(0f,.11f,0f),Vector3.zero,new Vector3(.64f,.08f,.64f),material),
            Part(root,PrimitiveType.Sphere,"Gundukan",new Vector3(0f,.19f,0f),Vector3.zero,new Vector3(.6f,.34f,.6f),material));
        Blend(root,Blendable.Result.None,null);
        return root;
    }

    static GameObject Beaker(GameObject root)
    {
        return Part(root,PrimitiveType.Cylinder,"Gelas beker",new Vector3(0f,.36f,0f),Vector3.zero,new Vector3(.74f,.36f,.74f),
            GlassMaterial("gelas_beker","#EAF8FA38"));
    }

    static GameObject Fragments()
    {
        var root=new GameObject("fragmen");
        var material=ToonMaterial("kaleng_cat","#D9635B");
        var pieces=new GameObject[10];
        for (int i=0;i<pieces.Length;i++)
        {
            // Potongan disebar melingkar, dan ukurannya dibuat berbeda-beda.
            float angle=i*137.5f*Mathf.Deg2Rad;
            float radius=.13f*Mathf.Sqrt(i);
            float size=.2f+.03f*(i*7%5);
            var position=new Vector3(Mathf.Cos(angle)*radius,size*.3f,Mathf.Sin(angle)*radius);
            pieces[i]=Part(root,PrimitiveType.Cube,"Potongan "+(i+1),position,new Vector3(i*5%13-6f,i*47f,i*7%13-6f),
                new Vector3(size,size*.4f,size*.7f),material);
            UnityEngine.Object.DestroyImmediate(pieces[i].GetComponent<Collider>());
        }
        // Satu collider untuk semua potongan, jadi celah di antaranya juga bisa diklik.
        var box=root.AddComponent<BoxCollider>();
        box.center=new Vector3(0f,.11f,0f);
        box.size=new Vector3(1.05f,.22f,1.05f);
        Result(root,null,pieces);
        root.AddComponent<FragmentGroup>().pieces=Array.ConvertAll(pieces,piece => piece.transform);
        Blend(root,Blendable.Result.None,null);
        return root;
    }

    static GameObject Result(GameObject root,GameObject container,params GameObject[] parts)
    {
        root.AddComponent<TableItem>();
        var result=root.AddComponent<BlendResult>();
        result.container=container;
        result.parts=Array.ConvertAll(parts,part => part.GetComponent<Renderer>());
        return root;
    }

    static Blendable Blend(GameObject root,Blendable.Result result,Material material)
    {
        var blendable=root.AddComponent<Blendable>();
        blendable.result=result;
        blendable.material=material;
        return blendable;
    }

    static GameObject Knife()
    {
        var root=new GameObject("pisau");
        // Pivot ada di gagang. Bilahnya mengarah ke kiri.
        Part(root,PrimitiveType.Cube,"Gagang",new Vector3(.3f,0f,0f),Vector3.zero,new Vector3(.8f,.2f,.14f),ToonMaterial("pisau_gagang","#D98B6A"));
        Part(root,PrimitiveType.Cube,"Bilah",new Vector3(-.75f,.03f,0f),Vector3.zero,new Vector3(1.3f,.3f,.05f),ToonMaterial("pisau_bilah","#DCE4E6"));
        root.transform.SetPositionAndRotation(new Vector3(6.6f,.1f,1.2f),Quaternion.Euler(90f,-25f,0f));
        return Tool(root,ToolType.Knife,new Vector3(-1.4f,.03f,0f),-55f,Vector2.zero);
    }

    static GameObject Torch(Material effect)
    {
        var root=new GameObject("blowtorch");
        // Pivot ada di badan yang dipegang. Ujung apinya mengarah ke kiri.
        var metal=ToonMaterial("blowtorch_logam","#AEB9BD");
        Part(root,PrimitiveType.Cylinder,"Badan",Vector3.zero,Vector3.zero,new Vector3(.5f,.5f,.5f),ToonMaterial("blowtorch_badan","#F3D58A"));
        Part(root,PrimitiveType.Cylinder,"Leher",new Vector3(0f,.6f,0f),Vector3.zero,new Vector3(.2f,.14f,.2f),metal);
        Part(root,PrimitiveType.Cylinder,"Pipa",new Vector3(-.25f,.75f,0f),new Vector3(0f,0f,90f),new Vector3(.18f,.38f,.18f),metal);
        root.transform.position=new Vector3(6.6f,.5f,-1.6f);
        var result=Tool(root,ToolType.Torch,new Vector3(-.65f,.75f,0f),25f,new Vector2(.5f,.22f));
        var tool=result.GetComponent<TableTool>();
        tool.flame=Flame(tool.tip,effect);
        return result;
    }

    static GameObject Tool(GameObject root,ToolType type,Vector3 tipPosition,float heldAngle,Vector2 tipOffset)
    {
        var tip=new GameObject("titik_ujung").transform;
        tip.SetParent(root.transform,false);
        tip.localPosition=tipPosition;
        var tool=root.AddComponent<TableTool>();
        tool.type=type;
        tool.tip=tip;
        tool.heldAngle=heldAngle;
        tool.tipOffset=tipOffset;
        return root;
    }

    static ParticleSystem Flame(Transform tip,Material effect)
    {
        var system=Particles("Api",effect);
        system.transform.SetParent(tip,false);
        system.transform.localRotation=Quaternion.Euler(0f,-90f,0f);
        var main=system.main;
        main.startLifetime=new ParticleSystem.MinMaxCurve(.14f,.22f);
        main.startSpeed=new ParticleSystem.MinMaxCurve(2.6f,3.4f);
        main.startSize=new ParticleSystem.MinMaxCurve(.12f,.2f);
        main.simulationSpace=ParticleSystemSimulationSpace.Local;
        main.maxParticles=40;
        var emission=system.emission;
        emission.rateOverTime=90f;
        var shape=system.shape;
        shape.shapeType=ParticleSystemShapeType.Cone;
        shape.angle=5f;
        shape.radius=.03f;
        ColorOverLife(system,Hex("#6FC3F2"),Hex("#FFD36B"),Hex("#F58A3C"));
        return system;
    }

    static GameObject Smoke(Material effect)
    {
        var system=Particles("asap",effect);
        system.transform.rotation=Quaternion.Euler(-90f,0f,0f);
        var main=system.main;
        main.startLifetime=new ParticleSystem.MinMaxCurve(.6f,1.1f);
        main.startSpeed=new ParticleSystem.MinMaxCurve(.5f,1.1f);
        main.startSize=new ParticleSystem.MinMaxCurve(.18f,.36f);
        main.maxParticles=50;
        var emission=system.emission;
        emission.rateOverTime=9f;
        var shape=system.shape;
        shape.shapeType=ParticleSystemShapeType.Cone;
        shape.angle=28f;
        shape.radius=.3f;
        ColorOverLife(system,Hex("#8D8886"),Hex("#B9B4B0"),Hex("#DAD6D2"));
        return system.gameObject;
    }

    // Gumpalan mesh yang mengecil, karena material opaque tidak bisa memudar.
    static ParticleSystem Particles(string name,Material effect)
    {
        var system=new GameObject(name).AddComponent<ParticleSystem>();
        var main=system.main;
        main.loop=true;
        main.playOnAwake=true;
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        var size=system.sizeOverLifetime;
        size.enabled=true;
        size.size=new ParticleSystem.MinMaxCurve(1f,new AnimationCurve(new Keyframe(0f,.5f),new Keyframe(.25f,1f),new Keyframe(1f,0f)));
        var renderer=system.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode=ParticleSystemRenderMode.Mesh;
        renderer.mesh=Resources.GetBuiltinResource<Mesh>("Sphere.fbx");
        renderer.sharedMaterial=effect;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        return system;
    }

    static void ColorOverLife(ParticleSystem system,Color start,Color middle,Color end)
    {
        var gradient=new Gradient();
        gradient.SetKeys(
            new[] { new GradientColorKey(start,0f),new GradientColorKey(middle,.45f),new GradientColorKey(end,1f) },
            new[] { new GradientAlphaKey(1f,0f),new GradientAlphaKey(1f,1f) });
        var color=system.colorOverLifetime;
        color.enabled=true;
        color.color=gradient;
    }

    static GameObject Part(GameObject root,PrimitiveType type,string name,Vector3 position,Vector3 angles,Vector3 scale,Material material)
    {
        var part=GameObject.CreatePrimitive(type);
        part.name=name;
        part.transform.SetParent(root.transform,false);
        part.transform.localPosition=position;
        part.transform.localEulerAngles=angles;
        part.transform.localScale=scale;
        part.GetComponent<Renderer>().sharedMaterial=material;
        return part;
    }

    static void Surface(string name,Vector3 position,Vector3 scale,string material)
    {
        var plane=GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name=name;
        plane.transform.position=position;
        plane.transform.localScale=scale;
        plane.GetComponent<Renderer>().sharedMaterial=AssetDatabase.LoadAssetAtPath<Material>("Assets/Materials/"+material+".mat");
    }

    static GameObject SavePrefab(GameObject source,string name)
    {
        var prefab=PrefabUtility.SaveAsPrefabAsset(source,PrefabFolder+name+".prefab");
        UnityEngine.Object.DestroyImmediate(source);
        return prefab;
    }

    static Material ToonMaterial(string name,string color)
    {
        // Warna hanya diisi saat material baru dibuat, jadi warna yang sudah diubah tidak ditimpa.
        bool isNew=!AssetDatabase.LoadAssetAtPath<Material>(MaterialFolder+name+".mat");
        var material=LoadOrCreate(name,"Urai/Item Toon");
        if (!isNew) return material;
        material.SetColor("_BaseColor",Hex(color));
        EditorUtility.SetDirty(material);
        return material;
    }

    static Material EffectMaterial() => LoadOrCreate("efek","Universal Render Pipeline/Particles/Unlit");

    static Material LoadOrCreate(string name,string shaderName)
    {
        var shader=Shader.Find(shaderName);
        if (!shader) throw new Exception("Shader "+shaderName+" tidak ditemukan");
        string path=MaterialFolder+name+".mat";
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material) return material;
        material=new Material(shader);
        AssetDatabase.CreateAsset(material,path);
        return material;
    }

    static Bounds BoundsOf(MeshRenderer[] renderers)
    {
        if (renderers.Length==0) throw new Exception(ModelPath+" tidak punya mesh");
        var bounds=renderers[0].bounds;
        foreach (var part in renderers) bounds.Encapsulate(part.bounds);
        return bounds;
    }

    static RectTransform Rect(Transform parent,string name,Vector2 anchor,Vector2 position,Vector2 size)
    {
        var rect=new GameObject(name,typeof(RectTransform)).GetComponent<RectTransform>();
        rect.SetParent(parent,false);
        rect.anchorMin=rect.anchorMax=anchor;
        rect.anchoredPosition=position;
        rect.sizeDelta=size;
        return rect;
    }

    static TMP_Text Label(Transform parent,string name,Vector2 anchor,Vector2 position,Vector2 size,int fontSize)
    {
        var text=Rect(parent,name,anchor,position,size).gameObject.AddComponent<TextMeshProUGUI>();
        text.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        text.fontSize=fontSize;
        text.color=Ink;
        text.alignment=TextAlignmentOptions.Center;
        text.raycastTarget=false;
        return text;
    }

    static Button Button(Transform parent,string caption,float x)
    {
        var rect=Rect(parent,caption,new Vector2(.5f,0f),new Vector2(x,80f),new Vector2(240f,88f));
        var image=rect.gameObject.AddComponent<Image>();
        var outline=rect.gameObject.AddComponent<Outline>();
        outline.effectColor=Hex("#C7D8D3");
        outline.effectDistance=new Vector2(2f,-2f);
        var button=rect.gameObject.AddComponent<Button>();
        button.targetGraphic=image;
        var colors=button.colors;
        colors.highlightedColor=Hex("#EDF8F5");
        colors.pressedColor=Hex("#D9EBE5");
        colors.disabledColor=Hex("#D8DFDD");
        button.colors=colors;
        // Spasi tidak boleh ikut menekan tombol yang terakhir diklik.
        button.navigation=new Navigation { mode=Navigation.Mode.None };
        var text=Label(rect,"Teks",new Vector2(.5f,.5f),Vector2.zero,new Vector2(220f,70f),30);
        text.text=caption;
        text.fontStyle=FontStyles.Bold;
        return button;
    }

    static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString(value,out var color);
        return color;
    }
}
