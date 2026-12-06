using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD gameplay: judul kiriman, enam unsur target, dan tombol di pojok.
public class Hud : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text counter;
    public Button pauseButton;
    public PausePanel pause;
    public CollectionPanel periodic;
    public CanvasGroup hintCard;
    public TMP_Text hintText;

    GameSession session;
    int targetCount;
    int foundCount;
    Coroutine hintRoutine;

    public void Setup(GameSession owner,int alreadyFound,int total)
    {
        session=owner;
        title.text="Discover the elements";
        targetCount=total;
        foundCount=alreadyFound;
        counter.text=$"{foundCount}/{targetCount} elements";
        pauseButton.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); pause.Open(session); });
        HideHint();
    }

    public void HideHint()
    {
        if (hintRoutine!=null) StopCoroutine(hintRoutine);
        hintRoutine=null;
        if (hintCard) hintCard.gameObject.SetActive(false);
    }

    public void EnableTrash(ToolController tools)
    {
        if (tools.Trash) return;
        var zone=new GameObject("Trash drop zone",typeof(RectTransform),typeof(TrashDropZone));
        zone.transform.SetParent(transform,false);
        tools.Trash=zone.GetComponent<TrashDropZone>();
        tools.Trash.Initialize(tools.gameCamera);
    }

    public bool ShowHint(string text)
    {
        if (!hintCard || !hintText) return false;
        hintText.text=text.StartsWith("Hint: ") ? text.Substring(6) : text;
        if (hintRoutine!=null) StopCoroutine(hintRoutine);
        hintRoutine=StartCoroutine(HintRoutine());
        return true;
    }

    IEnumerator HintRoutine()
    {
        hintCard.gameObject.SetActive(true);
        hintCard.alpha=1f;
        StartCoroutine(UiKit.Pop(hintCard.transform,.3f,.9f));
        yield return new WaitForSecondsRealtime(10f);
        yield return UiKit.Fade(hintCard,0f,.3f);
        hintCard.gameObject.SetActive(false);
        hintRoutine=null;
    }

    public void MarkFound()
    {
        counter.text=$"{++foundCount}/{targetCount} elements";
        Sfx.Play(Sfx.Kind.Chime,.6f);
    }
}
