using UnityEngine;

// Penanda alat atau blender di meja, dipakai di scene Gameplay dan Tutorial. Geser dan putar penanda ini di Scene view.
// Arah penanda menjadi arah alat saat rebah di meja. Posisinya menjadi tempat badan baterai muncul,
// dan tempat pisau atau blowtorch turun kalau diganti alat lain sebelum sempat ditaruh.
// Bayangan alat di dalamnya hanya untuk editor, jadi disembunyikan saat game berjalan.
[SelectionBase]
public class ToolPlace : MonoBehaviour
{
    public ToolType type;

    void Awake()
    {
        foreach (var part in GetComponentsInChildren<Renderer>(true)) part.enabled=false;
    }
}
