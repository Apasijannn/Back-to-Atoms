using System.Collections;
using TMPro;
using UnityEngine;

public class ElementCardPopup : MonoBehaviour
{
    public GameObject panel;
    public TMP_Text numberText, symbolText, nameText, factText;
    Coroutine timer;
    public void Show(ElementCardDef card)
    {
        if (card == null) return;
        numberText.text=card.number.ToString(); symbolText.text=card.symbol;
        nameText.text=card.name; factText.text=card.fact;
        panel.SetActive(true);
        if (timer != null) StopCoroutine(timer);
        timer=StartCoroutine(AutoClose());
    }
    IEnumerator AutoClose() { yield return new WaitForSeconds(3f); Close(); }
    public void Close() { if (panel) panel.SetActive(false); }
}
