using System;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using Object=UnityEngine.Object;

// Alat di meja: pisau dan blowtorch dari model tim, baterai setrum, serta blender dan kardus.
public static partial class GameBuilder
{
    public class ToolSet
    {
        public TableTool knife;
        public TableTool torch;
        public TableTool battery;
        public BlenderMachine blender;
    }

    static string BlenderPath => TeamFile("blender.fbx");
    static string BoxPath => TeamFile("box.fbx");
    const float BlenderHeight=2.2f;
    const float GlassFloor=.54f;
    const float GlassWidth=.87f;
    const float AboveBlade=.69f;
    const float PressDepth=.19f;

    static ToolSet LoadTools() => new ToolSet
    {
        knife=AssetDatabase.LoadAssetAtPath<TableTool>(ToolFolder+"pisau.prefab"),
        torch=AssetDatabase.LoadAssetAtPath<TableTool>(ToolFolder+"blowtorch.prefab"),
        battery=AssetDatabase.LoadAssetAtPath<TableTool>(ToolFolder+"baterai.prefab"),
        blender=AssetDatabase.LoadAssetAtPath<BlenderMachine>(ToolFolder+"blender.prefab"),
    };

    static ToolSet BuildTools()
    {
        var effect=EffectMaterial();
        return new ToolSet
        {
            knife=SavePrefab(Knife(),ToolFolder+"pisau.prefab").GetComponent<TableTool>(),
            torch=SavePrefab(Torch(effect),ToolFolder+"blowtorch.prefab").GetComponent<TableTool>(),
            battery=SavePrefab(Battery(),ToolFolder+"baterai.prefab").GetComponent<TableTool>(),
            blender=SavePrefab(Blender(effect),ToolFolder+"blender.prefab").GetComponent<BlenderMachine>(),
        };
    }

    static TableTool Tool(GameObject root,ToolType type,Vector3 tipPosition,float heldAngle,Vector2 tipOffset)
    {
        var tip=new GameObject("titik_ujung").transform;
        tip.SetParent(root.transform,false);
        tip.localPosition=tipPosition;
        var tool=root.AddComponent<TableTool>();
        tool.type=type;
        tool.tip=tip;
        tool.heldAngle=heldAngle;
        tool.tipOffset=tipOffset;
        return tool;
    }

    static void AddColliders(GameObject root)
    {
        foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>())
            if (!renderer.GetComponent<Collider>()) renderer.gameObject.AddComponent<BoxCollider>();
    }

    // Pivot pisau ada di gagang, dan bilahnya mengarah ke kiri.
    static GameObject Knife()
    {
        var root=new GameObject("pisau");
        var model=TeamNode("Pisau.fbx","Pisau_Bilah","Pisau_Bolster","Pisau_Gagang","Pisau_Paku");
        model.transform.SetParent(root.transform,false);
        model.transform.localRotation=Quaternion.Euler(0f,180f,0f);
        var bounds=BoundsOf(model);
        model.transform.localScale*=2.2f/bounds.size.x;
        var grip=FindDeep(model.transform,"Pisau_Gagang").GetComponent<Renderer>().bounds.center;
        model.transform.position-=grip;
        bounds=BoundsOf(model);
        AddColliders(model);
        root.transform.SetPositionAndRotation(new Vector3(6.7f,.1f,2.3f),Quaternion.Euler(90f,-25f,0f));
        var tool=Tool(root,ToolType.Knife,new Vector3(bounds.min.x+.05f,bounds.center.y-.05f,0f),-55f,Vector2.zero);
        return tool.gameObject;
    }

    // Pivot blowtorch adalah titik (0, 0, 0) di file Blender-nya, sekarang di dasar tabung yang dipegang. Ujung apinya mengarah ke kiri.
    // Tingginya di meja dihitung dari bentuk model, jadi dasar tabung selalu menempel di meja walaupun pivot-nya diganti.
    static GameObject Torch(Material effect)
    {
        var root=new GameObject("blowtorch");
        var model=TeamNode("Blowtorch.fbx","Blowtorch");
        model.transform.SetParent(root.transform,false);
        model.transform.localRotation=Quaternion.Euler(0f,180f,0f);
        var bounds=BoundsOf(model);
        model.transform.localScale*=1.45f/bounds.size.y;
        bounds=BoundsOf(model);
        AddColliders(model);
        var nozzle=FindDeep(model.transform,"Blowtorch_Ujung").GetComponent<Renderer>().bounds;
        // Ujung dihitung saat root masih di titik nol. Kalau root dipindah dulu, titik ujung ikut bergeser jauh dari kursor.
        var tip=root.transform.InverseTransformPoint(new Vector3(nozzle.min.x,nozzle.center.y,nozzle.center.z));
        root.transform.position=new Vector3(6.6f,-bounds.min.y,-.2f);
        var tool=Tool(root,ToolType.Torch,tip,25f,new Vector2(.55f,.25f));
        tool.flame=Flame(tool.tip,effect);
        return tool.gameObject;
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

    const string BatteryFile="setrum.fbx";
    const float BatteryHeight=.84f;

    // Semua warna baterai diatur di sini, bukan dari Blender. Slot material di setrum.fbx hanya menandai bagiannya.
    // Warna hanya diisi saat material dibuat pertama kali, jadi boleh diubah lewat Inspector di Unity.
    static readonly (string slot,string color)[] BatteryColors=
    {
        ("badan","#F3D58A"),("hitam","#3A4146"),("logam","#C9D2D6"),("merah","#E5544B"),
    };

    static void ColorBattery()
    {
        var importer=AssetImporter.GetAtPath(TeamFile(BatteryFile)) as ModelImporter;
        if (!importer) return;
        bool changed=false;
        foreach (var (slot,color) in BatteryColors)
        {
            var id=new AssetImporter.SourceAssetIdentifier(typeof(Material),slot);
            var material=Toon("setrum_"+slot,color);
            if (importer.GetExternalObjectMap().TryGetValue(id,out var current) && current==material) continue;
            importer.RemoveRemap(id);
            importer.AddRemap(id,material);
            changed=true;
        }
        if (changed) importer.SaveAndReimport();
    }

    // Baterai setrum dari model tim, dengan capit merah (+) dan hitam (−).
    // Capit dipisah dari badan supaya bisa mengikuti kursor sendiri-sendiri.
    static GameObject Battery()
    {
        var root=new GameObject("baterai");
        var model=TeamNode(BatteryFile,"Badan","Kutub_plus","Kutub_minus");
        model.transform.SetParent(root.transform,false);
        var body=FindDeep(model.transform,"Badan").GetComponent<Renderer>();
        var plus=FindDeep(model.transform,"Kutub_plus");
        var minus=FindDeep(model.transform,"Kutub_minus");
        // Kutub plus diputar ke kanan layar.
        var across=plus.position-minus.position;
        across.y=0f;
        model.transform.rotation=Quaternion.AngleAxis(Vector3.SignedAngle(across,Vector3.right,Vector3.up),Vector3.up)*model.transform.rotation;
        float scale=BatteryHeight/body.bounds.size.y;
        model.transform.localScale*=scale;
        var bounds=body.bounds;
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        bounds=body.bounds;
        AddColliders(model);

        // Pita melingkar di tengah badan, dibuat dari kotak tipis. Warnanya di setrum_pita.mat.
        const float bandOut=.015f;
        var bandMaterial=Toon("setrum_pita","#3A4146");
        Part(root,PrimitiveType.Cube,"Pita",bounds.center,Vector3.zero,
            new Vector3(bounds.size.x+bandOut*2f,bounds.size.y*.32f,bounds.size.z+bandOut*2f),bandMaterial);

        // Tulisan 9V ada di depan pita, warnanya kontras dengan pita.
        var bandColor=bandMaterial.GetColor("_BaseColor");
        Label3D(root,"9V",new Vector3(0f,bounds.center.y,bounds.min.z-bandOut-.005f),Vector3.zero,3.2f,bandColor.grayscale>.5f ? Ink : Color.white);

        var rig=root.AddComponent<BatteryRig>();
        rig.redTerminal=plus;
        rig.blackTerminal=minus;
        rig.red=Clamp(root,"Capit merah","capit_merah",scale,plus.position.x,bounds.min.z,out rig.redEnd);
        rig.black=Clamp(root,"Capit hitam","capit_hitam",scale,minus.position.x,bounds.min.z,out rig.blackEnd);
        rig.redCable=Line(root,"Kabel merah",LineMaterial("kabel_merah",Hex("#C8453D")),.05f);
        rig.blackCable=Line(root,"Kabel hitam",LineMaterial("kabel_hitam",Hex("#2B3135")),.05f);
        rig.zap=Line(root,"Zap",LineMaterial("zap",new Color(1f,.95f,.6f)),.05f);
        root.transform.position=new Vector3(6.7f,0f,-2.7f);
        var tool=Tool(root,ToolType.Battery,new Vector3(0f,bounds.max.y+.16f,0f),0f,Vector2.zero);
        return tool.gameObject;
    }

    // Pivot capit ada di ujung rahang, yaitu origin objeknya di Blender. Titik ini dipakai untuk menempel ke barang dan zap.
    // Kabel tidak berangkat dari pivot, tetapi dari "Pangkal kabel" di ujung gagang.
    // Tanpa rotasi, rahangnya mengarah ke bawah (−Y). Saat diam, capit tidur di depan baterai dengan ujung rahang menghadap kamera.
    static Transform Clamp(GameObject root,string name,string node,float scale,float x,float front,out Transform cableEnd)
    {
        var clamp=new GameObject(name);
        clamp.transform.SetParent(root.transform,false);
        var model=TeamNode(BatteryFile,node);
        model.transform.SetParent(clamp.transform,false);
        model.transform.localScale*=scale;
        model.transform.position-=FindDeep(model.transform,node).position;
        var bounds=BoundsOf(model);
        // Rahang mengarah ke −Y, jadi pangkal gagang ada di sisi +Y.
        cableEnd=new GameObject("Pangkal kabel").transform;
        cableEnd.SetParent(clamp.transform,false);
        cableEnd.localPosition=new Vector3(bounds.center.x,bounds.max.y,bounds.center.z);
        clamp.transform.localPosition=new Vector3(x,bounds.extents.x+.01f,front-bounds.size.y-.05f);
        clamp.transform.localRotation=Quaternion.Euler(90f,0f,0f);
        return clamp.transform;
    }

    static LineRenderer Line(GameObject root,string name,Material material,float width)
    {
        var line=new GameObject(name,typeof(LineRenderer)).GetComponent<LineRenderer>();
        line.transform.SetParent(root.transform,false);
        line.sharedMaterial=material;
        line.widthMultiplier=width;
        line.numCapVertices=3;
        line.numCornerVertices=2;
        line.useWorldSpace=true;
        line.shadowCastingMode=ShadowCastingMode.Off;
        line.receiveShadows=false;
        return line;
    }

    // ---------- Blender ----------
    static GameObject Blender(Material effect)
    {
        var importer=AssetImporter.GetAtPath(BlenderPath) as ModelImporter;
        if (!importer) throw new Exception(BlenderPath+" tidak ditemukan");
        importer.importCameras=false;
        importer.importLights=false;
        // Material yang sudah dipasang tim di tab Materials tidak diganti.
        Remap(importer,"base",Toon("blender_badan","#E7E7E7"));
        var accent=Remap(importer,"accent",Toon("blender_aksen","#2F3A40"));
        var buttonMaterial=Remap(importer,"button",Toon("blender_tombol","#FAFCFF"));
        Remap(importer,"glass",Glass("blender_kaca",new Color(.95f,1f,1f,.4f)));
        importer.SaveAndReimport();

        var root=new GameObject("blender");
        var model=(GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(BlenderPath));
        model.transform.SetParent(root.transform,false);
        model.transform.localRotation=Quaternion.Euler(0f,-90f,0f)*model.transform.localRotation;
        var renderers=model.GetComponentsInChildren<MeshRenderer>();
        model.transform.localScale*=BlenderHeight/Bounds(renderers).size.y;

        var machine=root.AddComponent<BlenderMachine>();
        var body=FindRenderer(renderers,"base");
        machine.glass=FindRenderer(renderers,"glass").transform;
        machine.lid=FindRenderer(renderers,"lid").transform;
        var blade=FindRenderer(renderers,"blade");
        machine.blade=blade.transform;
        var bladeSlots=blade.sharedMaterials;
        for (int i=0;i<bladeSlots.Length;i++)
            if (bladeSlots[i]==accent) bladeSlots[i]=Toon("blender_pisau","#DCE4E6");
        blade.sharedMaterials=bladeSlots;
        var button=Array.Find(renderers,part => Array.IndexOf(part.sharedMaterials,buttonMaterial)>=0);
        if (!button) throw new Exception("Object dengan material 'button' tidak ditemukan di "+BlenderPath);
        machine.button=button.transform;

        var center=body.bounds.center;
        model.transform.position-=new Vector3(center.x,Bounds(renderers).min.y,center.z);
        machine.pressOffset=PressOffset(button,body);
        foreach (var part in new[] { body,FindRenderer(renderers,"glass"),FindRenderer(renderers,"lid") }) part.gameObject.AddComponent<BoxCollider>();
        button.gameObject.AddComponent<BoxCollider>().size*=2f;

        var label=new GameObject("Status",typeof(TextMeshPro)).GetComponent<TextMeshPro>();
        label.transform.SetParent(root.transform,false);
        label.transform.localPosition=new Vector3(0f,.25f,-1.45f);
        label.transform.localRotation=Quaternion.Euler(38f,0f,0f);
        label.rectTransform.sizeDelta=new Vector2(3f,.6f);
        label.font=AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(FontPath);
        label.fontSize=2.6f;
        label.fontStyle=FontStyles.Bold;
        label.alignment=TextAlignmentOptions.Center;
        label.color=Ink;
        label.text="OFF";
        machine.status=label;

        var contents=root.AddComponent<BlenderContents>();
        contents.fillMaterial=Toon("blender_isi","#FFFFFF");
        contents.holder=Child(root,"Titik barang",new Vector3(0f,AboveBlade,0f));
        contents.fill=Child(root,"Isi",new Vector3(0f,GlassFloor,0f));
        contents.fill.localScale=new Vector3(GlassWidth,.3f,GlassWidth);
        Part(contents.fill.gameObject,PrimitiveType.Cube,"Isi gelas",new Vector3(0f,.5f,0f),Vector3.zero,Vector3.one,contents.fillMaterial);
        contents.mound=Part(contents.fill.gameObject,PrimitiveType.Sphere,"Gundukan",new Vector3(0f,1f,0f),Vector3.zero,new Vector3(.9f,1.1f,.9f),contents.fillMaterial);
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

    static Material Remap(ModelImporter importer,string slot,Material material)
    {
        var id=new AssetImporter.SourceAssetIdentifier(typeof(Material),slot);
        if (importer.GetExternalObjectMap().TryGetValue(id,out var current) && current is Material existing) return existing;
        importer.AddRemap(id,material);
        return material;
    }

    static MeshRenderer FindRenderer(MeshRenderer[] renderers,string name)
    {
        var result=Array.Find(renderers,part => part.name==name);
        if (!result) throw new Exception("Object '"+name+"' tidak ditemukan di "+BlenderPath);
        return result;
    }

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

    static Bounds Bounds(MeshRenderer[] renderers)
    {
        var bounds=renderers[0].bounds;
        foreach (var part in renderers) bounds.Encapsulate(part.bounds);
        return bounds;
    }

    // ---------- Kardus ----------
    static GameObject Box()
    {
        var importer=AssetImporter.GetAtPath(BoxPath) as ModelImporter;
        if (!importer) throw new Exception(BoxPath+" tidak ditemukan");
        if (importer.importCameras || importer.importLights || !importer.isReadable)
        {
            importer.importCameras=false;
            importer.importLights=false;
            importer.isReadable=true;
            importer.SaveAndReimport();
        }
        var root=new GameObject("kardus");
        var model=Object.Instantiate(AssetDatabase.LoadAssetAtPath<GameObject>(BoxPath));
        model.name="model";
        model.transform.SetParent(root.transform,false);
        var material=Toon("kardus","#C8A27A");
        var tape=Toon("selotip","#E9D9B8");
        var renderers=model.GetComponentsInChildren<MeshRenderer>();
        foreach (var part in renderers)
        {
            var slots=part.sharedMaterials;
            for (int i=0;i<slots.Length;i++)
                slots[i]=slots[i] && slots[i].name.ToLowerInvariant().Contains("selotip") ? tape : material;
            part.sharedMaterials=slots;
        }
        var bounds=Bounds(renderers);
        model.transform.localScale*=1.5f/Mathf.Max(bounds.size.x,bounds.size.z);
        bounds=Bounds(renderers);
        model.transform.position-=new Vector3(bounds.center.x,bounds.min.y,bounds.center.z);
        Label3D(root,"SHIPMENT",new Vector3(0f,.45f,-.76f),Vector3.zero,2.2f,Hex("#8A6A48"));
        root.AddComponent<BoxOpener>();
        root.AddComponent<TableItem>();
        var delivery=root.AddComponent<Openable>();
        delivery.keepContainer=true;
        delivery.outputOrigin=new Vector3(0f,Bounds(renderers).max.y,0f);
        delivery.spread=1.9f;
        return root;
    }
}
