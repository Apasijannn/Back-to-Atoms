using System.IO;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Object=UnityEngine.Object;

// Suasana scene: post-processing, berkas cahaya palsu, dan debu melayang.
// Semua dipilih supaya ringan di WebGL dan tidak menambah gambar ke build.
public static partial class GameBuilder
{
    public const string MoodProfilePath="Assets/Art/PostProcess/Suasana.asset";
    const string BeamMaterialPath=MaterialFolder+"berkas_cahaya.mat";
    const string DustMaterialPath=MaterialFolder+"debu.mat";

    // Ujung berkas di meja dan lebarnya. Ujung lainnya mengikuti arah lampu.
    static readonly (Vector3 foot,float width)[] Beams=
    {
        (new Vector3(-5.2f,0f,-3.4f),1.5f),(new Vector3(-3.7f,0f,-2.6f),.8f),(new Vector3(-2.3f,0f,-1.8f),1.15f),
    };
    // Seluruh berkas digeser bersama, sesuai letaknya di scene Gameplay.
    static readonly Vector3 BeamShift=new Vector3(4.95f,0f,2.74f);

    // Dibuat sekali. Setelah itu nilainya milikmu: Build Game tidak menimpanya.
    public static VolumeProfile MoodProfile()
    {
        var profile=AssetDatabase.LoadAssetAtPath<VolumeProfile>(MoodProfilePath);
        if (profile) return profile;
        Directory.CreateDirectory(Path.GetDirectoryName(MoodProfilePath));
        profile=ScriptableObject.CreateInstance<VolumeProfile>();
        AssetDatabase.CreateAsset(profile,MoodProfilePath);

        // Bloom ringan: diperkecil seperempat, tanpa filter kualitas tinggi.
        var bloom=AddEffect<Bloom>(profile);
        bloom.threshold.Override(.9f);
        bloom.intensity.Override(.6f);
        bloom.scatter.Override(.6f);
        bloom.tint.Override(Hex("#FFE2C2"));
        bloom.highQualityFiltering.Override(false);
        bloom.downscale.Override(BloomDownscaleMode.Quarter);
        bloom.maxIterations.Override(5);

        var vignette=AddEffect<Vignette>(profile);
        vignette.intensity.Override(.22f);
        vignette.smoothness.Override(.45f);
        vignette.color.Override(Hex("#2A1C14"));

        // Netral dulu. Sudah aktif supaya tinggal digeser di Inspector.
        var color=AddEffect<ColorAdjustments>(profile);
        color.postExposure.Override(0f);
        color.contrast.Override(0f);
        color.saturation.Override(0f);
        color.colorFilter.Override(Color.white);

        // Tonemapping dimatikan supaya warna toon tidak kusam.
        AddEffect<Tonemapping>(profile).mode.Override(TonemappingMode.None);

        EditorUtility.SetDirty(profile);
        AssetDatabase.SaveAssets();
        return profile;
    }

    static T AddEffect<T>(VolumeProfile profile) where T:VolumeComponent
    {
        var effect=profile.Add<T>(false);
        effect.name=typeof(T).Name;
        effect.hideFlags=HideFlags.HideInInspector|HideFlags.HideInHierarchy;
        AssetDatabase.AddObjectToAsset(effect,profile);
        return effect;
    }

    static Material MoodMaterial(string path,string shader)
    {
        var material=AssetDatabase.LoadAssetAtPath<Material>(path);
        if (material) return material;
        material=new Material(Shader.Find(shader));
        AssetDatabase.CreateAsset(material,path);
        return material;
    }

    // Satu grup "Suasana" berisi post-processing, berkas cahaya, dan debu. Grup lama diganti.
    public static GameObject Atmosphere(Camera camera)
    {
        var old=GameObject.Find("Suasana");
        if (old) Object.DestroyImmediate(old);
        var root=new GameObject("Suasana");

        camera.GetUniversalAdditionalCameraData().renderPostProcessing=true;
        var volume=new GameObject("Post processing",typeof(Volume)).GetComponent<Volume>();
        volume.transform.SetParent(root.transform,false);
        volume.isGlobal=true;
        volume.priority=1f;
        volume.sharedProfile=MoodProfile();

        var beamMaterial=MoodMaterial(BeamMaterialPath,"Urai/Light Beam");
        var beams=new GameObject("Berkas cahaya");
        beams.transform.SetParent(root.transform,false);
        beams.transform.localPosition=BeamShift;
        foreach (var (foot,width) in Beams)
        {
            var holder=new GameObject("Berkas");
            holder.transform.SetParent(beams.transform,false);
            holder.transform.localPosition=foot;
            var quad=Part(holder,PrimitiveType.Quad,"Bidang",Vector3.zero,Vector3.zero,Vector3.one,beamMaterial);
            var renderer=quad.GetComponent<MeshRenderer>();
            renderer.shadowCastingMode=ShadowCastingMode.Off;
            renderer.receiveShadows=false;
            var beam=holder.AddComponent<LightBeam>();
            beam.beam=quad.transform;
            beam.width=width;
        }

        Dust(root);
        return root;
    }

    static ParticleSystem Dust(GameObject root)
    {
        var system=new GameObject("Debu").AddComponent<ParticleSystem>();
        system.transform.SetParent(root.transform,false);
        system.transform.localPosition=new Vector3(-2.4f,1.8f,-1.6f);
        var main=system.main;
        main.loop=true;
        main.playOnAwake=true;
        main.prewarm=true;
        main.maxParticles=40;
        main.startLifetime=new ParticleSystem.MinMaxCurve(6f,10f);
        main.startSpeed=new ParticleSystem.MinMaxCurve(.02f,.08f);
        main.startSize=new ParticleSystem.MinMaxCurve(.035f,.07f);
        main.startColor=Hex("#FFE9C4");
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        var emission=system.emission;
        emission.rateOverTime=4f;
        var shape=system.shape;
        shape.shapeType=ParticleSystemShapeType.Box;
        shape.scale=new Vector3(5f,2.6f,3.4f);
        // Muncul dan hilang pelan-pelan.
        var fade=system.colorOverLifetime;
        fade.enabled=true;
        var gradient=new Gradient();
        gradient.SetKeys(new[] { new GradientColorKey(Color.white,0f),new GradientColorKey(Color.white,1f) },
            new[] { new GradientAlphaKey(0f,0f),new GradientAlphaKey(1f,.25f),new GradientAlphaKey(1f,.75f),new GradientAlphaKey(0f,1f) });
        fade.color=gradient;
        // Goyang pelan seperti debu di udara. Kualitas rendah sudah cukup untuk 40 butir.
        var noise=system.noise;
        noise.enabled=true;
        noise.strength=.12f;
        noise.frequency=.25f;
        noise.quality=ParticleSystemNoiseQuality.Low;
        var renderer=system.GetComponent<ParticleSystemRenderer>();
        renderer.sharedMaterial=MoodMaterial(DustMaterialPath,"Urai/Dust");
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        return system;
    }

    // Untuk scene yang tidak dibuat ulang Build Game, misalnya scene tes visual yang sudah kamu ubah.
    [MenuItem("Tools/Back to Atoms/Pasang suasana ke scene ini")]
    public static void AtmosphereFromMenu()
    {
        var camera=Camera.main;
        if (!camera)
        {
            EditorUtility.DisplayDialog("Kamera tidak ditemukan","Scene ini belum punya kamera dengan tag MainCamera.","OK");
            return;
        }
        Atmosphere(camera);
        EditorSceneManager.MarkSceneDirty(camera.gameObject.scene);
    }

    // Kamera game pindah ke objek yang dipilih. Sudut dan zoom tetap sama dengan di game.
    [MenuItem("Tools/Back to Atoms/Kamera game ke objek terpilih %&f")]
    static void CameraToSelection()
    {
        var camera=Camera.main;
        if (!camera || !Selection.activeGameObject) return;
        var renderers=Selection.activeGameObject.GetComponentsInChildren<Renderer>();
        var center=Selection.activeGameObject.transform.position;
        if (renderers.Length>0)
        {
            var bounds=renderers[0].bounds;
            foreach (var renderer in renderers) bounds.Encapsulate(renderer.bounds);
            center=bounds.center;
        }
        Undo.RecordObject(camera.transform,"Kamera game ke objek");
        // Jarak sama dengan kamera game ke tengah meja.
        camera.transform.position=center-camera.transform.forward*16.24f;
    }

    [MenuItem("Tools/Back to Atoms/Kamera game ke objek terpilih %&f",true)]
    static bool CanMoveCamera() => Camera.main && Selection.activeGameObject;
}
