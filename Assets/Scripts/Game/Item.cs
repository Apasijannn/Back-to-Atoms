using System;
using UnityEngine;

// Identitas barang di meja. Aturan interaksinya dibaca dari Catalog lewat id.
[RequireComponent(typeof(TableItem))]
public class Item : MonoBehaviour
{
    public string id;

    // Barang muncul atau berubah. Dipakai untuk kartu unsur dan kirim ulang.
    public static event Action<Item> Announced;
    public static event Action<Item> Removed;

    public ItemDef Def => Catalog.Get(id);
    public TableItem Table { get; private set; }
    // Progres blowtorch untuk tahap sekarang. Tidak turun saat klik dilepas.
    public float Heat { get; set; }
    // Kartu baru diumumkan setelah barang keluar, misalnya dari blender.
    public bool DeferAnnounce { get; set; }
    public bool Leaving { get; private set; }

    void Awake() { Table=GetComponent<TableItem>(); }

    void Start()
    {
        if (!DeferAnnounce) Announce();
    }

    public void Announce()
    {
        DeferAnnounce=false;
        Announced?.Invoke(this);
    }

    // Barang menjadi id lain di tempat yang sama, misalnya pisang menjadi arang.
    public void Become(string next)
    {
        id=next;
        name=next;
        Heat=0f;
        Announce();
    }

    // Dihapus dari meja. Dipanggil sebelum Destroy supaya pengecekan kirim ulang tidak menghitungnya lagi.
    public void Remove(float delay=0f)
    {
        if (Leaving) return;
        Leaving=true;
        Removed?.Invoke(this);
        if (delay<=0f)
        {
            gameObject.SetActive(false);
            Destroy(gameObject);
        }
        else Destroy(gameObject,delay);
    }

    // Warna hasil umum mengikuti barang asal, misalnya serbuk dari gelas.
    public void Tint(Color color)
    {
        foreach (var part in GetComponentsInChildren<Renderer>(true))
        {
            if (part is ParticleSystemRenderer) continue;
            var materials=part.materials;
            foreach (var material in materials)
                if (material.HasProperty("_BaseColor") && material.GetFloat("_ZWrite")>.5f)
                    material.SetColor("_BaseColor",Color.Lerp(color,material.GetColor("_BaseColor"),.15f));
            part.materials=materials;
        }
    }

    void OnDestroy()
    {
        if (!Leaving)
        {
            Leaving=true;
            Removed?.Invoke(this);
        }
    }
}
