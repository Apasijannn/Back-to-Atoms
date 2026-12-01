using System.Collections;
using UnityEngine;

// Garis putih saat pisau dipakai.
[RequireComponent(typeof(LineRenderer))]
public class SlashLine : MonoBehaviour
{
    // Garis digeser mendekati kamera supaya tidak tertutup barang.
    const float CameraOffset=3f;

    public float width=.07f;
    [Tooltip("Waktu sampai garis paling terang (detik). Barang diganti pada saat ini.")]
    [Min(.01f)] public float peakTime=.1f;
    [Min(.01f)] public float fadeTime=.16f;

    LineRenderer line;
    int lastPlay;

    void Awake()
    {
        line=GetComponent<LineRenderer>();
        line.enabled=false;
    }

    public IEnumerator Play(Vector3[] points,Transform view)
    {
        // Kalau pisau dipakai lagi sebelum garis selesai, hanya garis terbaru yang ditampilkan.
        int play=++lastPlay;
        StopAllCoroutines();
        for (int i=0;i<points.Length;i++) points[i]-=view.forward*CameraOffset;
        line.positionCount=points.Length;
        line.SetPositions(points);
        line.enabled=true;
        for (float t=0f;t<1f;t+=Time.deltaTime/peakTime)
        {
            if (play==lastPlay) line.widthMultiplier=width*t;
            yield return null;
        }
        if (play!=lastPlay) yield break;
        line.widthMultiplier=width;
        StartCoroutine(Fade());
    }

    IEnumerator Fade()
    {
        for (float t=0f;t<1f;t+=Time.deltaTime/fadeTime)
        {
            line.widthMultiplier=width*(1f-t);
            yield return null;
        }
        line.enabled=false;
    }
}
