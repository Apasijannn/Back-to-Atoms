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

    // Package yang dimainkan saat scene Gameplay dibuka.
    public static int SelectedPackage { get; set; }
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

    public static int FoundIn(int package)
    {
        int count=0;
        foreach (var info in Elements.OfPackage(package)) if (Has(info.symbol)) count++;
        return count;
    }

    public static bool Done(int package) => PlayerPrefs.GetInt(DoneKey+package,0)==1;

    public static void SetDone(int package)
    {
        PlayerPrefs.SetInt(DoneKey+package,1);
        PlayerPrefs.Save();
    }

    // Package pertama yang belum selesai, untuk tombol Main.
    public static int NextPackage()
    {
        for (int i=0;i<Catalog.Packages.Length;i++) if (!Done(i)) return i;
        return 0;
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
    }
}
