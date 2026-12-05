using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// HUD gameplay: judul kiriman, enam unsur target, dan tombol di pojok.
public class Hud : MonoBehaviour
{
    public TMP_Text title;
    public TMP_Text counter;
    public Button collectionButton;
    public Button pauseButton;
    public Button cleanButton;
    public Button hintButton;
    public CollectionPanel collection;
    public PausePanel pause;
    public CollectionPanel periodic;
    public CanvasGroup hintCard;
    public TMP_Text hintText;

    GameSession session;
    readonly HashSet<string> remaining=new HashSet<string>();
    int targetCount;
    int foundCount;
    Coroutine hintRoutine;

    public void Setup(GameSession owner,int package,List<string> targets)
    {
        session=owner;
        title.text="Shipment "+(package+1);
        remaining.Clear();
        remaining.UnionWith(targets);
        targetCount=remaining.Count;
        foundCount=0;
        counter.text=$"0/{targets.Count} elements";
        collectionButton.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); collection.Open(); });
        pauseButton.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); pause.Open(session); });
        cleanButton.onClick.AddListener(session.Clean);
        if (hintButton) hintButton.onClick.AddListener(session.ShowHint);
        if (hintCard) hintCard.gameObject.SetActive(false);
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

    public void MarkFound(string symbol,Vector3 world)
    {
        if (!remaining.Remove(symbol)) return;
        counter.text=$"{++foundCount}/{targetCount} elements";
        Sfx.Play(Sfx.Kind.Chime,.6f);
    }
}
