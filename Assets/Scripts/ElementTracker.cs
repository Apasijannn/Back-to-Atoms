using System;
using System.Collections.Generic;

public class ElementTracker
{
    public event Action<ElementCardDef> Discovered;
    public event Action Completed;
    readonly LevelDef level;
    readonly HashSet<string> found = new HashSet<string>();
    public IReadOnlyCollection<string> Found => found;

    public ElementTracker(LevelDef level, bool loadSaved = true)
    {
        this.level = level;
        if (loadSaved)
            foreach (var target in level.targets)
                if (SaveSystem.Found(level.levelId,target)) found.Add(target);
    }

    public bool Has(string element) => found.Contains(element);
    public bool Observe(ItemDef item)
    {
        if (item == null || string.IsNullOrEmpty(item.element) || Array.IndexOf(level.targets,item.element) < 0 || !found.Add(item.element))
            return false;
        SaveSystem.SetFound(level.levelId,item.element);
        Discovered?.Invoke(level.CardFor(item.element));
        if (found.Count == level.targets.Length) Completed?.Invoke();
        return true;
    }
}
