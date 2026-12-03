using System.Collections.Generic;
using UnityEngine;

// Data 18 unsur untuk kartu dan koleksi. Catatan diambil dari bagian 10 DESIGN_SYSTEM (cek fakta).
public class ElementInfo
{
    public string symbol;
    public string name;
    public int number;
    public string group;
    public Color color;
    public string found;
    public string note;
    public int package;
}

public static class Elements
{
    static readonly Color Nonmetal=Hex("#7FC8A9");
    static readonly Color Noble=Hex("#B49BE0");
    static readonly Color Alkali=Hex("#F2A65A");
    static readonly Color Earth=Hex("#F3D58A");
    static readonly Color Metalloid=Hex("#8FC1D9");
    static readonly Color Halogen=Hex("#C9DE6B");
    static readonly Color Metal=Hex("#B8C4CC");

    public static readonly ElementInfo[] All=
    {
        E("C","Karbon",6,"Nonlogam",Nonmetal,0,"Serbuk arang dari pisang yang dibakar.","Arang kaya karbon, tetapi bukan karbon murni."),
        E("H","Hidrogen",1,"Nonlogam",Nonmetal,0,"Air yang disetrum. Hidrogen keluar di capit hitam (−).","Di kenyataannya, elektrolisis air biasanya perlu elektrolit."),
        E("O","Oksigen",8,"Nonlogam",Nonmetal,0,"Air yang disetrum. Oksigen keluar di capit merah (+).","H₂ terbentuk di katode (−) dan O₂ di anode (+)."),
        E("Si","Silikon",14,"Metaloid",Metalloid,0,"Kaca gelas dilelehkan, lalu disetrum.","Prosesnya disederhanakan. Silikon dari kaca tidak mudah dipisahkan."),
        E("Na","Natrium",11,"Logam alkali",Alkali,0,"Butiran dari garam leleh yang disetrum, lalu dipotong.","Natrium yang baru dipotong mengilap, lalu cepat kusam di udara."),
        E("Cl","Klorin",17,"Halogen",Halogen,0,"Garam leleh disetrum sampai gas kuning kehijauan keluar.","Melelehkan garam saja tidak memisahkan Na dan Cl."),
        E("S","Belerang",16,"Nonlogam",Nonmetal,1,"Gas bau telur dari putih telur yang dibakar.","Gas bau telur adalah H₂S, yaitu senyawa yang mengandung belerang."),
        E("P","Fosfor",15,"Nonlogam",Nonmetal,1,"Serbuk merah dari kertas gosok korek api.","Bidang gesek korek berisi fosfor merah bersama bahan lain."),
        E("Mg","Magnesium",12,"Logam alkali tanah",Earth,1,"Percikan putih dari kembang api kawat.","Lapisan kembang api tidak selalu berisi magnesium."),
        E("F","Fluorin",9,"Halogen",Halogen,1,"Gas kuning pucat dari pasta gigi leleh yang disetrum.","Adegan fiktif. Fluorin asli dibuat dengan cara yang jauh berbeda."),
        E("Al","Aluminium",13,"Logam",Metal,1,"Fragmen kaleng soda yang catnya sudah hilang.","Kaleng memakai paduan aluminium, jadi fragmennya tidak murni."),
        E("B","Boron",5,"Metaloid",Metalloid,1,"Nyala hijau dari kerak sabun yang dibakar.","Nyala hijau boron bisa tertutup warna kuning natrium."),
        E("Li","Litium",3,"Logam alkali",Alkali,2,"Lembaran logam di dalam baterai kamera sekali pakai.","Kamera sekali pakai biasanya memakai baterai alkalin. Hanya baterai litium (Li/FeS₂) yang berisi logam litium. Jangan dibongkar di rumah."),
        E("Ne","Neon",10,"Gas mulia",Noble,2,"Lampu indikator kamera yang disetrum sampai menyala jingga.","Lampu neon asli perlu tegangan jauh lebih tinggi."),
        E("Ar","Argon",18,"Gas mulia",Noble,2,"Gas bohlam yang disetrum sampai menyala ungu.","Bohlam pijar bisa berisi campuran argon dan nitrogen."),
        E("He","Helium",2,"Gas mulia",Noble,2,"Gas balon yang disetrum sampai menyala.","Warna nyala gas terlihat pada tekanan rendah dan tegangan tinggi."),
        E("N","Nitrogen",7,"Nonlogam",Nonmetal,2,"Gas pesing dari pupuk, lalu disetrum.","Percikan listrik bisa memecah amonia menjadi N₂ dan H₂."),
        E("Be","Berilium",4,"Logam alkali tanah",Earth,2,"Lelehan zamrud yang disetrum.","Adegan fiktif. Zamrud memang mengandung berilium."),
    };

    static Dictionary<string,ElementInfo> bySymbol;

    public static ElementInfo Get(string symbol)
    {
        if (bySymbol==null)
        {
            bySymbol=new Dictionary<string,ElementInfo>();
            foreach (var info in All) bySymbol[info.symbol]=info;
        }
        return symbol!=null && bySymbol.TryGetValue(symbol,out var result) ? result : null;
    }

    public static List<ElementInfo> OfPackage(int package) => new List<ElementInfo>(System.Array.FindAll(All,e => e.package==package));

    static ElementInfo E(string symbol,string name,int number,string group,Color color,int package,string found,string note) =>
        new ElementInfo { symbol=symbol,name=name,number=number,group=group,color=color,package=package,found=found,note=note };

    public static Color Hex(string value)
    {
        ColorUtility.TryParseHtmlString(value,out var color);
        return color;
    }
}
