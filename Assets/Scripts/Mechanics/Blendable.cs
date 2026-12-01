using UnityEngine;

// Barang yang bisa dimasukkan ke blender. Barang tanpa komponen ini selalu ditolak.
[RequireComponent(typeof(TableItem))]
public class Blendable : MonoBehaviour
{
    // None: barang hanya berputar, lalu keluar lagi tanpa berubah.
    public enum Result { None, Slurry, Powder, Fragments }

    public Result result=Result.Fragments;
    [Tooltip("Warna bubur, serbuk, atau fragmennya.")]
    public Material material;
    [Tooltip("Barang besar ditolak. Potongannya tetap bisa masuk.")]
    public bool tooBig;

    public void CopyFrom(Blendable source)
    {
        result=source.result;
        material=source.material;
        tooBig=false;
    }
}
