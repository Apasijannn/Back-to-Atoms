using UnityEngine;

public static class SaveSystem
{
    public static int UnlockedLevel => PlayerPrefs.GetInt("urai_unlocked_level",1);
    public static void Unlock(int level)
    {
        if (level > UnlockedLevel) { PlayerPrefs.SetInt("urai_unlocked_level",level); PlayerPrefs.Save(); }
    }
    public static bool Found(int level,string element) => PlayerPrefs.GetInt("urai_found_" + level + "_" + element,0) == 1;
    public static void SetFound(int level,string element)
    {
        PlayerPrefs.SetInt("urai_found_" + level + "_" + element,1);
        PlayerPrefs.Save();
    }
    public static float MusicVolume
    {
        get => PlayerPrefs.GetFloat("urai_music_volume",.7f);
        set { PlayerPrefs.SetFloat("urai_music_volume",value); PlayerPrefs.Save(); }
    }
    public static float SfxVolume
    {
        get => PlayerPrefs.GetFloat("urai_sfx_volume",.8f);
        set { PlayerPrefs.SetFloat("urai_sfx_volume",value); PlayerPrefs.Save(); }
    }
}
