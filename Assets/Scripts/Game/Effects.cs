using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;

// Respons visual kecil dan partikel. Semua partikel dibuat lewat kode dari bola bawaan Unity.
public class Effects : MonoBehaviour
{
    public static Effects Instance { get; private set; }

    [Tooltip("Material URP Particles/Unlit untuk semua partikel.")]
    public Material particleMaterial;

    static Mesh sphere;
    static Mesh cube;

    void Awake()
    {
        Instance=this;
        if (!sphere) sphere=PrimitiveMesh(PrimitiveType.Sphere);
        if (!cube) cube=PrimitiveMesh(PrimitiveType.Cube);
    }

    static Mesh PrimitiveMesh(PrimitiveType type)
    {
        var temp=GameObject.CreatePrimitive(type);
        var mesh=temp.GetComponent<MeshFilter>().sharedMesh;
        Destroy(temp);
        return mesh;
    }

    // ---------- Partikel ----------
    public struct BurstSettings
    {
        public Color a,b;
        public int count;
        public float speed,size,life,gravity,spread,radius;
        public Vector3 direction;
        public bool cubes;
    }

    public static BurstSettings Settings(Color a,Color b,int count,float speed,float size,float life,float gravity=0f,float spread=40f) =>
        new BurstSettings { a=a,b=b,count=count,speed=speed,size=size,life=life,gravity=gravity,spread=spread,direction=Vector3.up,radius=.15f };

    public static ParticleSystem Burst(Vector3 position,BurstSettings s)
    {
        if (!Instance) return null;
        var system=new GameObject("efek",typeof(ParticleSystem)).GetComponent<ParticleSystem>();
        system.Stop(true,ParticleSystemStopBehavior.StopEmittingAndClear);
        system.transform.SetPositionAndRotation(position,Quaternion.LookRotation(s.direction.sqrMagnitude>0f ? s.direction : Vector3.up));
        var main=system.main;
        main.loop=false;
        main.playOnAwake=false;
        main.duration=s.life*1.2f;
        main.startLifetime=new ParticleSystem.MinMaxCurve(s.life*.6f,s.life);
        main.startSpeed=new ParticleSystem.MinMaxCurve(s.speed*.5f,s.speed);
        main.startSize=new ParticleSystem.MinMaxCurve(s.size*.6f,s.size);
        main.startColor=new ParticleSystem.MinMaxGradient(s.a,s.b);
        main.startRotation=new ParticleSystem.MinMaxCurve(0f,Mathf.PI*2f);
        main.gravityModifier=s.gravity;
        main.simulationSpace=ParticleSystemSimulationSpace.World;
        main.stopAction=ParticleSystemStopAction.Destroy;
        main.maxParticles=Mathf.Max(8,s.count);
        var emission=system.emission;
        emission.rateOverTime=0f;
        var shape=system.shape;
        shape.shapeType=ParticleSystemShapeType.Cone;
        shape.angle=s.spread;
        shape.radius=s.radius;
        var size=system.sizeOverLifetime;
        size.enabled=true;
        size.size=new ParticleSystem.MinMaxCurve(1f,new AnimationCurve(new Keyframe(0f,.6f),new Keyframe(.2f,1f),new Keyframe(1f,0f)));
        var renderer=system.GetComponent<ParticleSystemRenderer>();
        renderer.renderMode=ParticleSystemRenderMode.Mesh;
        renderer.mesh=s.cubes ? cube : sphere;
        renderer.sharedMaterial=Instance.particleMaterial;
        renderer.shadowCastingMode=ShadowCastingMode.Off;
        renderer.receiveShadows=false;
        system.Play();
        system.Emit(s.count);
        return system;
    }

    public static void Smoke(Vector3 position,int count=14) =>
        Burst(position,Settings(Hex("#8D8886"),Hex("#DAD6D2"),count,.9f,.32f,1.1f,-.05f,30f));
    public static void Steam(Vector3 position,int count=10) =>
        Burst(position,Settings(Hex("#FFFFFF"),Hex("#E4F1F5"),count,.8f,.28f,1.2f,-.08f,20f));
    public static void Sparks(Vector3 position,Color color,int count=16)
    {
        var s=Settings(color,Color.white,count,3.2f,.07f,.45f,1.2f,70f);
        s.cubes=true;
        Burst(position,s);
    }
    public static void Sparkle(Vector3 position,int count=8)
    {
        var s=Settings(Color.white,Hex("#FFF3C4"),count,1.2f,.09f,.6f,0f,80f);
        s.cubes=true;
        Burst(position,s);
    }
    public static void Bubbles(Vector3 position,Color color,int count=8) =>
        Burst(position,Settings(Color.Lerp(color,Color.white,.5f),Color.white,count,.7f,.12f,.9f,-.1f,15f));
    public static void Dust(Vector3 position,Color color,int count=12) =>
        Burst(position,Settings(color,Color.Lerp(color,Color.white,.4f),count,.6f,.16f,.8f,.2f,60f));
    public static void Chips(Vector3 position,Color color,int count=14)
    {
        var s=Settings(color,Color.Lerp(color,Color.black,.2f),count,2.4f,.12f,.55f,2f,55f);
        s.cubes=true;
        Burst(position,s);
    }
    public static void Flash(Vector3 position,Color color)
    {
        var s=Settings(Color.white,color,24,2.6f,.14f,.5f,0f,180f);
        s.radius=.05f;
        Burst(position,s);
        if (Instance) Instance.StartCoroutine(Instance.LightFlash(position,color));
    }

    IEnumerator LightFlash(Vector3 position,Color color)
    {
        var light=new GameObject("kilat",typeof(Light)).GetComponent<Light>();
        light.type=LightType.Point;
        light.color=color;
        light.range=4f;
        light.transform.position=position+Vector3.up*.5f;
        for (float t=0f;t<1f;t+=Time.deltaTime/.45f)
        {
            light.intensity=6f*(1f-t);
            yield return null;
        }
        Destroy(light.gameObject);
    }

    // ---------- Respons barang (tanda ~) ----------
    public static void Play(Fx fx,Item item,Vector3 point)
    {
        if (!Instance || !item) return;
        var table=item.Table;
        var bounds=table.Bounds;
        var top=new Vector3(bounds.center.x,bounds.max.y,bounds.center.z);
        var color=item.Def!=null ? item.Def.color : Color.white;
        switch (fx)
        {
            case Fx.Wobble: table.Shake(); Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Clink: Instance.Squash(table,new Vector3(.92f,1.1f,.92f),.22f); Sparkle(top,5); Sfx.Play(Sfx.Kind.Clink); break;
            case Fx.Bounce: Instance.Squash(table,new Vector3(1.15f,.8f,1.15f),.3f); Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Shift: table.SlideBy(Flat(bounds.center-point).normalized*.25f); Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Ripple: Instance.Squash(table,new Vector3(1.06f,.9f,1.06f),.45f,3); Bubbles(top,color,4); Sfx.Play(Sfx.Kind.Bubble); break;
            case Fx.Zap: Sparks(top,Hex("#FFE27A"),10); table.Shake(); Sfx.Play(Sfx.Kind.Zap); break;
            case Fx.Sparks: Sparks(top,Hex("#FFC857"),20); Sfx.Play(Sfx.Kind.Zap); break;
            case Fx.Glint: Sparkle(top,10); Sfx.Play(Sfx.Kind.Chime); break;
            case Fx.Glow: Instance.StartCoroutine(Instance.GlowPulse(item,Hex("#FF8A3D"),.8f)); break;
            case Fx.Ember: Sparks(top,Hex("#FF7A3D"),6); break;
            case Fx.Steam: Steam(top); Sfx.Play(Sfx.Kind.Sizzle); break;
            case Fx.Bubble: Bubbles(top,color,10); Sfx.Play(Sfx.Kind.Bubble); break;
            case Fx.Spin: Instance.StartCoroutine(Instance.SpinOnce(table)); Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Deflect: Sparks(point,Color.white,8); table.Shake(); Sfx.Play(Sfx.Kind.Clink); break;
            case Fx.Line: Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Squish: Instance.Squash(table,new Vector3(.75f,1.08f,1.1f),.4f); Sfx.Play(Sfx.Kind.Bubble); break;
            case Fx.Spread: Instance.Squash(table,new Vector3(1.25f,.9f,1.25f),.6f); Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Darken: HeatFx.On(item).SetChar(.35f); Smoke(top,6); break;
            case Fx.Dust: Dust(top,Hex("#57514E")); Sfx.Play(Sfx.Kind.Soft); break;
            case Fx.Foam: Bubbles(top,Color.white,14); Sfx.Play(Sfx.Kind.Bubble); break;
            case Fx.Flash: Flash(top,Hex("#FFD45C")); Sfx.Play(Sfx.Kind.Pop); break;
            case Fx.Drift: table.SlideBy(new Vector3(Random.Range(-1f,1f),0f,Random.Range(-1f,1f)).normalized*.3f); break;
        }
    }

    static Vector3 Flat(Vector3 value)
    {
        value.y=0f;
        return value.sqrMagnitude<.0001f ? Vector3.right : value;
    }

    public void Squash(TableItem table,Vector3 amount,float duration,int repeats=1) => StartCoroutine(SquashRoutine(table,amount,duration,repeats));

    IEnumerator SquashRoutine(TableItem table,Vector3 amount,float duration,int repeats)
    {
        for (float t=0f;t<1f;t+=Time.deltaTime/duration)
        {
            if (!table) yield break;
            float wave=Mathf.Sin(t*Mathf.PI*repeats)*(1f-t*.5f);
            table.Squash=Vector3.LerpUnclamped(Vector3.one,amount,wave);
            yield return null;
        }
        if (table) table.Squash=Vector3.one;
    }

    IEnumerator SpinOnce(TableItem table)
    {
        var start=table.transform.rotation;
        for (float t=0f;t<1f;t+=Time.deltaTime/.45f)
        {
            if (!table) yield break;
            table.transform.rotation=Quaternion.AngleAxis(360f*Mathf.SmoothStep(0f,1f,t),Vector3.up)*start;
            yield return null;
        }
        if (table) table.transform.rotation=start;
    }

    public IEnumerator GlowPulse(Item item,Color color,float duration)
    {
        var heat=HeatFx.On(item);
        heat.SetGlowColor(color);
        for (float t=0f;t<1f;t+=Time.deltaTime/duration)
        {
            if (!heat) yield break;
            heat.Glow=Mathf.Sin(t*Mathf.PI)*.9f;
            yield return null;
        }
        if (heat) heat.Glow=0f;
    }

    public static Color Hex(string value) => Elements.Hex(value);
}
