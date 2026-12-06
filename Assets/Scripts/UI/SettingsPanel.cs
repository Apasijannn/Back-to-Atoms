using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Pengaturan suara dan progres.
public class SettingsPanel : MonoBehaviour
{
    public CanvasGroup overlay;
    public RectTransform card;
    public Slider music;
    public Slider effects;
    public TMP_Text musicPercent;
    public TMP_Text effectsPercent;
    public Button reset;
    public TMP_Text resetLabel;
    public Button close;
    [Tooltip("Optional. Replays the workbench tutorial.")]
    public Button tutorial;

    bool confirming;

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        music.onValueChanged.AddListener(value => { Sfx.MusicVolume=value; SetPercent(musicPercent,value); });
        effects.onValueChanged.AddListener(value => { Sfx.EffectVolume=value; SetPercent(effectsPercent,value); });
        close.onClick.AddListener(Close);
        reset.onClick.AddListener(ResetProgress);
        if (tutorial) tutorial.onClick.AddListener(() =>
        {
            Sfx.Play(Sfx.Kind.Click);
            Progress.ReplayTutorial=true;
            UnityEngine.SceneManagement.SceneManager.LoadScene(Progress.GameplayScene);
        });
    }

    public void Open()
    {
        music.SetValueWithoutNotify(Sfx.MusicVolume);
        effects.SetValueWithoutNotify(Sfx.EffectVolume);
        SetPercent(musicPercent,music.value);
        SetPercent(effectsPercent,effects.value);
        confirming=false;
        resetLabel.text="Reset progress";
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        StartCoroutine(UiKit.Fade(overlay,1f,.15f));
        StartCoroutine(UiKit.Pop(card));
    }

    static void SetPercent(TMP_Text label,float value)
    {
        if (label) label.text=$"{Mathf.RoundToInt(value*100f)}%";
    }

    // Klik pertama meminta konfirmasi, klik kedua menghapus koleksi.
    void ResetProgress()
    {
        Sfx.Play(Sfx.Kind.Click);
        if (!confirming)
        {
            confirming=true;
            resetLabel.text="Click again to reset";
            return;
        }
        Progress.ResetAll();
        if (FindFirstObjectByType<GameSession>())
        {
            UnityEngine.SceneManagement.SceneManager.LoadScene(Progress.MenuScene);
            return;
        }
        confirming=false;
        resetLabel.text="Progress reset";
    }

    public void Close()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
    }
}
