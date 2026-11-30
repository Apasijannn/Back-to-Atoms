using System;
using System.Collections.Generic;
using System.Linq;

public class RouteProgress
{
    public RouteDef route;
    public RecipeDef nextStep;
}

public class Reachability
{
    readonly LevelDef level;
    static readonly HashSet<string> Tools = new HashSet<string> { "knife", "blender", "torch", "battery" };
    public Reachability(LevelDef level) { this.level = level; }

    public Dictionary<string,RouteProgress> Evaluate(IDictionary<string,int> table, IReadOnlyCollection<string> found)
    {
        var result = new Dictionary<string,RouteProgress>();
        foreach (var target in level.targets)
        {
            if (found.Contains(target)) continue;
            foreach (var route in level.routes)
            {
                if (route.element != target) continue;
                var progress = CheckRoute(route,table);
                if (progress != null) { result[target] = progress; break; }
            }
        }
        // TODO: Per-element reachability does not account for two elements competing for the same item.
        return result;
    }

    public List<string> Unreachable(IDictionary<string,int> table, IReadOnlyCollection<string> found)
    {
        var reachable = Evaluate(table,found);
        var missing = new List<string>();
        foreach (var target in level.targets)
            if (!found.Contains(target) && !reachable.ContainsKey(target)) missing.Add(target);
        return missing;
    }

    public RouteProgress CheckRoute(RouteDef route, IDictionary<string,int> table)
    {
        for (int k=route.steps.Length-1; k>=0; k--)
        {
            var needed = new Dictionary<string,int>();
            var produced = new Dictionary<string,int>();
            for (int i=k;i<route.steps.Length;i++)
            {
                AddInput(needed,route.steps[i].a);
                AddInput(needed,route.steps[i].b);
                foreach (var output in route.steps[i].@out) Add(produced,output);
            }
            foreach (var output in produced)
                if (needed.ContainsKey(output.Key)) needed[output.Key] -= output.Value;
            bool enough = true;
            foreach (var requirement in needed)
                if (requirement.Value > 0 && (!table.TryGetValue(requirement.Key,out var count) || count < requirement.Value))
                { enough = false; break; }
            if (enough) return new RouteProgress { route=route, nextStep=route.steps[k] };
        }
        return null;
    }

    static void AddInput(Dictionary<string,int> map,string id) { if (!Tools.Contains(id)) Add(map,id); }
    static void Add(Dictionary<string,int> map,string id)
    {
        if (!map.ContainsKey(id)) map[id]=0;
        map[id]++;
    }
}
