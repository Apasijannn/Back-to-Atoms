using System;
using UnityEngine;

public class InteractionResolver : MonoBehaviour
{
    public TableManager table;
    public event Action Acted;
    public event Action<string> ToolUsed;
    RecipeBook book;
    public void Configure(RecipeBook recipes) { book = recipes; }

    public void Interact(ItemView target, string input, ItemView other = null)
    {
        if (!target || book == null || (other && target == other)) return;
        var result = book.Resolve(target.Id,input);
        Vector3 position = target.transform.position;
        table.BeginMutation();
        if (result.consumeTarget) table.Remove(target);
        else target.Bounce();
        if (result.consumeOther && other) table.Remove(other);
        if (result.outputs != null)
            for (int i=0; i<result.outputs.Length; i++)
            {
                var spawned=table.Spawn(result.outputs[i],position + Vector3.right * (i * .7f));
                if (IsTool(input)) spawned.Flash(ToolColor(input));
            }
        if (!result.consumeTarget && IsTool(input)) target.Flash(ToolColor(input));
        table.EndMutation();
        if (IsTool(input))
            ToolUsed?.Invoke(input);
        Acted?.Invoke();
    }
    static bool IsTool(string id) => id=="knife" || id=="blender" || id=="torch" || id=="battery";
    static Color ToolColor(string id) => id=="knife" ? new Color(.9f,.9f,.9f) : id=="blender" ? new Color(.725f,.639f,.91f) : new Color(.31f,.765f,.969f);
}
