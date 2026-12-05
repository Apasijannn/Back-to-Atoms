using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Kotak satu unsur. Dipakai di HUD, koleksi, dan panel selesai.
public class ElementTile : MonoBehaviour
{
    public Image background;
    public Image border;
    public TMP_Text symbol;
    public TMP_Text caption;
    public Button button;
    // Tanda centang saat unsur ditemukan (slot target di HUD).
    public Image check;
    // Slot di panel kayu HUD: kosong berwarna gelap dengan simbol krem.
    public bool dark;

    public ElementInfo Info { get; private set; }

    static readonly Color Empty=new Color(.96f,.97f,.96f,1f);
    static readonly Color Line=new Color(.78f,.85f,.83f,1f);
    static readonly Color Faint=new Color(.18f,.23f,.25f,.28f);
    static readonly Color DarkEmpty=new Color(.17f,.12f,.09f,1f);
    static readonly Color DarkLine=new Color(.42f,.31f,.22f,1f);
    static readonly Color DarkFaint=new Color(1f,.95f,.85f,.82f);

    public void Set(ElementInfo info,bool found,bool showSymbol=true)
    {
        Info=info;
        Color empty=dark ? DarkEmpty : Empty;
        Color faint=dark ? DarkFaint : Faint;
        background.color=found ? info.color : empty;
        if (border) border.color=found ? Color.Lerp(info.color,Color.black,.18f) : dark ? DarkLine : Line;
        symbol.text=found || showSymbol ? info.symbol : "?";
        symbol.color=found ? UiKit.InkOn(info.color) : faint;
        if (caption)
        {
            caption.text=found ? info.name : "???";
            caption.color=found ? UiKit.InkOn(info.color) : faint;
        }
        if (check)
        {
            check.enabled=found;
            check.color=UiKit.InkOn(info.color);
        }
    }
}
