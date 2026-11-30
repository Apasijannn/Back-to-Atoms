using System;
using UnityEngine;

[Serializable] public class ItemDef { public string id, name, category, element; }
[Serializable] public class RecipeDef { public string a, b; public string[] @out; }
[Serializable] public class RouteDef { public string element; public int box; public RecipeDef[] steps; }
[Serializable] public class CountDef { public string id; public int count; }
[Serializable] public class Box2Def { public string element; public CountDef[] items; }
[Serializable] public class HintDef { public string element; public int box; public string text; }
[Serializable] public class ElementCardDef { public string symbol, name, fact; public int number; }
[Serializable] public class LevelDef
{
    public int levelId;
    public string name;
    public string[] targets;
    public ItemDef[] items;
    public RecipeDef[] recipes;
    public RouteDef[] routes;
    public CountDef[] box1;
    public Box2Def[] box2;
    public HintDef[] hints;
    public ElementCardDef[] elementCards;

    public ItemDef Item(string id) => Array.Find(items, x => x.id == id);
    public Box2Def BoxFor(string element) => Array.Find(box2, x => x.element == element);
    public HintDef HintFor(string element, int box) => Array.Find(hints, x => x.element == element && x.box == box);
    public ElementCardDef CardFor(string element) => Array.Find(elementCards, x => x.symbol == element);
}
[Serializable] public class ToolTrashRule { public string tool, category, output; public bool consume; }
[Serializable] public class CombineTrashRule { public string output; public bool consume; }
[Serializable] public class TrashRulesDef
{
    public ToolTrashRule[] toolRules;
    public CombineTrashRule combineWithoutRecipe;
    public string[] unchangedCategories;
}

public static class GameData
{
    public static LevelDef LoadLevel(TextAsset asset)
    {
        if (!asset) throw new ArgumentNullException(nameof(asset), "Data level belum dipasang.");
        var level = JsonUtility.FromJson<LevelDef>(asset.text);
        if (level == null || level.items == null || level.recipes == null || level.routes == null)
            throw new FormatException("Data level tidak lengkap: " + asset.name);
        return level;
    }

    public static TrashRulesDef LoadTrashRules(TextAsset asset)
    {
        if (!asset) throw new ArgumentNullException(nameof(asset), "Aturan sampah belum dipasang.");
        var rules = JsonUtility.FromJson<TrashRulesDef>(asset.text);
        if (rules == null || rules.toolRules == null || rules.combineWithoutRecipe == null)
            throw new FormatException("Aturan sampah tidak lengkap: " + asset.name);
        return rules;
    }
}
