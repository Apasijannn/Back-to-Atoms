using UnityEngine;

// Barang hasil blender. Satu prefab dipakai untuk semua bahan, jadi warnanya diganti lewat material.
[RequireComponent(typeof(TableItem))]
public class BlendResult : MonoBehaviour
{
    [Tooltip("Bagian yang warnanya mengikuti bahan.")]
    public Renderer[] parts;
    [Tooltip("Gelas beker. Disembunyikan selama isinya ada di dalam blender.")]
    public GameObject container;

    public void SetMaterial(Material material)
    {
        if (!material) return;
        foreach (var part in parts) part.sharedMaterial=material;
    }

    public void ShowContainer(bool show)
    {
        if (container) container.SetActive(show);
    }
}
