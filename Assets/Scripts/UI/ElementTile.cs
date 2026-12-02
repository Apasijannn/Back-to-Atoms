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

    public ElementInfo Info { get; private set; }

    static readonly Color Empty=new Color(.96f,.97f,.96f,1f);
    static readonly Color Line=new Color(.78f,.85f,.83f,1f);
    static readonly Color Faint=new Color(.18f,.23f,.25f,.28f);

    public void Set(ElementInfo info,bool found,bool showSymbol=true)
    {
        Info=info;
        background.color=found ? info.color : Empty;
        if (border) border.color=found ? Color.Lerp(info.color,Color.black,.18f) : Line;
        symbol.text=found || showSymbol ? info.symbol : "?";
        symbol.color=found ? UiKit.InkOn(info.color) : Faint;
        if (caption)
        {
            caption.text=found ? info.name : "???";
            caption.color=found ? UiKit.InkOn(info.color) : Faint;
        }
    }
}
