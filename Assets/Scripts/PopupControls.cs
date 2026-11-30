using UnityEngine;

public class PopupControls : MonoBehaviour
{
    public void Close() { gameObject.SetActive(false); }
    public void ToggleFullscreen() { Screen.fullScreen=!Screen.fullScreen; }
}
