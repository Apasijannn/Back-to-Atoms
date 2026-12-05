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
        E("C","Carbon",6,"Nonmetal",Nonmetal,0,"Charcoal powder from a charred banana.","Charcoal contains a lot of carbon along with other substances."),
        E("H","Hydrogen",1,"Nonmetal",Nonmetal,0,"The Battery separates water. Hydrogen forms at the black clip (−).","Water electrolysis usually requires an electrolyte."),
        E("O","Oxygen",8,"Nonmetal",Nonmetal,0,"The Battery separates water. Oxygen forms at the red clip (+).","H₂ forms at the cathode (−) and O₂ at the anode (+)."),
        E("Si","Silicon",14,"Metalloid",Metalloid,0,"A drinking glass is melted and treated with the Battery.","The game simplifies this process. Separating silicon from glass takes more work."),
        E("Na","Sodium",11,"Alkali metal",Alkali,0,"Granules from molten salt treated with the Battery, then cut with the Knife.","Freshly cut sodium shines and quickly tarnishes in air."),
        E("Cl","Chlorine",17,"Halogen",Halogen,0,"The Battery makes molten salt release a yellow-green gas.","Melting salt alone does not produce sodium metal and chlorine gas."),
        E("S","Sulfur",16,"Nonmetal",Nonmetal,1,"Rotten-egg gas from charred egg white.","The rotten-egg smell comes from H₂S, a compound containing sulfur."),
        E("P","Phosphorus",15,"Nonmetal",Nonmetal,1,"Red powder from a matchbox striker strip.","A matchbox striker strip includes red phosphorus and other ingredients."),
        E("Mg","Magnesium",12,"Alkaline earth metal",Earth,1,"White sparks from a sparkler.","Some sparkler coatings contain magnesium."),
        E("F","Fluorine",9,"Halogen",Halogen,1,"Pale yellow gas from molten toothpaste treated with the Battery.","This reaction is fictional. Real fluorine production uses a very different process."),
        E("Al","Aluminium",13,"Metal",Metal,1,"Fragments of a soda can with the paint removed.","Soda cans use an aluminium alloy, so the fragments contain other elements too."),
        E("B","Boron",5,"Metalloid",Metalloid,1,"A green flame from heated soap residue.","Sodium's yellow flame can mask boron's green flame."),
        E("Li","Lithium",3,"Alkali metal",Alkali,2,"A metal sheet inside a disposable camera battery.","Disposable cameras usually use alkaline batteries. Lithium (Li/FeS₂) batteries contain lithium metal. Leave batteries intact at home."),
        E("Ne","Neon",10,"Noble gas",Noble,2,"A camera indicator light that glows orange when powered by the Battery.","Real neon lamps need much higher voltage."),
        E("Ar","Argon",18,"Noble gas",Noble,2,"Light bulb gas that glows purple when powered by the Battery.","An incandescent bulb can contain a mixture of argon and nitrogen."),
        E("He","Helium",2,"Noble gas",Noble,2,"Balloon gas that glows when powered by the Battery.","A gas can glow with a characteristic color under low pressure and high voltage."),
        E("N","Nitrogen",7,"Nonmetal",Nonmetal,2,"Pungent gas from fertilizer, then treated with the Battery.","An electrical spark can split ammonia into N₂ and H₂."),
        E("Be","Beryllium",4,"Alkaline earth metal",Earth,2,"Molten emerald treated with the Battery.","This reaction is fictional. Emeralds do contain beryllium."),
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
