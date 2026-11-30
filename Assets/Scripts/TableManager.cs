using System;
using System.Collections.Generic;
using UnityEngine;

public class TableManager : MonoBehaviour
{
    public ItemVisualLibrary visuals;
    public Transform itemsRoot;
    public event Action<ItemView> ItemSpawned;
    public event Action Changed;
    readonly List<ItemView> items = new List<ItemView>();
    LevelDef level;
    int mutationDepth;
    bool dirty;

    public IReadOnlyList<ItemView> Items => items;
    public void Configure(LevelDef data) { level = data; Clear(); }

    public ItemView Spawn(string id, Vector3? at = null)
    {
        var definition = level.Item(id);
        if (definition == null) throw new ArgumentException("ID barang tidak ditemukan: " + id);
        var prefab = visuals.Resolve(definition);
        if (!prefab) throw new InvalidOperationException("Prefab kategori belum tersedia: " + definition.category);
        var position = at ?? NextPosition();
        var view = Instantiate(prefab, position, Quaternion.identity, itemsRoot);
        view.Initialize(definition);
        items.Add(view);
        ItemSpawned?.Invoke(view);
        MarkChanged();
        return view;
    }

    public void Remove(ItemView view)
    {
        if (!view || !items.Remove(view)) return;
        Destroy(view.gameObject);
        MarkChanged();
    }

    public void Clear()
    {
        foreach (var item in items) if (item) Destroy(item.gameObject);
        items.Clear();
        MarkChanged();
    }

    public void BeginMutation() { mutationDepth++; }
    public void EndMutation()
    {
        mutationDepth = Mathf.Max(0,mutationDepth-1);
        if (mutationDepth == 0 && dirty) { dirty = false; Changed?.Invoke(); }
    }
    void MarkChanged()
    {
        if (mutationDepth > 0) dirty = true;
        else Changed?.Invoke();
    }

    public Dictionary<string,int> Counts()
    {
        var result = new Dictionary<string,int>();
        foreach (var item in items)
        {
            if (!item || item.Definition.category == "trash") continue;
            if (!result.ContainsKey(item.Id)) result[item.Id] = 0;
            result[item.Id]++;
        }
        return result;
    }

    Vector3 NextPosition()
    {
        int n = items.Count;
        return new Vector3(-3.6f + (n % 5) * 1.8f, .8f, -1.5f + ((n / 5) % 4) * 1.65f);
    }
}
