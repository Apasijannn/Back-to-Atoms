using System;
using System.Collections.Generic;
using UnityEngine;

// Prefab untuk setiap id barang. Dibuat lewat menu Tools → Back to Atoms → Build Game.
// Prefab final buatan tim bisa dipasang di sini tanpa mengubah kode.
[CreateAssetMenu(menuName="Back to Atoms/Item Library")]
public class ItemLibrary : ScriptableObject
{
    [Serializable]
    public struct Entry
    {
        public string id;
        public Item prefab;
    }

    public List<Entry> items=new List<Entry>();
    public TableItem box;

    Dictionary<string,Item> lookup;

    public Item Prefab(string id)
    {
        if (lookup==null)
        {
            lookup=new Dictionary<string,Item>();
            foreach (var entry in items) if (entry.prefab) lookup[entry.id]=entry.prefab;
        }
        return lookup.TryGetValue(id,out var prefab) ? prefab : null;
    }

    public Item Spawn(string id,Vector3 position,Quaternion rotation,Transform parent)
    {
        var prefab=Prefab(id);
        if (!prefab)
        {
            Debug.LogError("ItemLibrary: prefab untuk '"+id+"' belum ada. Jalankan Tools → Back to Atoms → Build Game.");
            return null;
        }
        var item=Instantiate(prefab,position,rotation,parent);
        item.id=id;
        item.name=id;
        return item;
    }
}
