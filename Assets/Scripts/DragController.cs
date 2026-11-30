using UnityEngine;
using UnityEngine.EventSystems;

public class DragController : MonoBehaviour
{
    public Camera gameCamera;
    public InteractionResolver resolver;
    public ToolBar tools;
    ItemView draggedItem;
    string draggedTool;
    Vector3 startPosition;
    readonly Plane tablePlane = new Plane(Vector3.up, new Vector3(0,.8f,0));

    void Update()
    {
        if (Input.GetMouseButtonDown(0) && (EventSystem.current == null || !EventSystem.current.IsPointerOverGameObject()))
        {
            var hit = Pick(Input.mousePosition);
            if (hit)
            {
                if (!string.IsNullOrEmpty(tools.Selected))
                {
                    resolver.Interact(hit,tools.Selected);
                    tools.ClearSelection();
                    return;
                }
                draggedItem = hit;
                startPosition = hit.transform.position;
            }
        }
        if (draggedItem && Input.GetMouseButton(0))
        {
            var ray = gameCamera.ScreenPointToRay(Input.mousePosition);
            if (tablePlane.Raycast(ray,out float distance)) draggedItem.transform.position = ray.GetPoint(distance);
        }
        if (draggedItem && Input.GetMouseButtonUp(0))
        {
            var target = PickOther(Input.mousePosition,draggedItem);
            if (target && target != draggedItem) resolver.Interact(target,draggedItem.Id,draggedItem);
            else draggedItem.transform.position = startPosition;
            draggedItem = null;
        }
    }

    ItemView Pick(Vector2 screen)
    {
        var ray = gameCamera.ScreenPointToRay(screen);
        if (Physics.Raycast(ray,out var hit,100f)) return hit.collider.GetComponentInParent<ItemView>();
        return null;
    }

    ItemView PickOther(Vector2 screen,ItemView excluded)
    {
        var hits=Physics.RaycastAll(gameCamera.ScreenPointToRay(screen),100f);
        foreach (var hit in hits)
        {
            var view=hit.collider.GetComponentInParent<ItemView>();
            if (view && view!=excluded) return view;
        }
        return null;
    }

    public void BeginToolDrag(string tool) { draggedTool = tool; }
    public void EndToolDrag(Vector2 screen)
    {
        var hit = Pick(screen);
        if (hit && draggedTool != null) resolver.Interact(hit,draggedTool);
        draggedTool = null;
        tools.ClearSelection();
    }
}
