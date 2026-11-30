using System;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class ToolBar : MonoBehaviour
{
    public string Selected { get; private set; }
    public DragController drag;
    public Button[] buttons;
    public Color[] baseColors;
    public Sprite[] optionalIcons;
    public event Action<string> SelectionChanged;
    public readonly string[] ids = { "knife", "blender", "torch", "battery" };

    void Update()
    {
        for (int i=0;i<4;i++)
            if (Input.GetKeyDown(KeyCode.Alpha1 + i)) Select(ids[i]);
    }

    public void Select(string id)
    {
        Selected = id;
        for (int i=0;i<buttons.Length;i++)
            if (buttons[i]) buttons[i].image.color = ids[i] == id ? new Color(.435f,.659f,.863f) :
                (baseColors != null && i < baseColors.Length ? baseColors[i] : Color.white);
        SelectionChanged?.Invoke(id);
    }

    public void ClearSelection() => Select(null);
    public void HintTool(string id)
    {
        for(int i=0;i<buttons.Length;i++)
            if(buttons[i] && ids[i]==id) buttons[i].image.color=new Color(.435f,.659f,.863f);
    }
}

public class ToolButton : MonoBehaviour, IBeginDragHandler, IEndDragHandler
{
    public string toolId;
    public ToolBar bar;
    public void Select() { bar.Select(toolId); }
    public void OnBeginDrag(PointerEventData eventData) { bar.Select(toolId); bar.drag.BeginToolDrag(toolId); }
    public void OnEndDrag(PointerEventData eventData) { bar.drag.EndToolDrag(eventData.position); }
}
