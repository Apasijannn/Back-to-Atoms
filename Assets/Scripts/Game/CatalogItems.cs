using static ToolType;

// Isi semua package (DESIGN_SYSTEM bagian 4 dan 5). Tanda ~ di dokumen menjadi R(Fx...).
public static partial class Catalog
{
    static void Build()
    {
        // ---------- Hasil umum ----------
        D("bubur","Bubur",Kind.Cairan,Form.Slurry,"#E9C46A");
        D("serbuk","Serbuk",Kind.Serbuk,Form.Powder,"#D8D2C8");
        D("fragmen","Fragmen",Kind.Sisa,Form.Fragments,"#B9B4AE");
        D("abu","Abu",Kind.Sisa,Form.Solid,"#6E6A68");

        // ---------- Package 1: C, H, O, Si, Na, Cl ----------
        D("pisang","Pisang",Kind.Makanan,Form.Solid,"#F2CF5B")
            .On(Hand,Open("daging_pisang","kulit_pisang")).On(Knife,Open("daging_pisang","kulit_pisang"))
            .On(Blender,Into("bubur_pisang")).On(Torch,Char("arang_pisang"));
        D("daging_pisang","Daging pisang",Kind.Makanan,Form.Solid,"#FFF0BD")
            .On(Blender,Into("bubur_pisang")).On(Torch,Char("arang_daging"));
        D("kulit_pisang","Kulit pisang",Kind.Makanan,Form.Solid,"#F2CF5B")
            .On(Blender,Into("bubur_pisang")).On(Torch,Char("arang_kulit"));
        foreach (var (id,name) in new[] { ("arang_pisang","Arang pisang"),("arang_daging","Arang daging pisang"),("arang_kulit","Arang kulit pisang") })
            D(id,name,Kind.Sisa,Form.Solid,"#3B3634")
                .On(Hand,R(Fx.Dust)).On(Knife,R(Fx.Deflect)).On(Blender,Into("serbuk_arang")).On(Torch,R(Fx.Ember)).On(Battery,R(Fx.Sparks));
        D("serbuk_arang","Serbuk arang",Kind.Serbuk,Form.Powder,"#3A3532").Element("C");
        D("bubur_pisang","Bubur pisang",Kind.Cairan,Form.Slurry,"#EBCB72");

        D("segelas_es","Segelas es batu",Kind.Keras,Form.Solid,"#DDF2F7")
            .On(Hand,R(Fx.Clink)).On(Knife,R(Fx.Wobble)).On(Blender,Reject("Gelas berisi es tidak boleh diblender"))
            .On(Torch,new Outcome { change=Change.Thaw,fx=Fx.Steam,becomes="segelas_air" }).On(Battery,R(Fx.Glint));
        D("segelas_air","Segelas air",Kind.Cairan,Form.Solid,"#9FD3E6")
            .On(Hand,R(Fx.Ripple)).On(Knife,R(Fx.Ripple)).On(Blender,Reject("Gelas berisi air tidak boleh diblender"))
            .On(Torch,new Outcome { change=Change.Boil,fx=Fx.Steam,becomes="gelas_kosong" })
            .On(Battery,Split("gas_hidrogen","gas_oksigen","gelas_kosong"));
        D("gelas_kosong","Gelas kosong",Kind.Keras,Form.Solid,"#E4F4F7").On(Blender,Into("serbuk_kaca"));
        D("serbuk_kaca","Serbuk kaca",Kind.Serbuk,Form.Powder,"#D6EEF2").On(Torch,Heat("kaca_cair"));
        D("kaca_cair","Kaca cair",Kind.Cairan,Form.Liquid,"#FF9B4A")
            .On(Hand,R(Fx.Wobble)).On(Torch,R(Fx.Glow)).On(Battery,Split("butiran_silikon","gas_oksigen"));
        D("butiran_silikon","Butiran silikon",Kind.Keras,Form.Solid,"#7D8C99").Element("Si");

        D("garam","Garam kubus",Kind.Keras,Form.Solid,"#FAFAF7")
            .On(Hand,R(Fx.Wobble)).On(Blender,Into("serbuk_garam")).On(Torch,Melt("garam_leleh"));
        D("serbuk_garam","Serbuk garam",Kind.Serbuk,Form.Powder,"#F4F4F0").On(Torch,Heat("garam_leleh_wadah"));
        foreach (var (id,form) in new[] { ("garam_leleh",Form.Puddle),("garam_leleh_wadah",Form.Liquid) })
            D(id,"Garam leleh",Kind.Cairan,form,"#FFC983")
                .On(Hand,R(Fx.Wobble)).On(Battery,Split("butiran_natrium","gas_klorin"));
        D("butiran_natrium","Butiran natrium",Kind.Sisa,Form.Solid,"#C9C3B4")
            .On(Knife,Cut("natrium_mengilap")).On(Torch,R(Fx.Flash));
        D("natrium_mengilap","Natrium mengilap",Kind.Logam,Form.Solid,"#E8EEF2").Element("Na").On(Hand,R(Fx.Glint));

        Gas("gas_hidrogen","Gas hidrogen","#E8F1FF","H");
        Gas("gas_oksigen","Gas oksigen","#CFEFFF","O");
        Gas("gas_klorin","Gas klorin","#C9DE6B","Cl");

        // ---------- Package 2: S, P, Mg, F, Al, B ----------
        D("telur","Telur",Kind.Makanan,Form.Solid,"#F4E3C8")
            .On(Knife,R(Fx.Wobble)).On(Blender,Into("bubur_telur")).On(Torch,Heat("telur_matang",Fx.Glow));
        D("telur_matang","Telur matang",Kind.Makanan,Form.Solid,"#EEDCBC")
            .On(Hand,Open("telur_kupas","cangkang")).On(Knife,Open("telur_kupas","cangkang"))
            .On(Blender,Into("bubur_telur")).On(Torch,R(Fx.Darken));
        D("telur_kupas","Telur kupas",Kind.Makanan,Form.Solid,"#FBF8F0")
            .On(Hand,R(Fx.Bounce)).On(Knife,Cut("putih_telur","kuning_telur")).On(Blender,Into("bubur_telur"))
            .On(Torch,Char("telur_gosong","gas_belerang"));
        D("putih_telur","Putih telur",Kind.Makanan,Form.Solid,"#FBF8F0")
            .On(Hand,R(Fx.Bounce)).On(Blender,Into("bubur_telur")).On(Torch,Char("putih_telur_gosong","gas_belerang"));
        D("kuning_telur","Kuning telur",Kind.Makanan,Form.Solid,"#F6C343").On(Blender,Into("bubur_telur"));
        D("telur_gosong","Telur gosong",Kind.Sisa,Form.Solid,"#4A3F37");
        D("putih_telur_gosong","Putih telur gosong",Kind.Sisa,Form.Solid,"#4A3F37");
        D("cangkang","Cangkang telur",Kind.Keras,Form.Solid,"#F0E2CB");
        D("bubur_telur","Bubur telur",Kind.Cairan,Form.Slurry,"#F2D486");
        Gas("gas_belerang","Gas bau telur","#E6E29A","S");

        D("korek","Kotak korek",Kind.Komponen,Form.Solid,"#D9635B")
            .On(Hand,Open("bungkus_korek","batang_korek")).On(Knife,Open("bungkus_korek","batang_korek"));
        D("bungkus_korek","Bungkus korek",Kind.Kering,Form.Solid,"#D9635B")
            .On(Hand,R(Fx.Wobble)).On(Knife,Cut("kertas_gosok","kertas_bungkus"));
        D("kertas_gosok","Kertas gosok",Kind.Kering,Form.Solid,"#7A4A3A").On(Blender,Into("serbuk_merah"));
        D("kertas_bungkus","Kertas bungkus",Kind.Kering,Form.Solid,"#E9D7B6");
        D("batang_korek","Batang korek",Kind.Kering,Form.Solid,"#E2C08A").On(Hand,R(Fx.Shift)).On(Torch,Flare("abu"));
        D("serbuk_merah","Serbuk merah",Kind.Serbuk,Form.Powder,"#B5473A").Element("P");

        D("kembang_api","Kembang api kawat",Kind.Logam,Form.Solid,"#8F969B")
            .On(Hand,R(Fx.Wobble)).On(Knife,R(Fx.Wobble)).On(Blender,R(Fx.Spin)).On(Torch,Flare("kawat_sisa","percikan_putih")).On(Battery,R(Fx.Zap));
        D("kawat_sisa","Kawat sisa",Kind.Logam,Form.Solid,"#5C6266");
        Flame("percikan_putih","Percikan putih","#FFFFFF","Mg");

        D("pasta_gigi","Pasta gigi",Kind.Komponen,Form.Solid,"#7FC8E8")
            .On(Hand,Open("pasta","tube_kosong")).On(Knife,Open("pasta","tube_kosong"));
        D("pasta","Pasta",Kind.Cairan,Form.Slurry,"#F4FBFF")
            .On(Hand,R(Fx.Wobble)).On(Torch,Heat("pasta_kering")).On(Battery,R(Fx.Zap));
        D("pasta_kering","Pasta kering",Kind.Keras,Form.Solid,"#E9EEF0")
            .On(Hand,R(Fx.Wobble)).On(Blender,Into("serbuk_pasta")).On(Torch,Melt("pasta_leleh"));
        D("serbuk_pasta","Serbuk pasta gigi",Kind.Serbuk,Form.Powder,"#EEF2F4").On(Torch,Heat("pasta_leleh_wadah"));
        foreach (var (id,form) in new[] { ("pasta_leleh",Form.Puddle),("pasta_leleh_wadah",Form.Liquid) })
            D(id,"Pasta leleh",Kind.Cairan,form,"#E2F0F7").On(Hand,R(Fx.Wobble)).On(Battery,Split(null,"gas_fluorin"));
        D("tube_kosong","Tube kosong",Kind.Kering,Form.Solid,"#7FC8E8");
        Gas("gas_fluorin","Gas kuning pucat","#F1EE9A","F");

        D("kaleng_soda","Kaleng soda",Kind.Logam,Form.Solid,"#D9635B").Big()
            .On(Knife,Cut("potongan_kaleng","potongan_kaleng")).On(Torch,Heat("kaleng_tanpa_cat",Fx.Glint));
        D("kaleng_tanpa_cat","Kaleng tanpa cat",Kind.Logam,Form.Solid,"#C9D2D6").Big()
            .On(Knife,Cut("potongan_tanpa_cat","potongan_tanpa_cat")).On(Torch,R(Fx.Glint));
        D("potongan_kaleng","Potongan kaleng",Kind.Logam,Form.Solid,"#D9635B")
            .On(Blender,Into("fragmen_kaleng_cat")).On(Torch,Heat("potongan_tanpa_cat",Fx.Glint));
        D("potongan_tanpa_cat","Potongan tanpa cat",Kind.Logam,Form.Solid,"#C9D2D6")
            .On(Blender,Into("fragmen_aluminium")).On(Torch,R(Fx.Glint));
        D("fragmen_kaleng_cat","Fragmen kaleng bercat",Kind.Sisa,Form.Fragments,"#D9635B").On(Torch,Heat("fragmen_aluminium",Fx.Glint));
        D("fragmen_aluminium","Fragmen aluminium",Kind.Logam,Form.Fragments,"#CBD4D8").Element("Al").On(Blender,R(Fx.Spin));

        D("sabun","Sabun cuci",Kind.Kering,Form.Solid,"#9ED9C3")
            .On(Hand,R(Fx.Foam)).On(Knife,Cut("fragmen_sabun")).On(Blender,Into("serbuk_sabun")).On(Torch,R(Fx.Glint));
        D("fragmen_sabun","Fragmen sabun",Kind.Sisa,Form.Fragments,"#9ED9C3").On(Blender,Into("serbuk_sabun")).On(Torch,R(Fx.Glint));
        D("serbuk_sabun","Serbuk sabun",Kind.Serbuk,Form.Powder,"#CDEDE1").On(Torch,Heat("kerak_putih"));
        D("kerak_putih","Kerak putih",Kind.Serbuk,Form.Liquid,"#F4F1EA").On(Torch,Flare(null,"nyala_hijau"));
        Flame("nyala_hijau","Nyala hijau","#62E08A","B");

        // ---------- Package 3: Li, Ne, Ar, He, N, Be ----------
        D("lampu_meja","Lampu meja",Kind.Komponen,Form.Solid,"#F3D58A").Big()
            .On(Hand,Open("rangka_lampu","bohlam","lampu_indikator","baterai_kancing"))
            .On(Knife,Open("rangka_lampu","bohlam","lampu_indikator","baterai_kancing")).On(Battery,R(Fx.Flash));
        D("rangka_lampu","Rangka lampu",Kind.Logam,Form.Solid,"#F3D58A").Big();
        D("baterai_kancing","Baterai kancing",Kind.Komponen,Form.Solid,"#C9D2D6")
            .On(Hand,Open("cangkang_baterai","lembaran_litium")).On(Knife,Open("cangkang_baterai","lembaran_litium")).On(Battery,R(Fx.Sparks));
        D("cangkang_baterai","Cangkang baterai",Kind.Logam,Form.Solid,"#AEB9BD");
        D("lembaran_litium","Lembaran litium",Kind.Logam,Form.Solid,"#D7DDE0").Element("Li");
        D("lampu_indikator","Lampu indikator",Kind.Keras,Form.Solid,"#F7C9A8").On(Battery,Into("indikator_menyala"));
        D("indikator_menyala","Lampu indikator menyala",Kind.Keras,Form.Solid,"#FF8A3D").Element("Ne");
        D("bohlam","Bohlam",Kind.Komponen,Form.Solid,"#F4F8FA")
            .On(Hand,Open("kaca_bohlam","filamen","gas_bohlam")).On(Knife,Open("kaca_bohlam","filamen","gas_bohlam"))
            .On(Torch,R(Fx.Glow)).On(Battery,R(Fx.Flash));
        D("kaca_bohlam","Kaca bohlam",Kind.Keras,Form.Solid,"#E4F4F7");
        D("filamen","Dudukan dan filamen",Kind.Logam,Form.Solid,"#B8A16A");
        ProcessGas("gas_bohlam","Gas bohlam","#DCD3F2").On(Battery,Into("nyala_ungu"));
        Flame("nyala_ungu","Nyala ungu","#A67CF0","Ar");

        D("balon","Balon",Kind.Kering,Form.Solid,"#E5544B").Big()
            .On(Hand,R(Fx.Bounce)).On(Knife,Open("karet_balon","gas_balon")).On(Torch,Open("karet_balon","gas_balon")).On(Battery,R(Fx.Dust));
        D("karet_balon","Karet balon",Kind.Kering,Form.Solid,"#E5544B");
        ProcessGas("gas_balon","Gas balon","#F5DDE6").On(Battery,Into("nyala_pink"));
        Flame("nyala_pink","Nyala merah muda","#FF9AA8","He");

        D("pupuk","Pupuk",Kind.Komponen,Form.Solid,"#E9DDC4").Big()
            .On(Hand,Open("butiran_pupuk","karung_kosong")).On(Knife,Open("butiran_pupuk","karung_kosong"));
        D("karung_kosong","Karung kosong",Kind.Kering,Form.Solid,"#E9DDC4");
        D("butiran_pupuk","Butiran pupuk",Kind.Serbuk,Form.Powder,"#F2F0EA").On(Blender,Into("serbuk_pupuk")).On(Torch,Heat("gas_pesing",Fx.Steam));
        D("serbuk_pupuk","Serbuk pupuk",Kind.Serbuk,Form.Powder,"#F4F2EC").On(Torch,Heat("gas_pesing",Fx.Steam));
        ProcessGas("gas_pesing","Gas pesing","#EDE7B8")
            .On(Torch,Split("gas_nitrogen","uap_air")).On(Battery,Split("gas_nitrogen","gas_hidrogen"));
        Gas("gas_nitrogen","Gas nitrogen","#D7E4F7","N");
        Gas("uap_air","Uap air","#F2F7FA",null);

        D("zamrud","Batu zamrud",Kind.Keras,Form.Solid,"#3FA877")
            .On(Hand,R(Fx.Glint)).On(Blender,Into("serbuk_zamrud")).On(Battery,R(Fx.Glint));
        D("serbuk_zamrud","Serbuk zamrud",Kind.Serbuk,Form.Powder,"#6CC59A").On(Torch,Heat("lelehan_hijau"));
        D("lelehan_hijau","Lelehan hijau",Kind.Cairan,Form.Liquid,"#56E39A").On(Hand,R(Fx.Wobble)).On(Battery,Split("butiran_berilium",null));
        D("butiran_berilium","Butiran berilium",Kind.Keras,Form.Solid,"#9AA3A8").Element("Be");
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
