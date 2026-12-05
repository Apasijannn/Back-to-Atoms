using System;
using System.Collections.Generic;
using UnityEngine;

public enum ToolType { Hand, Knife, Torch, Battery, Blender }

// Jenis barang (DESIGN_SYSTEM 3.2). Dipakai kalau barang tidak punya resep khusus.
public enum Kind { Makanan, Kering, Keras, Logam, Komponen, Serbuk, Cairan, Gas, Sisa }

// Bentuk tampilan barang. Dipakai blender dan pembuat prefab.
public enum Form { Solid, Powder, Slurry, Liquid, Fragments, Gas, Flame, Puddle }

// Perubahan yang terjadi pada barang.
public enum Change
{
    None,   // hanya respons visual
    Open,   // dibuka, lalu bagian-bagiannya keluar
    Cut,    // dipotong pisau, lalu diganti hasil
    Slice,  // dibelah lewat kode, potongannya tetap barang yang sama
    Swap,   // diganti di tempat. Untuk blowtorch, dipanaskan dulu sampai penuh
    Char,   // gosong pelan-pelan, mesh tetap sama
    Melt,   // mengecil, lalu genangan membesar
    Thaw,   // es di dalam gelas mencair
    Boil,   // air di dalam gelas habis
    Ash,    // terbakar menjadi abu
    Flare,  // menyala sebentar, lalu berubah
    Split,  // disetrum, lalu terpisah di kedua capit
    Reject, // ditolak blender
}

// Respons visual kecil (tanda ~ di DESIGN_SYSTEM).
public enum Fx { None, Wobble, Clink, Bounce, Shift, Ripple, Zap, Sparks, Glint, Glow, Ember, Steam, Bubble, Spin, Deflect, Line, Squish, Spread, Darken, Dust, Foam, Flash, Drift }

public class Outcome
{
    public Change change;
    public Fx fx;
    public string[] results=Array.Empty<string>();
    // Hasil di capit hitam (−) dan merah (+) untuk Split.
    public string minus;
    public string plus;
    // Barang ini berubah menjadi id lain di tempat yang sama.
    public string becomes;
    public string message;
    // Hasil memakai warna barang asal, misalnya serbuk atau bubur umum.
    public bool tint;

    public bool Transforms => change!=Change.None && change!=Change.Reject;

    public IEnumerable<string> Products()
    {
        foreach (var id in results) yield return id;
        if (minus!=null) yield return minus;
        if (plus!=null) yield return plus;
        if (becomes!=null) yield return becomes;
    }
}

public class ItemDef
{
    public string id;
    public string name;
    public Kind kind;
    public Form form;
    public Color color;
    public string element;
    // Gas atau nyala hasil akhir: muncul, memberi kartu, lalu hilang sendiri.
    public bool fleeting;
    // Terlalu besar untuk blender.
    public bool big;
    public float size=1f;
    public readonly Dictionary<ToolType,Outcome> rules=new Dictionary<ToolType,Outcome>();

    public ItemDef On(ToolType tool,Outcome outcome) { rules[tool]=outcome; return this; }
    public ItemDef Element(string symbol) { element=symbol; return this; }
    public ItemDef Big() { big=true; return this; }
    public ItemDef Size(float value) { size=value; return this; }
}

public static partial class Catalog
{
    public const float HeatTime=1.6f;

    static readonly Dictionary<string,ItemDef> defs=new Dictionary<string,ItemDef>();
    public static IEnumerable<ItemDef> All
    {
        get
        {
            if (defs.Count==0) Build();
            return defs.Values;
        }
    }

    public static readonly string[][] Packages=
    {
        new[] { "pisang","segelas_es","garam" },
        new[] { "telur","korek","kembang_api","pasta_gigi","kaleng_soda","sabun" },
        new[] { "kamera","bohlam","balon","pupuk","zamrud" },
    };

    // Barang yang dikirim ulang kalau unsurnya tidak bisa didapat lagi (bagian 2.3).
    static readonly Dictionary<string,string> resend=new Dictionary<string,string>
    {
        {"Li","baterai_kamera"},{"Ne","lampu_indikator"},{"Ar","bohlam"},
    };

    public static ItemDef Get(string id)
    {
        if (defs.Count==0) Build();
        return id!=null && defs.TryGetValue(id,out var def) ? def : null;
    }

    public static bool Exists(string id) => Get(id)!=null;

    static ItemDef D(string id,string name,Kind kind,Form form,string color)
    {
        var def=new ItemDef { id=id,name=name,kind=kind,form=form,color=Elements.Hex(color) };
        defs[id]=def;
        return def;
    }

    // ---------- Bentuk singkat untuk Outcome ----------
    static Outcome R(Fx fx,string message=null) => new Outcome { fx=fx,message=message };
    static Outcome Open(params string[] results) => new Outcome { change=Change.Open,fx=Fx.Bounce,results=results };
    static Outcome Cut(params string[] results) => new Outcome { change=Change.Cut,fx=Fx.Line,results=results };
    static Outcome Slice() => new Outcome { change=Change.Slice,fx=Fx.Line };
    static Outcome Into(string id) => new Outcome { change=Change.Swap,becomes=id };
    static Outcome Heat(string id,Fx fx=Fx.Glow,params string[] extra) => new Outcome { change=Change.Swap,fx=fx,becomes=id,results=extra };
    static Outcome Char(string id,params string[] extra) => new Outcome { change=Change.Char,fx=Fx.Ember,becomes=id,results=extra };
    static Outcome Melt(string id) => new Outcome { change=Change.Melt,fx=Fx.Glow,results=new[] { id } };
    static Outcome Ash() => new Outcome { change=Change.Ash,fx=Fx.Ember,becomes="abu" };
    static Outcome Flare(string becomes,params string[] results) => new Outcome { change=Change.Flare,fx=Fx.Flash,becomes=becomes,results=results };
    static Outcome Split(string minus,string plus,string becomes=null) => new Outcome { change=Change.Split,fx=Fx.Zap,minus=minus,plus=plus,becomes=becomes };
    static Outcome Reject(string message) => new Outcome { change=Change.Reject,fx=Fx.Wobble,message=message };
    static Outcome Generic(string id) => new Outcome { change=Change.Swap,becomes=id,tint=true };

    // Aturan per jenis barang (bagian 3.2). Resep khusus selalu didahulukan.
    public static Outcome Rule(ItemDef def,ToolType tool)
    {
        if (def.rules.TryGetValue(tool,out var outcome)) return outcome;
        if (tool==ToolType.Blender && def.big) return Reject("This item is too big for the Blender");
        switch (def.kind)
        {
            case Kind.Makanan:
                return tool==ToolType.Hand ? R(Fx.Wobble) : tool==ToolType.Knife ? Slice() : tool==ToolType.Blender ? Generic("bubur") :
                    tool==ToolType.Torch ? Ash() : R(Fx.Zap);
            case Kind.Kering:
                return tool==ToolType.Hand ? R(Fx.Wobble) : tool==ToolType.Knife ? Generic("fragmen") : tool==ToolType.Blender ? Generic("fragmen") :
                    tool==ToolType.Torch ? Ash() : R(Fx.Zap);
            case Kind.Keras:
                return tool==ToolType.Hand ? R(Fx.Clink) : tool==ToolType.Knife ? R(Fx.Deflect) : tool==ToolType.Blender ? Generic("serbuk") :
                    tool==ToolType.Torch ? R(Fx.Glow) : R(Fx.Zap);
            case Kind.Logam:
                return tool==ToolType.Hand ? R(Fx.Clink) : tool==ToolType.Knife ? R(Fx.Deflect) : tool==ToolType.Blender ? Generic("fragmen") :
                    tool==ToolType.Torch ? R(Fx.Glow) : R(Fx.Sparks);
            case Kind.Komponen:
                return tool==ToolType.Hand || tool==ToolType.Knife ? R(Fx.Wobble) : tool==ToolType.Blender ? Generic("fragmen") :
                    tool==ToolType.Torch ? R(Fx.Darken) : R(Fx.Zap);
            case Kind.Serbuk:
                return tool==ToolType.Hand ? R(Fx.Shift) : tool==ToolType.Knife ? R(Fx.Line) : tool==ToolType.Blender ? R(Fx.Spin) :
                    tool==ToolType.Torch ? R(Fx.Glow) : R(Fx.Bubble);
            case Kind.Cairan:
                return tool==ToolType.Hand ? R(Fx.Ripple) : tool==ToolType.Knife ? R(Fx.Squish) : tool==ToolType.Blender ? R(Fx.Spin) :
                    tool==ToolType.Torch ? (def.form==Form.Slurry ? Ash() : R(Fx.Bubble)) : R(Fx.Bubble);
            case Kind.Gas:
                return tool==ToolType.Hand ? R(Fx.Spread) : tool==ToolType.Knife ? R(Fx.Squish) : tool==ToolType.Blender ? Reject("The Blender can't process gas") :
                    tool==ToolType.Torch ? R(Fx.Drift) : R(Fx.Glint);
            default:
                return tool==ToolType.Hand || tool==ToolType.Knife ? R(Fx.Shift) : tool==ToolType.Blender ? R(Fx.Spin) :
                    tool==ToolType.Torch ? R(Fx.Ember) : R(Fx.Sparks);
        }
    }

    // ---------- Jangkauan unsur ----------
    static Dictionary<string,HashSet<string>> reach;

    // Unsur yang masih bisa didapat dari barang ini, termasuk unsurnya sendiri.
    public static HashSet<string> Reach(string id)
    {
        if (reach==null) BuildReach();
        return reach.TryGetValue(id,out var set) ? set : new HashSet<string>();
    }

    static void BuildReach()
    {
        Get("pisang");
        reach=new Dictionary<string,HashSet<string>>();
        foreach (var def in defs.Values) reach[def.id]=new HashSet<string>();
        bool changed=true;
        while (changed)
        {
            changed=false;
            foreach (var def in defs.Values)
            {
                var set=reach[def.id];
                if (def.element!=null && set.Add(def.element)) changed=true;
                foreach (ToolType tool in Enum.GetValues(typeof(ToolType)))
                    foreach (var product in Rule(def,tool).Products())
                        if (reach.TryGetValue(product,out var next))
                            foreach (var element in next)
                                if (set.Add(element)) changed=true;
            }
        }
    }

    // Barang yang dikirim ulang untuk unsur ini dalam satu package.
    public static string ResendFor(string element,int package)
    {
        if (resend.TryGetValue(element,out var id)) return id;
        foreach (var item in Packages[package]) if (Reach(item).Contains(element)) return item;
        return null;
    }
}
