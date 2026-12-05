using UnityEngine;

// Memasang ToonSettings saat scene dibuka, termasuk di build WebGL.
// Objek ini dibuat Build Game. Pengaturannya sendiri diubah di file ToonSettings.asset, bukan di sini.
[ExecuteAlways]
public class ToonLook : MonoBehaviour
{
    public ToonSettings settings;

    void OnEnable()
    {
        if (settings) settings.Apply();
    }
}
