using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Tombol alat di toolbar. Titik kecil tampil saat alat ada di meja, dan cincin tampil saat alat dipegang.
public class ToolButton : MonoBehaviour, IPointerEnterHandler, IPointerExitHandler
{
    public Button button;
    public Image ring;
    public Image dot;
    public RectTransform icon;

    public TMP_Text tooltip;

    Image tooltipBackground;
    float target=1f;

    void Awake()
    {
        if (!tooltip || !button || button.targetGraphic is not Image slot) return;

        var label = tooltip.rectTransform;
        tooltipBackground = new GameObject("Tooltip background", typeof(RectTransform), typeof(Image)).GetComponent<Image>();
        var background = tooltipBackground.rectTransform;
        background.SetParent(label.parent, false);
        background.anchorMin = label.anchorMin;
        background.anchorMax = label.anchorMax;
        background.pivot = label.pivot;
        background.anchoredPosition = label.anchoredPosition;
        background.sizeDelta = label.sizeDelta;
        background.SetSiblingIndex(label.GetSiblingIndex());
        tooltipBackground.sprite = slot.sprite;
        tooltipBackground.type = Image.Type.Sliced;
        tooltipBackground.pixelsPerUnitMultiplier = slot.pixelsPerUnitMultiplier;
        tooltipBackground.color = new Color32(251, 241, 214, 255);
        tooltipBackground.raycastTarget = false;
        ShowTooltip(false);
    }

    public void OnPointerEnter(PointerEventData eventData) => ShowTooltip(button && button.IsInteractable());
    public void OnPointerExit(PointerEventData eventData) => ShowTooltip(false);
    void OnDisable() => ShowTooltip(false);

    void ShowTooltip(bool show)
    {
        if (tooltipBackground) tooltipBackground.gameObject.SetActive(show);
        if (tooltip) tooltip.gameObject.SetActive(show);
    }

    public void SetState(bool onTable,bool active)
    {
        if (ring) ring.enabled=active;
        if (dot) dot.enabled=onTable;
        target=active ? 1.12f : 1f;
    }

    void Update()
    {
        if (!icon) return;
        float scale=Mathf.MoveTowards(icon.localScale.x,target,Time.unscaledDeltaTime*1.5f);
        icon.localScale=Vector3.one*scale;
    }
}
