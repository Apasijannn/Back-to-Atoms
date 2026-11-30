using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class MainMenuController : MonoBehaviour
{
    public GameObject collectionPanel, settingsPanel, creditsPanel, exitButton;
    public Slider musicSlider, sfxSlider;
    void Start()
    {
        if (exitButton) exitButton.SetActive(Application.platform != RuntimePlatform.WebGLPlayer);
        if (musicSlider) musicSlider.value=SaveSystem.MusicVolume;
        if (sfxSlider) sfxSlider.value=SaveSystem.SfxVolume;
    }
    public void Play() { SceneManager.LoadScene("Gameplay"); }
    public void SelectLevel() { SceneManager.LoadScene("LevelSelect"); }
    public void Collection() { collectionPanel.SetActive(!collectionPanel.activeSelf); }
    public void Settings() { settingsPanel.SetActive(!settingsPanel.activeSelf); }
    public void Credits() { creditsPanel.SetActive(!creditsPanel.activeSelf); }
    public void SetMusic(float value) { SaveSystem.MusicVolume=value; }
    public void SetSfx(float value) { SaveSystem.SfxVolume=value; }
    public void SetFullscreen(bool value) { Screen.fullScreen=value; }
    public void Exit() { Application.Quit(); }
}
