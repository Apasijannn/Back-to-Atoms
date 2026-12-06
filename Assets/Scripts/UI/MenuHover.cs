using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Keeps the option aligned with the table when the pointer moves between rows.
[RequireComponent(typeof(Button))]
public class MenuHover : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler,
    ISelectHandler, IDeselectHandler
{
    public TMP_Text label;
    public GameObject arrow;
    public Color idleColor;
    public Color highlightedColor;

    Button button;
    bool hovered;
    bool keyboardSelected;
    static float nextHoverSound;

    void Awake() => button = GetComponent<Button>();

    void OnEnable() => Refresh();

    public void OnPointerEnter(PointerEventData eventData)
    {
        bool entered = !hovered;
        hovered = true;
        Refresh();
        if (!entered || !button.IsInteractable() || Time.unscaledTime < nextHoverSound) return;
        nextHoverSound = Time.unscaledTime + .08f;
        Sfx.Play(Sfx.Kind.MenuHover);
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        hovered = false;
        Refresh();
    }

    public void OnSelect(BaseEventData eventData)
    {
        keyboardSelected = eventData is AxisEventData;
        Refresh();
    }

    public void OnDeselect(BaseEventData eventData)
    {
        keyboardSelected = false;
        Refresh();
    }

    void OnDisable()
    {
        hovered = false;
        keyboardSelected = false;
        Refresh();
    }

    void Refresh()
    {
        bool highlight = (hovered || keyboardSelected) && button.IsInteractable();
        label.color = highlight ? highlightedColor : idleColor;
        arrow.SetActive(highlight);
    }
}
