using System;
using System.Collections;
using UnityEngine;

// Barang yang terbuka dan mengeluarkan isinya: kardus, kulit pisang, kotak korek, dan lainnya.
// Kalau ada panel, panel berputar dari engselnya (DESIGN_SYSTEM 7.6). Kalau tidak ada, barang memantul lalu terbuka.
[RequireComponent(typeof(TableItem))]
public class Openable : MonoBehaviour
{
    [Serializable]
    public struct Panel
    {
        public Transform pivot;
        public Vector3 openEuler;
    }

    public Panel[] panels=Array.Empty<Panel>();
    [Tooltip("Isi kardus. Barang biasa membaca isinya dari Catalog.")]
    public string[] contents=Array.Empty<string>();
    public Vector3 outputOrigin;
    public bool keepContainer;
    [Tooltip("Jarak hasil dari tengah barang.")]
    public float spread=.75f;

    const float PanelDuration=.36f;
    const float PanelDelay=.08f;
    bool started;

    public bool Started => started;
    public Item[] CarriedItems { get; set; }=Array.Empty<Item>();
    public bool CanOpen => !started && (contents.Length>0 || CarriedItems.Length>0);
    public event Action<Item> Spawned;
    public event Action Finished;

    public void Open() => Open(contents);

    public void Open(string[] ids)
    {
        var item=GetComponent<TableItem>();
        if (started || item.Busy) return;
        started=item.Busy=true;
        StartCoroutine(OpenRoutine(item,ids));
    }

    IEnumerator OpenRoutine(TableItem item,string[] ids)
    {
        if (item.Opener)
        {
            item.Opener.Open();
            Sfx.Play(Sfx.Kind.Open);
            yield return new WaitUntil(() => item.Opener.IsOpen);
        }
        else if (panels.Length>0)
        {
            Sfx.Play(Sfx.Kind.Open);
            float duration=PanelDuration+(panels.Length-1)*PanelDelay;
            for (float elapsed=0f;elapsed<duration;)
            {
                elapsed=Mathf.Min(duration,elapsed+Time.deltaTime);
                for (int i=0;i<panels.Length;i++)
                {
                    var panel=panels[i];
                    float t=Mathf.SmoothStep(0f,1f,(elapsed-i*PanelDelay)/PanelDuration);
                    panel.pivot.localRotation=Quaternion.Slerp(Quaternion.identity,Quaternion.Euler(panel.openEuler),t);
                }
                yield return null;
            }
        }
        else
        {
            // Barang menggembung sedikit, lalu terbuka.
            for (float t=0f;t<1f;t+=Time.deltaTime/.28f)
            {
                float wave=Mathf.Sin(t*Mathf.PI);
                item.Squash=new Vector3(1f+.14f*wave,1f-.18f*wave,1f+.14f*wave);
                yield return null;
            }
            item.Squash=Vector3.one;
            Sfx.Play(Sfx.Kind.Pop);
            Effects.Sparkle(item.Bounds.center+Vector3.up*.2f,6);
        }

        var parent=transform.parent;
        var from=transform.TransformPoint(outputOrigin);
        var origin=transform.position;
        var interactions=Interactions.Instance;
        int landed=0;
        int spawned=0;
        int count=ids.Length+CarriedItems.Length;
        for (int i=0;i<count;i++)
        {
            // Kardus mengeluarkan isi ke depan. Barang lain menyebarkan bagiannya ke sekeliling.
            float angle=keepContainer ? Mathf.Lerp(-55f,55f,count==1 ? .5f : i/(count-1f)) : 360f*i/count+90f;
            var offset=Quaternion.Euler(0f,angle,0f)*Vector3.back*spread;
            var result=i<ids.Length ? interactions.Spawn(ids[i],from,item.Item) : CarriedItems[i-ids.Length];
            if (!result) continue;
            spawned++;
            result.transform.SetParent(parent,true);
            if (i>=ids.Length)
            {
                result.transform.position=from;
                result.gameObject.SetActive(true);
            }
            var destination=result.Table.FreeSpot(origin+offset);
            result.Table.HopTo(from,destination,keepContainer ? .3f : .6f,keepContainer ? 1.1f : .35f,() => landed++);
            Spawned?.Invoke(result);
        }
        if (!keepContainer)
        {
            if (TryGetComponent<Item>(out var self)) self.Remove();
            else Destroy(gameObject);
            yield break;
        }
        item.Busy=false;
        yield return new WaitUntil(() => landed>=spawned);
        Finished?.Invoke();
    }
}
