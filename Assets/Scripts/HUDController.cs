using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HUDController : MonoBehaviour
{
    public TMP_Text titleText, discoveryText, collectionText;
    public TMP_Text[] slots;
    public Image[] slotBackgrounds;
    public TMP_Text[] collectionSlots;
    public Image[] collectionBackgrounds;
    public GameObject pausePanel, collectionPanel, settingsPanel;
    public Slider musicSlider, sfxSlider;
    LevelDef level;
    ElementTracker tracker;

    public void Configure(LevelDef data, ElementTracker elements)
    {
        level=data; tracker=elements;
        tracker.Discovered += _ => Refresh();
        titleText.text=level.name;
        if (musicSlider) musicSlider.value=SaveSystem.MusicVolume;
        if (sfxSlider) sfxSlider.value=SaveSystem.SfxVolume;
        Refresh();
    }

    public void Refresh()
    {
        int count=0;
        for (int i=0;i<level.targets.Length;i++)
        {
            var element=level.targets[i];
            bool found=tracker.Has(element);
            if (found) count++;
            var card=level.CardFor(element);
            slots[i].text="<size=18>"+(card == null ? "" : card.number.ToString())+"</size>\n<b>"+element+(found ? " ✓" : "")+"</b>";
            slots[i].color=new Color(.184f,.227f,.251f);
            if (slotBackgrounds != null && i < slotBackgrounds.Length && slotBackgrounds[i])
                slotBackgrounds[i].color=found ? new Color(.82f,.94f,.86f) : new Color(.95f,.97f,.96f);
        }
        discoveryText.text=count + " / 18";
        if (collectionSlots != null)
        {
            string[] symbols={"H","He","Li","Be","B","C","N","O","F","Ne","Na","Mg","Al","Si","P","S","Cl","Ar"};
            for(int i=0;i<collectionSlots.Length && i<symbols.Length;i++)
            {
                bool saved=false;
                for(int levelId=1;levelId<=4;levelId++) saved |= SaveSystem.Found(levelId,symbols[i]);
                collectionSlots[i].text=symbols[i]+(saved ? "✓" : "");
                if (collectionBackgrounds != null && i<collectionBackgrounds.Length && collectionBackgrounds[i])
                    collectionBackgrounds[i].color=saved ? new Color(.82f,.94f,.86f) : new Color(.93f,.95f,.94f);
            }
        }
    }

    public void TogglePause() { pausePanel.SetActive(!pausePanel.activeSelf); Time.timeScale=pausePanel.activeSelf ? 0 : 1; }
    public void ToggleCollection() { collectionPanel.SetActive(!collectionPanel.activeSelf); }
    public void ToggleSettings() { settingsPanel.SetActive(!settingsPanel.activeSelf); }
    public void MainMenu() { Time.timeScale=1; SceneManager.LoadScene("MainMenu"); }
    public void SetMusic(float value) { SaveSystem.MusicVolume=value; }
    public void SetSfx(float value) { SaveSystem.SfxVolume=value; }
    public void SetFullscreen(bool value) { Screen.fullScreen=value; }
}
