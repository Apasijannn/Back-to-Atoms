using System;
using UnityEngine;

[CreateAssetMenu(menuName = "Urai/Item Visual Library")]
public class ItemVisualLibrary : ScriptableObject
{
    [Serializable] public class Entry { public string id; public ItemView prefab; }
    [Serializable] public class CategoryFallback { public string category; public ItemView prefab; }
    public Entry[] items;
    public CategoryFallback[] fallbacks;

    public ItemView Resolve(ItemDef item)
    {
        if (items != null)
            foreach (var entry in items)
                if (entry.id == item.id && entry.prefab) return entry.prefab;
        if (fallbacks != null)
            foreach (var fallback in fallbacks)
                if (fallback.category == item.category && fallback.prefab) return fallback.prefab;
        return null;
    }
}
