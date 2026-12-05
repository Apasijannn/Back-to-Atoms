using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

// Animasi kecil untuk panel dan tombol. Memakai waktu tanpa skala, supaya tetap jalan saat game dijeda.
public static class UiKit
{
    public static IEnumerator Pop(Transform target,float duration=.28f,float from=.85f)
    {
        var group=target.GetComponent<CanvasGroup>();
        for (float t=0f;t<1f;t+=Time.unscaledDeltaTime/duration)
        {
            if (!target) yield break;
            float eased=1f-Mathf.Pow(1f-t,3f);
            float overshoot=1f+.06f*Mathf.Sin(t*Mathf.PI);
            target.localScale=Vector3.one*Mathf.Lerp(from,1f,eased)*overshoot;
            if (group) group.alpha=eased;
            yield return null;
        }
        if (!target) yield break;
        target.localScale=Vector3.one;
        if (group) group.alpha=1f;
    }

    public static IEnumerator Fade(CanvasGroup group,float to,float duration=.2f)
    {
        float from=group.alpha;
        for (float t=0f;t<1f;t+=Time.unscaledDeltaTime/duration)
        {
            if (!group) yield break;
            group.alpha=Mathf.Lerp(from,to,t);
            yield return null;
        }
        if (group) group.alpha=to;
    }

    public static Color Hex(string value) => Elements.Hex(value);

    // Warna teks gelap atau terang supaya tetap terbaca di atas warna unsur.
    public static Color InkOn(Color background) =>
        background.r*.299f+background.g*.587f+background.b*.114f>.6f ? Hex("#2F3A40") : Color.white;
}
