using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class BoxSpawner : MonoBehaviour
{
    public TableManager table;
    public GameObject boxPrefab;
    LevelDef level;
    Reachability reachability;
    ElementTracker tracker;
    bool spawning;
    int boxCount;

    public void Configure(LevelDef data, Reachability reach, ElementTracker elements)
    {
        level=data; reachability=reach; tracker=elements;
        table.Changed += Check;
    }

    public void SpawnBox1()
    {
        spawning=true;
        ShowBox("BOX 1");
        table.BeginMutation();
        foreach (var entry in level.box1)
            for (int i=0;i<entry.count;i++) table.Spawn(entry.id);
        table.EndMutation();
        spawning=false;
        Check();
    }

    void Check()
    {
        if (spawning || level == null) return;
        var missing=reachability.Unreachable(table.Counts(),tracker.Found);
        if (missing.Count == 0) return;
        var combined=new Dictionary<string,int>();
        foreach (var element in missing)
        {
            var box=level.BoxFor(element);
            if (box == null) continue;
            foreach (var entry in box.items)
            {
                if (!combined.ContainsKey(entry.id)) combined[entry.id]=0;
                combined[entry.id]+=entry.count;
            }
        }
        if (combined.Count == 0) return;
        spawning=true;
        StartCoroutine(DeliverBox2(combined));
    }

    IEnumerator DeliverBox2(Dictionary<string,int> combined)
    {
        ShowBox("BOX 2");
        yield return new WaitForSeconds(.42f);
        table.BeginMutation();
        foreach (var entry in combined)
            for (int i=0;i<entry.Value;i++) table.Spawn(entry.Key);
        table.EndMutation();
        spawning=false;
    }

    void ShowBox(string title)
    {
        if (!boxPrefab) return;
        var box=Instantiate(boxPrefab,new Vector3(-6.6f,3f,-1.3f + boxCount*.8f),Quaternion.identity);
        boxCount++;
        var label=box.GetComponentInChildren<TextMeshPro>();
        if (label) label.text=title;
        StartCoroutine(Drop(box.transform));
    }

    IEnumerator Drop(Transform box)
    {
        Vector3 end=box.position; end.y=.45f;
        for (float t=0;t<.4f;t+=Time.deltaTime)
        {
            if (!box) yield break;
            box.position=Vector3.Lerp(box.position,end,Mathf.Min(1,t/.4f));
            yield return null;
        }
        if (box) box.position=end;
    }
}
