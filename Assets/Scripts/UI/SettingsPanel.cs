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
    public Button reset;
    public TMP_Text resetLabel;
    public Button close;
    [Tooltip("Optional. Replays the Shipment 1 tutorial.")]
    public Button tutorial;

    bool confirming;

    void Awake()
    {
        // Panel ada di objek overlay yang awalnya mati, jadi Awake baru jalan saat panel pertama dibuka.
        music.onValueChanged.AddListener(value => Sfx.MusicVolume=value);
        effects.onValueChanged.AddListener(value => Sfx.EffectVolume=value);
        close.onClick.AddListener(Close);
        reset.onClick.AddListener(ResetProgress);
        if (tutorial) tutorial.onClick.AddListener(() =>
        {
            Sfx.Play(Sfx.Kind.Click);
            Progress.SelectedPackage=0;
            Progress.ReplayTutorial=true;
            UnityEngine.SceneManagement.SceneManager.LoadScene(Progress.GameplayScene);
        });
    }

    public void Open()
    {
        music.SetValueWithoutNotify(Sfx.MusicVolume);
        effects.SetValueWithoutNotify(Sfx.EffectVolume);
        confirming=false;
        resetLabel.text="Reset progress";
        overlay.gameObject.SetActive(true);
        overlay.transform.SetAsLastSibling();
        StartCoroutine(UiKit.Fade(overlay,1f,.15f));
        StartCoroutine(UiKit.Pop(card));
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
        confirming=false;
        resetLabel.text="Progress reset";
    }

    public void Close()
    {
        Sfx.Play(Sfx.Kind.Click);
        overlay.gameObject.SetActive(false);
    }
}
