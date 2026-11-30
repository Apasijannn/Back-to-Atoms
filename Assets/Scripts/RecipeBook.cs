using System;
using System.Collections.Generic;

public struct InteractionResult
{
    public bool consumeTarget, consumeOther, hasEffect;
    public string[] outputs;
}

public class RecipeBook
{
    readonly Dictionary<string,RecipeDef> recipes = new Dictionary<string,RecipeDef>();
    readonly TrashRulesDef trash;
    readonly LevelDef level;
    static readonly HashSet<string> Tools = new HashSet<string> { "knife", "blender", "torch", "battery" };

    public RecipeBook(LevelDef level, TrashRulesDef trash)
    {
        this.level = level;
        this.trash = trash;
        foreach (var recipe in level.recipes) recipes[Key(recipe.a, recipe.b)] = recipe;
    }

    static string Key(string a, string b) => string.CompareOrdinal(a,b) < 0 ? a + "|" + b : b + "|" + a;
    public RecipeDef Find(string a, string b) => recipes.TryGetValue(Key(a,b), out var found) ? found : null;

    public InteractionResult Resolve(string target, string input)
    {
        var recipe = Find(target,input);
        if (recipe != null) return new InteractionResult { consumeTarget=true, consumeOther=!Tools.Contains(input), hasEffect=true, outputs=recipe.@out };
        var targetDef = level.Item(target);
        var otherDef = level.Item(input);
        if (targetDef == null) throw new ArgumentException("Barang tidak dikenal: " + target);
        if (Array.IndexOf(trash.unchangedCategories,targetDef.category) >= 0 ||
            (otherDef != null && Array.IndexOf(trash.unchangedCategories,otherDef.category) >= 0))
            return default;
        if (Tools.Contains(input))
        {
            var rule = Array.Find(trash.toolRules,x => x.tool == input && x.category == targetDef.category);
            if (rule == null) return default;
            return new InteractionResult { consumeTarget=rule.consume, hasEffect=rule.consume,
                outputs=string.IsNullOrEmpty(rule.output) ? Array.Empty<string>() : new[] { rule.output } };
        }
        if (otherDef == null) throw new ArgumentException("Barang tidak dikenal: " + input);
        return new InteractionResult { consumeTarget=true,consumeOther=true,hasEffect=true,
            outputs=new[] { trash.combineWithoutRecipe.output } };
    }
}
