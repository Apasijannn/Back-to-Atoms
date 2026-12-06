using System.Collections.Generic;
using UnityEngine;

// Progres pemain: satu koleksi unsur untuk semua package (DESIGN_SYSTEM 2.2).
public static class Progress
{
    const string FoundKey="atoms.found";
    const string DoneKey="atoms.done.";
    const string WarningKey="atoms.warning";
    const string TutorialKey="atoms.tutorial";
    public const int MenuScene=0;
    public const int GameplayScene=1;
    public const int TutorialScene=2;

    static HashSet<string> found;

    public static bool ReplayTutorial { get; set; }

    public static HashSet<string> Found
    {
        get
        {
            if (found!=null) return found;
            found=new HashSet<string>();
            foreach (var symbol in PlayerPrefs.GetString(FoundKey,"").Split(','))
                if (symbol.Length>0) found.Add(symbol);
            return found;
        }
    }

    public static bool Has(string symbol) => Found.Contains(symbol);

    public static void Add(string symbol)
    {
        if (!Found.Add(symbol)) return;
        PlayerPrefs.SetString(FoundKey,string.Join(",",Found));
        PlayerPrefs.Save();
    }

    public static bool WarningSeen
    {
        get => PlayerPrefs.GetInt(WarningKey,0)==1;
        set { PlayerPrefs.SetInt(WarningKey,value ? 1 : 0); PlayerPrefs.Save(); }
    }

    // Tutorial dibuka sekali saat pemain pertama kali menekan Mulai main.
    public static bool TutorialDone
    {
        get => PlayerPrefs.GetInt(TutorialKey,0)==1;
        set { PlayerPrefs.SetInt(TutorialKey,value ? 1 : 0); PlayerPrefs.Save(); }
    }

    public static void ResetAll()
    {
        PlayerPrefs.DeleteKey(FoundKey);
        PlayerPrefs.DeleteKey(TutorialKey);
        for (int i=0;i<Catalog.Packages.Length;i++) PlayerPrefs.DeleteKey(DoneKey+i);
        PlayerPrefs.Save();
        found=null;
        ReplayTutorial=false;
    }
}
