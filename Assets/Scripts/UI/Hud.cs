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
    public ElementTile[] slots;
    public Button collectionButton;
    public Button pauseButton;
    public Button cleanButton;
    public Button hintButton;
    public CollectionPanel collection;
    public PausePanel pause;
    public Camera gameCamera;

    GameSession session;
    readonly Dictionary<string,ElementTile> bySymbol=new Dictionary<string,ElementTile>();
    int foundCount;

    public void Setup(GameSession owner,int package,List<string> targets)
    {
        session=owner;
        title.text="Shipment "+(package+1);
        for (int i=0;i<slots.Length;i++)
        {
            bool used=i<targets.Count;
            slots[i].gameObject.SetActive(used);
            if (!used) continue;
            var info=Elements.Get(targets[i]);
            slots[i].Set(info,false);
            bySymbol[info.symbol]=slots[i];
        }
        counter.text=$"0/{targets.Count} elements";
        collectionButton.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); collection.Open(); });
        pauseButton.onClick.AddListener(() => { Sfx.Play(Sfx.Kind.Click); pause.Open(session); });
        cleanButton.onClick.AddListener(session.Clean);
        if (hintButton) hintButton.onClick.AddListener(session.ShowHint);
    }

    public void MarkFound(string symbol,Vector3 world)
    {
        if (!bySymbol.TryGetValue(symbol,out var slot)) return;
        foundCount++;
        counter.text=$"{foundCount}/{bySymbol.Count} elements";
        StartCoroutine(Fly(slot,world));
    }

    // Token unsur terbang dari barang ke slot di HUD.
    IEnumerator Fly(ElementTile slot,Vector3 world)
    {
        var canvas=(RectTransform)GetComponentInParent<Canvas>().transform;
        var token=Instantiate(slot,canvas);
        token.Set(slot.Info,true);
        var rect=(RectTransform)token.transform;
        rect.anchorMin=rect.anchorMax=new Vector2(.5f,.5f);
        var start=gameCamera ? (Vector2)gameCamera.WorldToScreenPoint(world+Vector3.up*.8f) : (Vector2)rect.position;
        var end=(Vector2)slot.transform.position;
        for (float t=0f;t<1f;t+=Time.unscaledDeltaTime/.7f)
        {
            float eased=t*t*(3f-2f*t);
            rect.position=Vector2.Lerp(start,end,eased)+Vector2.up*(Mathf.Sin(t*Mathf.PI)*120f*canvas.lossyScale.y);
            rect.localScale=Vector3.one*Mathf.Lerp(1.5f,1f,eased);
            yield return null;
        }
        Destroy(token.gameObject);
        slot.Set(slot.Info,true);
        Sfx.Play(Sfx.Kind.Chime,.6f);
        yield return UiKit.Pop(slot.transform,.3f,1.35f);
    }
}
