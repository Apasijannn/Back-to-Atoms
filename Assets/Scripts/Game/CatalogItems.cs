using static ToolType;

// Isi semua package (DESIGN_SYSTEM bagian 4 dan 5). Tanda ~ di dokumen menjadi R(Fx...).
public static partial class Catalog
{
    static void Build()
    {
        // ---------- Hasil umum ----------
        D("bubur","Slurry",Kind.Cairan,Form.Slurry,"#E9C46A");
        D("serbuk","Powder",Kind.Serbuk,Form.Powder,"#D8D2C8");
        D("fragmen","Fragments",Kind.Sisa,Form.Fragments,"#B9B4AE");
        D("abu","Ash",Kind.Sisa,Form.Solid,"#6E6A68");

        // ---------- Package 1: C, H, O, Si, Na, Cl ----------
        D("pisang","Banana",Kind.Makanan,Form.Solid,"#F2CF5B")
            .On(Hand,Open("daging_pisang","kulit_pisang")).On(Knife,Open("daging_pisang","kulit_pisang"))
            .On(Blender,Into("bubur_pisang")).On(Torch,Char("arang_pisang"));
        D("daging_pisang","Banana flesh",Kind.Makanan,Form.Solid,"#FFF0BD")
            .On(Blender,Into("bubur_pisang")).On(Torch,Char("arang_daging"));
        D("kulit_pisang","Banana peel",Kind.Makanan,Form.Solid,"#F2CF5B")
            .On(Blender,Into("bubur_pisang")).On(Torch,Char("arang_kulit"));
        foreach (var (id,name) in new[] { ("arang_pisang","Banana charcoal"),("arang_daging","Banana flesh charcoal"),("arang_kulit","Banana peel charcoal") })
            D(id,name,Kind.Sisa,Form.Solid,"#3B3634")
                .On(Hand,R(Fx.Dust)).On(Knife,R(Fx.Deflect)).On(Blender,Into("serbuk_arang")).On(Torch,R(Fx.Ember)).On(Battery,R(Fx.Sparks));
        D("serbuk_arang","Charcoal powder",Kind.Serbuk,Form.Powder,"#3A3532").Element("C");
        D("bubur_pisang","Banana slurry",Kind.Cairan,Form.Slurry,"#EBCB72");

        D("segelas_es","Glass of ice",Kind.Keras,Form.Solid,"#DDF2F7")
            .On(Hand,R(Fx.Clink)).On(Knife,R(Fx.Wobble)).On(Blender,Reject("A glass with ice can't go in the Blender"))
            .On(Torch,new Outcome { change=Change.Thaw,fx=Fx.Steam,becomes="segelas_air" }).On(Battery,R(Fx.Glint));
        D("segelas_air","Glass of water",Kind.Cairan,Form.Solid,"#9FD3E6")
            .On(Hand,R(Fx.Ripple)).On(Knife,R(Fx.Ripple)).On(Blender,Reject("A glass with water can't go in the Blender"))
            .On(Torch,new Outcome { change=Change.Boil,fx=Fx.Steam,becomes="gelas_kosong" })
            .On(Battery,Split("gas_hidrogen","gas_oksigen","gelas_kosong"));
        D("gelas_kosong","Empty glass",Kind.Keras,Form.Solid,"#E4F4F7").On(Blender,Into("serbuk_kaca"));
        D("serbuk_kaca","Glass powder",Kind.Serbuk,Form.Powder,"#D6EEF2").On(Torch,Heat("kaca_cair"));
        D("kaca_cair","Molten glass",Kind.Cairan,Form.Liquid,"#FF9B4A")
            .On(Hand,R(Fx.Wobble)).On(Torch,R(Fx.Glow)).On(Battery,Split("butiran_silikon","gas_oksigen"));
        D("butiran_silikon","Silicon granules",Kind.Keras,Form.Solid,"#7D8C99").Element("Si");

        D("garam","Salt cube",Kind.Keras,Form.Solid,"#FAFAF7")
            .On(Hand,R(Fx.Wobble)).On(Blender,Into("serbuk_garam")).On(Torch,Melt("garam_leleh"));
        D("serbuk_garam","Salt powder",Kind.Serbuk,Form.Powder,"#F4F4F0").On(Torch,Heat("garam_leleh_wadah"));
        foreach (var (id,form) in new[] { ("garam_leleh",Form.Puddle),("garam_leleh_wadah",Form.Liquid) })
            D(id,"Molten salt",Kind.Cairan,form,"#FFC983")
                .On(Hand,R(Fx.Wobble)).On(Battery,Split("butiran_natrium","gas_klorin"));
        D("butiran_natrium","Sodium granules",Kind.Sisa,Form.Solid,"#C9C3B4")
            .On(Knife,Cut("natrium_mengilap")).On(Torch,R(Fx.Flash));
        D("natrium_mengilap","Shiny sodium",Kind.Logam,Form.Solid,"#E8EEF2").Element("Na").On(Hand,R(Fx.Glint));

        Gas("gas_hidrogen","Hydrogen gas","#E8F1FF","H");
        Gas("gas_oksigen","Oxygen gas","#CFEFFF","O");
        Gas("gas_klorin","Chlorine gas","#C9DE6B","Cl");

        // ---------- Package 2: S, P, Mg, F, Al, B ----------
        D("telur","Egg",Kind.Makanan,Form.Solid,"#F4E3C8")
            .On(Knife,R(Fx.Wobble)).On(Blender,Into("bubur_telur")).On(Torch,Heat("telur_matang",Fx.Glow));
        D("telur_matang","Cooked egg",Kind.Makanan,Form.Solid,"#EEDCBC")
            .On(Hand,Open("telur_kupas","cangkang")).On(Knife,Open("telur_kupas","cangkang"))
            .On(Blender,Into("bubur_telur")).On(Torch,R(Fx.Darken));
        D("telur_kupas","Peeled egg",Kind.Makanan,Form.Solid,"#FBF8F0")
            .On(Hand,R(Fx.Bounce)).On(Knife,Cut("telur_belah")).On(Blender,Into("bubur_telur"))
            .On(Torch,Char("telur_gosong","gas_belerang"));
        // Pisau berhenti setelah satu belahan. Pakai tangan untuk memisahkan kedua potongan kuning.
        D("telur_belah","Halved egg",Kind.Makanan,Form.Solid,"#FBF8F0")
            .On(Hand,Open("putih_telur","kuning_telur","putih_telur","kuning_telur")).On(Knife,R(Fx.Wobble,"This egg is already cut into halves."))
            .On(Blender,Into("bubur_telur")).On(Torch,Char("putih_telur_gosong","gas_belerang"));
        D("putih_telur","Egg white",Kind.Makanan,Form.Solid,"#FBF8F0")
            .On(Hand,R(Fx.Bounce)).On(Knife,R(Fx.Wobble,"This egg white can't be cut any further.")).On(Blender,Into("bubur_telur")).On(Torch,Char("putih_telur_gosong","gas_belerang"));
        D("kuning_telur","Egg yolk",Kind.Makanan,Form.Solid,"#F6C343").On(Knife,R(Fx.Wobble,"This yolk can't be cut any further.")).On(Blender,Into("bubur_telur"));
        D("telur_gosong","Charred egg",Kind.Sisa,Form.Solid,"#4A3F37");
        D("putih_telur_gosong","Charred egg white",Kind.Sisa,Form.Solid,"#4A3F37");
        D("cangkang","Eggshell",Kind.Keras,Form.Solid,"#F0E2CB");
        D("bubur_telur","Egg slurry",Kind.Cairan,Form.Slurry,"#F2D486");
        Gas("gas_belerang","Rotten-egg gas","#E6E29A","S");

        D("korek","Matchbox",Kind.Komponen,Form.Solid,"#D9635B")
            .On(Hand,Open("bungkus_korek","batang_korek")).On(Knife,Open("bungkus_korek","batang_korek"));
        D("bungkus_korek","Matchbox sleeve",Kind.Kering,Form.Solid,"#D9635B")
            .On(Hand,R(Fx.Wobble)).On(Knife,Cut("kertas_gosok","kertas_bungkus"));
        D("kertas_gosok","Striker strip",Kind.Kering,Form.Solid,"#7A4A3A").On(Blender,Into("serbuk_merah"));
        D("kertas_bungkus","Wrapping paper",Kind.Kering,Form.Solid,"#E9D7B6");
        D("batang_korek","Matches",Kind.Kering,Form.Solid,"#E2C08A").On(Hand,R(Fx.Shift)).On(Torch,Flare("abu"));
        D("serbuk_merah","Red powder",Kind.Serbuk,Form.Powder,"#B5473A").Element("P");

        D("kembang_api","Sparkler",Kind.Logam,Form.Solid,"#8F969B")
            .On(Hand,R(Fx.Wobble)).On(Knife,R(Fx.Wobble)).On(Blender,R(Fx.Spin)).On(Torch,Flare("kawat_sisa","percikan_putih")).On(Battery,R(Fx.Zap));
        D("kawat_sisa","Spent wire",Kind.Logam,Form.Solid,"#5C6266");
        Flame("percikan_putih","White sparks","#FFFFFF","Mg");

        D("pasta_gigi","Toothpaste tube",Kind.Komponen,Form.Solid,"#7FC8E8")
            .On(Hand,Open("pasta","tube_kosong")).On(Knife,Open("pasta","tube_kosong"));
        D("pasta","Toothpaste",Kind.Cairan,Form.Slurry,"#F4FBFF")
            .On(Hand,R(Fx.Wobble)).On(Torch,Heat("pasta_kering")).On(Battery,R(Fx.Zap));
        D("pasta_kering","Dried toothpaste",Kind.Keras,Form.Solid,"#E9EEF0")
            .On(Hand,R(Fx.Wobble)).On(Blender,Into("serbuk_pasta")).On(Torch,Melt("pasta_leleh"));
        D("serbuk_pasta","Toothpaste powder",Kind.Serbuk,Form.Powder,"#EEF2F4").On(Torch,Heat("pasta_leleh_wadah"));
        foreach (var (id,form) in new[] { ("pasta_leleh",Form.Puddle),("pasta_leleh_wadah",Form.Liquid) })
            D(id,"Molten toothpaste",Kind.Cairan,form,"#E2F0F7").On(Hand,R(Fx.Wobble)).On(Battery,Split(null,"gas_fluorin"));
        D("tube_kosong","Empty tube",Kind.Kering,Form.Solid,"#7FC8E8");
        Gas("gas_fluorin","Pale yellow gas","#F1EE9A","F");

        D("kaleng_soda","Soda can",Kind.Logam,Form.Solid,"#D9635B").Big()
            .On(Knife,Cut("potongan_kaleng","potongan_kaleng")).On(Torch,Heat("kaleng_tanpa_cat",Fx.Glint));
        D("kaleng_tanpa_cat","Unpainted can",Kind.Logam,Form.Solid,"#C9D2D6").Big()
            .On(Knife,Cut("potongan_tanpa_cat","potongan_tanpa_cat")).On(Torch,R(Fx.Glint));
        D("potongan_kaleng","Can pieces",Kind.Logam,Form.Solid,"#D9635B")
            .On(Blender,Into("fragmen_kaleng_cat")).On(Torch,Heat("potongan_tanpa_cat",Fx.Glint));
        D("potongan_tanpa_cat","Unpainted can pieces",Kind.Logam,Form.Solid,"#C9D2D6")
            .On(Blender,Into("fragmen_aluminium")).On(Torch,R(Fx.Glint));
        D("fragmen_kaleng_cat","Painted can fragments",Kind.Sisa,Form.Fragments,"#D9635B").On(Torch,Heat("fragmen_aluminium",Fx.Glint));
        D("fragmen_aluminium","Aluminium fragments",Kind.Logam,Form.Fragments,"#CBD4D8").Element("Al").On(Blender,R(Fx.Spin));

        D("sabun","Laundry soap",Kind.Kering,Form.Solid,"#9ED9C3")
            .On(Hand,R(Fx.Foam)).On(Knife,Cut("fragmen_sabun")).On(Blender,Into("serbuk_sabun")).On(Torch,R(Fx.Glint));
        D("fragmen_sabun","Soap fragments",Kind.Sisa,Form.Fragments,"#9ED9C3").On(Blender,Into("serbuk_sabun")).On(Torch,R(Fx.Glint));
        D("serbuk_sabun","Soap powder",Kind.Serbuk,Form.Powder,"#CDEDE1").On(Torch,Heat("kerak_putih"));
        D("kerak_putih","White residue",Kind.Serbuk,Form.Liquid,"#F4F1EA").On(Torch,Flare(null,"nyala_hijau"));
        Flame("nyala_hijau","Green flame","#62E08A","B");

        // ---------- Package 3: Li, Ne, Ar, He, N, Be ----------
        D("kamera","Disposable camera",Kind.Komponen,Form.Solid,"#E9E4DA").Big()
            .On(Hand,Open("rangka_kamera","lampu_indikator","baterai_kamera"))
            .On(Knife,Open("rangka_kamera","lampu_indikator","baterai_kamera")).On(Battery,R(Fx.Flash));
        D("rangka_kamera","Camera housing",Kind.Keras,Form.Solid,"#E9E4DA").Big();
        D("baterai_kamera","Camera battery",Kind.Komponen,Form.Solid,"#C9D2D6")
            .On(Hand,Open("cangkang_baterai","lembaran_litium")).On(Knife,Open("cangkang_baterai","lembaran_litium")).On(Battery,R(Fx.Sparks));
        D("cangkang_baterai","Battery casing",Kind.Logam,Form.Solid,"#AEB9BD");
        D("lembaran_litium","Lithium sheet",Kind.Logam,Form.Solid,"#D7DDE0").Element("Li");
        D("lampu_indikator","Indicator light",Kind.Keras,Form.Solid,"#F7C9A8").On(Battery,Into("indikator_menyala"));
        D("indikator_menyala","Glowing indicator light",Kind.Keras,Form.Solid,"#FF8A3D").Element("Ne");
        D("bohlam","Light bulb",Kind.Komponen,Form.Solid,"#F4F8FA")
            .On(Hand,Open("kaca_bohlam","filamen","gas_bohlam")).On(Knife,Open("kaca_bohlam","filamen","gas_bohlam"))
            .On(Torch,R(Fx.Glow)).On(Battery,R(Fx.Flash));
        D("kaca_bohlam","Bulb glass",Kind.Keras,Form.Solid,"#E4F4F7");
        D("filamen","Base and filament",Kind.Logam,Form.Solid,"#B8A16A");
        ProcessGas("gas_bohlam","Bulb gas","#DCD3F2").On(Battery,Into("nyala_ungu"));
        Flame("nyala_ungu","Purple glow","#A67CF0","Ar");

        D("balon","Balloon",Kind.Kering,Form.Solid,"#E5544B").Big()
            .On(Hand,R(Fx.Bounce)).On(Knife,Open("karet_balon","gas_balon")).On(Torch,Open("karet_balon","gas_balon")).On(Battery,R(Fx.Dust));
        D("karet_balon","Balloon rubber",Kind.Kering,Form.Solid,"#E5544B");
        ProcessGas("gas_balon","Balloon gas","#F5DDE6").On(Battery,Into("nyala_pink"));
        Flame("nyala_pink","Pink glow","#FF9AA8","He");

        D("pupuk","Fertilizer",Kind.Komponen,Form.Solid,"#E9DDC4").Big()
            .On(Hand,Open("butiran_pupuk","karung_kosong")).On(Knife,Open("butiran_pupuk","karung_kosong"));
        D("karung_kosong","Empty sack",Kind.Kering,Form.Solid,"#E9DDC4");
        D("butiran_pupuk","Fertilizer granules",Kind.Serbuk,Form.Powder,"#F2F0EA").On(Blender,Into("serbuk_pupuk")).On(Torch,Heat("gas_pesing",Fx.Steam));
        D("serbuk_pupuk","Fertilizer powder",Kind.Serbuk,Form.Powder,"#F4F2EC").On(Torch,Heat("gas_pesing",Fx.Steam));
        ProcessGas("gas_pesing","Pungent gas","#EDE7B8")
            .On(Torch,Split("gas_nitrogen","uap_air")).On(Battery,Split("gas_nitrogen","gas_hidrogen"));
        Gas("gas_nitrogen","Nitrogen gas","#D7E4F7","N");
        Gas("uap_air","Water vapor","#F2F7FA",null);

        D("zamrud","Emerald",Kind.Keras,Form.Solid,"#3FA877")
            .On(Hand,R(Fx.Glint)).On(Blender,Into("serbuk_zamrud")).On(Battery,R(Fx.Glint));
        D("serbuk_zamrud","Emerald powder",Kind.Serbuk,Form.Powder,"#6CC59A").On(Torch,Heat("lelehan_hijau"));
        D("lelehan_hijau","Green melt",Kind.Cairan,Form.Liquid,"#56E39A").On(Hand,R(Fx.Wobble)).On(Battery,Split("butiran_berilium",null));
        D("butiran_berilium","Beryllium granules",Kind.Keras,Form.Solid,"#9AA3A8").Element("Be");
    }

    static ItemDef Gas(string id,string name,string color,string element)
    {
        var def=D(id,name,Kind.Gas,Form.Gas,color);
        def.element=element;
        def.fleeting=true;
        return def;
    }

    static ItemDef Flame(string id,string name,string color,string element)
    {
        var def=D(id,name,Kind.Gas,Form.Flame,color);
        def.element=element;
        def.fleeting=true;
        return def;
    }

    static ItemDef ProcessGas(string id,string name,string color) => D(id,name,Kind.Gas,Form.Gas,color);
}
