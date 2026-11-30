using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

[Serializable] public class HintTiming { public float note=30f, item=60f, second=90f; }

public class HintSystem : MonoBehaviour
{
    public HintTiming timing=new HintTiming();
    public TMP_Text noteText;
    public GameObject notePanel;
    public TableManager table;
    public ToolBar tools;
    float idle;
    LevelDef level;
    Reachability reach;
    ElementTracker tracker;
    readonly List<ItemView> highlighted=new List<ItemView>();
    bool secondHighlighted;

    public void Configure(LevelDef data, Reachability reachability, ElementTracker elements, InteractionResolver resolver)
    {
        level=data; reach=reachability; tracker=elements;
        resolver.Acted += ResetTimer;
        ResetTimer();
    }

    public void ResetTimer()
    {
        idle=0;
        if (notePanel) notePanel.SetActive(false);
        foreach (var item in highlighted) if (item) item.SetHint(false);
        highlighted.Clear();
        secondHighlighted=false;
        if (tools) tools.ClearSelection();
    }

    public void ShowHint() { idle=Mathf.Max(idle,timing.note); }

    void Update()
    {
        if (level == null) return;
        idle+=Time.deltaTime;
        var progress=reach.Evaluate(table.Counts(),tracker.Found);
        RouteProgress chosen=null;
        string element=null;
        foreach (var target in level.targets)
            if (progress.TryGetValue(target,out chosen)) { element=target; break; }
        if (chosen == null) { if (notePanel) notePanel.SetActive(false); return; }
        if (idle>=timing.note)
        {
            if (notePanel) notePanel.SetActive(true);
            var hint=level.HintFor(element,chosen.route.box);
            if (noteText && hint != null) noteText.text=hint.text;
        }
        if (idle>=timing.item && highlighted.Count==0)
        {
            Highlight(chosen.nextStep.a);
            if (highlighted.Count==0) Highlight(chosen.nextStep.b);
        }
        if (idle>=timing.second && !secondHighlighted)
        {
            if (IsTool(chosen.nextStep.b)) tools.HintTool(chosen.nextStep.b);
            else Highlight(chosen.nextStep.b);
            secondHighlighted=true;
        }
    }

    void Highlight(string id)
    {
        foreach (var item in table.Items)
            if (item && item.Id==id && !highlighted.Contains(item))
            { item.SetHint(true); highlighted.Add(item); return; }
    }
    static bool IsTool(string id) => id=="knife" || id=="blender" || id=="torch" || id=="battery";
}
