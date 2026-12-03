using UnityEngine;

// Pengaturan shader toon untuk semua barang sekaligus. File-nya: Assets/Art/Shaders/ToonSettings.asset.
// Klik file itu, lalu geser nilainya di Inspector. Perubahannya langsung terlihat di Scene view.
[CreateAssetMenu(menuName="Back to Atoms/Toon Settings",fileName="ToonSettings")]
public class ToonSettings : ScriptableObject
{
    [Header("Warna")]
    [Tooltip("Dikalikan dengan Warna bayangan di tiap material. Putih = netral. Pakai ini untuk menggeser semua bayangan sekaligus.")]
    [ColorUsage(false)] public Color shadeColor=Color.white;
    [Tooltip("Seberapa kuat warna dan intensity lampu memengaruhi barang. 0 = diabaikan, 1 = penuh.")]
    [Range(0f,1f)] public float lightColor=1f;
    [Tooltip("Seberapa gelap bayangan yang jatuh ke benda lain. 1 = sama gelap dengan sisi paling gelap barang. Shadow Strength di lampu diabaikan.")]
    [Range(0f,1f)] public float castShadow=1f;

    [Header("Batas terang dan gelap")]
    [Tooltip("Batas antara tingkat gelap dan tengah. Makin kecil, makin luas bagian tengah.")]
    [Range(-1f,1f)] public float bandDark=0f;
    [Tooltip("Batas antara tingkat tengah dan terang. Makin kecil, makin luas bagian terang.")]
    [Range(-1f,1f)] public float bandLight=.62f;
    [Tooltip("Lebar pinggiran antar tingkat. Kecil = tegas, besar = halus.")]
    [Range(.001f,.3f)] public float softness=.04f;
    [Tooltip("Seberapa terang tingkat tengah. 0 = sama dengan gelap (hanya dua tingkat), 1 = sama dengan terang.")]
    [Range(0f,1f)] public float middle=.5f;

    [Header("Gosong dan bara")]
    [Tooltip("Warna arang di bagian yang gosong.")]
    [ColorUsage(false)] public Color charColor=new Color(.112f,.094f,.086f);
    [Tooltip("Warna bercak di arang. Sedikit lebih terang dari warna arang.")]
    [ColorUsage(false)] public Color charSpotColor=new Color(.22f,.19f,.172f);
    [Tooltip("Warna bara di belakang garis api dan bintik bara di dalam arang.")]
    [ColorUsage(false)] public Color emberColor=new Color(.906f,.294f,.129f);
    [Tooltip("Warna garis api yang paling terang.")]
    [ColorUsage(false)] public Color emberCoreColor=new Color(1f,.82f,.247f);
    [Tooltip("Ukuran bercak. Kecil = bercak besar, besar = bercak kecil dan rapat.")]
    [Range(1f,12f)] public float patternSize=4f;
    [Tooltip("Lebar pita bara di belakang garis api.")]
    [Range(.02f,.5f)] public float emberWidth=.16f;
    [Tooltip("Banyaknya bercak di arang.")]
    [Range(0f,1f)] public float charSpots=.42f;
    [Tooltip("Banyaknya bintik bara di dalam arang saat masih panas.")]
    [Range(0f,1f)] public float emberSpots=.26f;

    static readonly int ShadeColorId=Shader.PropertyToID("_ToonShadeColor");
    static readonly int BandsId=Shader.PropertyToID("_ToonBands");
    static readonly int LightId=Shader.PropertyToID("_ToonLight");
    static readonly int CharId=Shader.PropertyToID("_ToonChar");
    static readonly int CharSpotId=Shader.PropertyToID("_ToonCharSpot");
    static readonly int EmberId=Shader.PropertyToID("_ToonEmber");
    static readonly int EmberCoreId=Shader.PropertyToID("_ToonEmberCore");
    static readonly int BurnId=Shader.PropertyToID("_ToonBurn");

    void OnEnable() => Apply();
    void OnValidate() => Apply();

    // Nilai dikirim ke semua shader sebagai variabel global.
    public void Apply()
    {
        // Alpha 1 menandai bahwa pengaturan sudah diisi. Lihat ItemToon.shader.
        Shader.SetGlobalVector(ShadeColorId,Linear(shadeColor));
        Shader.SetGlobalVector(BandsId,new Vector4(bandDark,bandLight,softness,middle));
        Shader.SetGlobalVector(LightId,new Vector4(lightColor,castShadow,0f,0f));
        Shader.SetGlobalVector(CharId,Linear(charColor));
        Shader.SetGlobalVector(CharSpotId,Linear(charSpotColor));
        Shader.SetGlobalVector(EmberId,Linear(emberColor));
        Shader.SetGlobalVector(EmberCoreId,Linear(emberCoreColor));
        // Di shader, "banyak" dibalik jadi batas noise: makin rendah batasnya, makin banyak bercak.
        Shader.SetGlobalVector(BurnId,new Vector4(patternSize,emberWidth,1f-charSpots,1f-emberSpots));
    }

    // SetGlobalVector tidak mengubah ruang warna sendiri, jadi dikonversi di sini.
    static Vector4 Linear(Color color)
    {
        var value=QualitySettings.activeColorSpace==ColorSpace.Linear ? color.linear : color;
        return new Vector4(value.r,value.g,value.b,1f);
    }
}
