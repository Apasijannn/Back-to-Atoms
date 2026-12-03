using System;
using System.Collections.Generic;
using UnityEngine;

// Hanya untuk scene tes visual. Menampilkan sebagian objek dari satu model FBX,
// misalnya kamera yang tinggal baterainya saja. Ganti state lewat dropdown di Inspector.
// State diterapkan lagi tiap scene dibuka, supaya objek baru dari FBX yang diganti ikut diatur.
[ExecuteAlways]
public class StatePreview : MonoBehaviour
{
    [Serializable]
    public class State
    {
        public string name;
        [Tooltip("Nama objek di FBX yang ditampilkan. Nama grup ikut menampilkan semua isinya.")]
        public List<string> parts=new List<string>();
    }

    [Tooltip("Model FBX yang diatur.")]
    public Transform model;
    [Tooltip("Objek yang selalu disembunyikan, misalnya lantai dari file Blender.")]
    public List<string> alwaysHidden=new List<string>();
    public List<State> states=new List<State>();
    [Tooltip("-1 berarti semua objek ditampilkan.")]
    public int current=-1;

    public string CurrentName => current>=0 && current<states.Count ? states[current].name : "Semua";

    void OnEnable() => Apply();

    public void Apply()
    {
        if (!model) return;
        var shown=current>=0 && current<states.Count ? new HashSet<string>(states[current].parts) : null;
        var hidden=new HashSet<string>(alwaysHidden);
        foreach (var part in model.GetComponentsInChildren<Transform>(true))
        {
            if (part==model) continue;
            // Kamera dan lampu dari Blender tidak boleh ikut menerangi scene.
            if (part.GetComponent<Camera>() || part.GetComponent<Light>())
            {
                if (part.gameObject.activeSelf) part.gameObject.SetActive(false);
                continue;
            }
            // Yang dimatikan hanya renderer-nya, supaya isi grup tetap bisa tampil walau induknya disembunyikan.
            var renderer=part.GetComponent<Renderer>();
            if (!renderer) continue;
            bool visible=!Listed(part,hidden) && (shown==null || Listed(part,shown));
            if (renderer.enabled!=visible) renderer.enabled=visible;
        }
    }

    // Objek dianggap masuk daftar kalau namanya, atau nama salah satu induknya, ada di daftar.
    bool Listed(Transform part,HashSet<string> names)
    {
        for (var node=part;node && node!=model;node=node.parent)
            if (names.Contains(node.name)) return true;
        return false;
    }
}
