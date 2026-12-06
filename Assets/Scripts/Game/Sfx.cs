using UnityEngine;

// Suara efek dan musik. Klip dipasang oleh scene builder. Semua suara dibuat lewat kode (Tools/generate_sfx.py).
public class Sfx : MonoBehaviour
{
    public enum Kind { Soft, Clink, Pop, Bubble, Zap, Sizzle, Chime, Knife, Blender, Torch, Discover, Click, Open, Whoosh, OpenPeriodic, MenuHover }

    public static Sfx Instance { get; private set; }

    const float MusicMaxGain=.5f;
    const float LoopGain=.55f;
    const float MinVolumeDb=-40f;

    public AudioClip soft, clink, pop, bubble, zap, sizzle, chime, knife, blender, torch, discover, click, open, whoosh, openPeriodic, menuHover;
    public AudioClip music;

    AudioSource effects;
    AudioSource musicSource;
    float lastPlay;

    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("atoms.music",.55f);
        set { PlayerPrefs.SetFloat("atoms.music",value); if (Instance) Instance.musicSource.volume=VolumeGain(value)*MusicMaxGain; }
    }

    public static float EffectVolume
    {
        get => PlayerPrefs.GetFloat("atoms.sfx",.8f);
        set
        {
            PlayerPrefs.SetFloat("atoms.sfx",value);
            if (Instance) Instance.ApplyEffectGain(VolumeGain(value));
        }
    }

    // Posisi slider merata dalam dB; AudioSource memakai gain linear.
    static float VolumeGain(float value) => value<=0f ? 0f : Mathf.Pow(10f,Mathf.Lerp(MinVolumeDb,0f,value)/20f);

    void ApplyEffectGain(float gain)
    {
        effects.volume=gain;
        foreach (var source in loops.Values) source.volume=gain*LoopGain;
    }

    void Awake()
    {
        if (Instance && Instance!=this)
        {
            Destroy(gameObject);
            return;
        }
        Instance=this;
        DontDestroyOnLoad(gameObject);
        effects=gameObject.AddComponent<AudioSource>();
        effects.playOnAwake=false;
        effects.volume=VolumeGain(EffectVolume);
        musicSource=gameObject.AddComponent<AudioSource>();
        musicSource.loop=true;
        musicSource.volume=VolumeGain(MusicVolume)*MusicMaxGain;
        musicSource.clip=music;
        if (music) musicSource.Play();
    }

    AudioClip Clip(Kind kind) => kind switch
    {
        Kind.Soft => soft, Kind.Clink => clink, Kind.Pop => pop, Kind.Bubble => bubble, Kind.Zap => zap,
        Kind.Sizzle => sizzle, Kind.Chime => chime, Kind.Knife => knife, Kind.Blender => blender, Kind.Torch => torch,
        Kind.Discover => discover, Kind.Click => click, Kind.Open => open, Kind.OpenPeriodic => openPeriodic, Kind.MenuHover => menuHover, _ => whoosh,
    };

    public static void Play(Kind kind,float volume=1f)
    {
        if (!Instance) return;
        var clip=Instance.Clip(kind);
        if (!clip) return;
        // Suara yang sama tidak bertumpuk dalam satu frame.
        if (Time.unscaledTime-Instance.lastPlay<.02f && kind==Kind.Soft) return;
        Instance.lastPlay=Time.unscaledTime;
        Instance.effects.pitch=Random.Range(.94f,1.06f);
        Instance.effects.PlayOneShot(clip,volume);
    }

    readonly System.Collections.Generic.Dictionary<Kind,AudioSource> loops=new System.Collections.Generic.Dictionary<Kind,AudioSource>();

    // Suara yang berulang selama alat dipakai, misalnya blowtorch dan blender.
    public static void Loop(Kind kind,bool on)
    {
        if (!Instance) return;
        if (!Instance.loops.TryGetValue(kind,out var source))
        {
            if (!on) return;
            source=Instance.gameObject.AddComponent<AudioSource>();
            source.loop=true;
            source.playOnAwake=false;
            source.clip=Instance.Clip(kind);
            source.volume=Instance.effects.volume*LoopGain;
            Instance.loops[kind]=source;
        }
        if (on && !source.isPlaying)
            source.Play();
        else if (!on && source.isPlaying) source.Stop();
    }
}
