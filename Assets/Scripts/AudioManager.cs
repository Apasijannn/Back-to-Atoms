using UnityEngine;

public class AudioManager : MonoBehaviour
{
    public AudioSource sfxSource, musicSource;
    public AudioClip knife, blender, torch, battery, discovered;
    public void PlayTool(string id)
    {
        var clip=id=="knife" ? knife : id=="blender" ? blender : id=="torch" ? torch : battery;
        Play(clip);
    }
    public void PlayDiscovered(ElementCardDef _) { Play(discovered); }
    void Play(AudioClip clip)
    {
        if (clip && sfxSource) { sfxSource.volume=SaveSystem.SfxVolume; sfxSource.PlayOneShot(clip); }
    }
    void Update() { if (musicSource) musicSource.volume=SaveSystem.MusicVolume; }
}
