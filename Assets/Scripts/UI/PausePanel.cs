using UnityEngine;
using UnityEngine.UI;

// Menu jeda di gameplay. Game tetap santai, jadi waktu tidak dihentikan.
public class PausePanel : MonoBehaviour
{
    public CanvasGroup overlay;
    public RectTransform card;
    public Button resume;
    public Button restart;
    public Button settings;
    public Button menu;
    public SettingsPanel settingsPanel;
    public ToolController tools;

    GameSession session;

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        resume.onClick.AddListener(Close);
        restart.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); session.Restart(); });
        settings.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); settingsPanel.Open(); });
        menu.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); session.ToMenu(); });
    }

    public void Open(GameSession owner)
    {
        session=owner;
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        if (tools) tools.Locked=true;
        StartCoroutine(UiKit.Fade(overlay,1f,.15f));
        StartCoroutine(UiKit.Pop(card));
    }

    public void Close()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
        if (tools) tools.Locked=false;
    }
}
