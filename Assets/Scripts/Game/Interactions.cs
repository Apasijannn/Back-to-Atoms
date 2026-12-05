using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Menjalankan hasil interaksi dari Catalog: urutan aturan di DESIGN_SYSTEM 3.1 dan transisi di 7.8.
// Input barang dikunci sebentar, efek dijalankan, model diganti saat tertutup efek, lalu hasil muncul.
public class Interactions : MonoBehaviour
{
    public static Interactions Instance { get; private set; }

    public ItemLibrary library;
    public Transform itemsRoot;

    public event Action<string> Message;

    // Genangan yang sedang membesar saat barang meleleh di meja.
    readonly Dictionary<Item,Item> puddles=new Dictionary<Item,Item>();
    float nextParticle;
    Item unchangedHeatTarget;
    float unchangedHeatTime;

    void Awake() { Instance=this; }

    public void Say(string text) => Message?.Invoke(text);

    public Item Spawn(string id,Vector3 position,Item source=null)
    {
        var item=library.Spawn(id,new Vector3(position.x,0f,position.z),Quaternion.identity,itemsRoot);
        if (item) item.TraceFrom(source);
        return item;
    }

    public void ReportUnchanged(Item item,ToolType tool)
    {
        string name=item.Def.name.ToLowerInvariant();
        Say(tool switch
        {
            ToolType.Hand => $"The {name} didn't open.",
            ToolType.Knife => $"The knife can't cut the {name}.",
            ToolType.Torch => $"The {name} heated up, but didn't change form.",
            ToolType.Battery => $"The battery didn't change the {name}.",
            _ => $"The {name} came out of the blender unchanged.",
        });
    }

    public void EndHeating()
    {
        unchangedHeatTarget=null;
        unchangedHeatTime=0f;
    }

    public static Outcome Rule(Item item,ToolType tool) => item && item.Def!=null ? Catalog.Rule(item.Def,tool) : null;

    // ---------- Tangan ----------
    public void Hand(Item item,Vector3 point)
    {
        var outcome=Rule(item,ToolType.Hand);
        if (outcome==null || item.Table.Busy) return;
        if (outcome.change==Change.Open) Open(item,outcome.results);
        else
        {
            Effects.Play(outcome.fx,item,point);
            ReportUnchanged(item,ToolType.Hand);
        }
    }

    public void Open(Item item,string[] results)
    {
        var openable=item.GetComponent<Openable>();
        if (!openable) openable=item.gameObject.AddComponent<Openable>();
        openable.Open(results);
    }

    // ---------- Pisau ----------
    // Dipanggil saat garis pisau paling terang. x adalah posisi potong.
    public void Knife(Item item,Outcome outcome,float x,Vector3 point)
    {
        if (!item) return;
        switch (outcome.change)
        {
            case Change.Open:
                Open(item,outcome.results);
                break;
            case Change.Cut:
                Cut(item,outcome.results);
                break;
            case Change.Swap:
                Replace(item,outcome.becomes,outcome.tint);
                Sfx.Play(Sfx.Kind.Knife);
                break;
            case Change.Slice:
                var cuttable=item.GetComponent<Cuttable>();
                if (cuttable && cuttable.CanCut) cuttable.Cut(x);
                else
                {
                    Effects.Play(Fx.Wobble,item,point);
                    Say($"The {item.Def.name.ToLowerInvariant()} can't be cut any further.");
                }
                break;
            default:
                Effects.Play(outcome.fx==Fx.None ? Fx.Wobble : outcome.fx,item,point);
                if (string.IsNullOrEmpty(outcome.message)) ReportUnchanged(item,ToolType.Knife);
                else Say(outcome.message);
                break;
        }
    }

    void Cut(Item item,string[] results)
    {
        var bounds=item.Table.Bounds;
        var center=new Vector3(bounds.center.x,0f,bounds.center.z);
        Sfx.Play(Sfx.Kind.Knife);
        Item strips=null;
        for (int i=0;i<results.Length;i++)
        {
            var piece=Spawn(results[i],center,item);
            if (!piece) continue;
            if (piece.id=="kertas_gosok")
            {
                strips=piece;
                continue;
            }
            float side=results.Length==1 ? 0f : i-(results.Length-1)*.5f;
            piece.Table.SlideBy(Vector3.right*(side*.6f));
            piece.Table.Appear(1f);
        }
        item.Remove();
        if (strips)
        {
            var area=TableItem.TableArea;
            var extent=strips.Table.Bounds.extents;
            var landing=new Vector3(
                Mathf.Clamp(center.x-.76f,area.xMin+extent.x,area.xMax-extent.x),0f,
                Mathf.Clamp(center.z-.10f,area.yMin+extent.z,area.yMax-extent.z));
            strips.Table.HopTo(center+Vector3.up*(bounds.size.y*.5f),landing,1f,.04f);
        }
    }

    // Barang diganti di tempat, misalnya serbuk yang meleleh atau gas yang menyala.
    public Item Replace(Item item,string id,bool tint=false)
    {
        var position=item.transform.position;
        var next=Spawn(id,position,item);
        if (next)
        {
            if (tint) next.Tint(item.Def.color);
            next.transform.rotation=item.transform.rotation;
            next.Table.Appear(1f);
        }
        Effects.Smoke(item.Table.Bounds.center,6);
        item.Remove();
        return next;
    }

    // ---------- Blowtorch ----------
    // Dipanggil setiap frame selama api mengenai barang. Hasilnya true saat satu tahap selesai.
    public bool Heat(Item item,Vector3 point,float deltaTime)
    {
        // Genangan yang sedang membesar menutupi barang yang meleleh. Api yang kena genangan diteruskan ke barang asalnya,
        // supaya lelehnya tidak berhenti di tengah dan genangannya bisa dipakai, misalnya disetrum.
        foreach (var pair in puddles)
            if (pair.Value==item && pair.Key)
            {
                item=pair.Key;
                point=item.Table.Bounds.center;
                break;
            }
        var outcome=Rule(item,ToolType.Torch);
        if (outcome==null || item.Table.Busy || item.Leaving)
        {
            EndHeating();
            return false;
        }
        var heat=HeatFx.On(item);
        heat.SetCenter(point);
        heat.Heated();
        var bounds=item.Table.Bounds;
        var top=new Vector3(bounds.center.x,bounds.max.y,bounds.center.z);
        bool particle=Time.time>=nextParticle;
        if (particle) nextParticle=Time.time+.22f;

        if (!outcome.Transforms)
        {
            Ambient(item,outcome.fx,heat,top,particle,deltaTime);
            if (unchangedHeatTarget!=item)
            {
                unchangedHeatTarget=item;
                unchangedHeatTime=0f;
            }
            const float feedbackDelay=.55f;
            if (unchangedHeatTime<feedbackDelay)
            {
                unchangedHeatTime+=deltaTime;
                if (unchangedHeatTime>=feedbackDelay) ReportUnchanged(item,ToolType.Torch);
            }
            return false;
        }

        EndHeating();
        item.Heat=Mathf.Min(1f,item.Heat+deltaTime/Catalog.HeatTime);
        float p=item.Heat;
        switch (outcome.change)
        {
            case Change.Char:
            case Change.Ash:
                heat.SetChar(p*1.05f);
                if (particle) Effects.Smoke(top,3);
                break;
            case Change.Melt:
                item.Table.Squash=new Vector3(1f-.35f*p,1f-.8f*p,1f-.35f*p);
                Puddle(item,outcome).Table.Squash=Vector3.one*Mathf.Max(.01f,p);
                heat.SetGlowColor(new Color(1f,.55f,.2f));
                heat.Glow=p*.5f;
                if (particle) Effects.Bubbles(top,item.Def.color,2);
                break;
            case Change.Thaw:
                if (item.TryGetComponent<GlassContents>(out var thaw)) thaw.SetMelt(p);
                if (particle) Effects.Steam(top,2);
                break;
            case Change.Boil:
                if (item.TryGetComponent<GlassContents>(out var boil)) boil.SetWater(1f-p);
                if (particle) Effects.Steam(top,4);
                break;
            default:
                heat.SetGlowColor(new Color(1f,.5f,.15f));
                heat.Glow=p*.9f;
                if (particle) Effects.Bubbles(top,item.Def.color,2);
                break;
        }
        if (p<1f) return false;
        StartCoroutine(FinishHeat(item,outcome,top));
        return true;
    }

    // Respons saat barang tidak berubah: berpijar, membara, menghitam, dan lainnya.
    void Ambient(Item item,Fx fx,HeatFx heat,Vector3 top,bool particle,float deltaTime)
    {
        switch (fx)
        {
            case Fx.Glow:
                heat.SetGlowColor(new Color(1f,.42f,.12f));
                heat.Glow=Mathf.MoveTowards(heat.Glow,1f,deltaTime*1.6f);
                heat.FadeGlow=true;
                break;
            case Fx.Darken:
                heat.SetChar(Mathf.Min(.45f,heat.Char+deltaTime*.3f));
                if (particle) Effects.Smoke(top,2);
                break;
            case Fx.Ember: if (particle) Effects.Sparks(top,new Color(1f,.48f,.2f),3); break;
            case Fx.Steam: if (particle) Effects.Steam(top,2); break;
            case Fx.Bubble: if (particle) Effects.Bubbles(top,item.Def.color,3); break;
            case Fx.Glint: if (particle) Effects.Sparkle(top,2); break;
            case Fx.Flash:
                if (item.Heat<1f) { Effects.Play(Fx.Flash,item,top); item.Heat=1f; }
                break;
            case Fx.Drift: if (particle) item.Table.SlideBy(new Vector3(UnityEngine.Random.Range(-1f,1f),0f,.6f).normalized*.12f); break;
        }
    }

    Item Puddle(Item item,Outcome outcome)
    {
        if (puddles.TryGetValue(item,out var puddle) && puddle) return puddle;
        var bounds=item.Table.Bounds;
        puddle=Spawn(outcome.results[0],new Vector3(bounds.center.x,0f,bounds.center.z),item);
        puddle.DeferAnnounce=true;
        puddle.Table.Solid=false;
        puddle.Table.Busy=true;
        puddle.Table.Squash=Vector3.one*.01f;
        puddles[item]=puddle;
        return puddle;
    }

    IEnumerator FinishHeat(Item item,Outcome outcome,Vector3 top)
    {
        var table=item.Table;
        table.Busy=true;
        switch (outcome.change)
        {
            case Change.Char:
                HeatFx.On(item).CharFully();
                Effects.Smoke(top,16);
                Sfx.Play(Sfx.Kind.Sizzle);
                table.Busy=false;
                SpawnAround(item,outcome.results,top);
                item.Become(outcome.becomes);
                break;
            case Change.Ash:
                Effects.Smoke(top,24);
                Sfx.Play(Sfx.Kind.Sizzle);
                yield return new WaitForSeconds(.15f);
                var bounds=table.Bounds;
                var ash=Spawn("abu",new Vector3(bounds.center.x,0f,bounds.center.z),item);
                if (ash) ash.Table.Appear(Mathf.Clamp(bounds.size.x/1.2f,.5f,1.1f));
                yield return table.Resize(1f,0f,.35f);
                item.Remove();
                break;
            case Change.Melt:
                var puddle=Puddle(item,outcome);
                puddles.Remove(item);
                puddle.Table.Squash=Vector3.one;
                puddle.Table.Solid=true;
                puddle.Table.Busy=false;
                Sfx.Play(Sfx.Kind.Bubble);
                yield return table.Resize(1f,0f,.25f);
                item.Remove();
                puddle.Announce();
                break;
            case Change.Thaw:
            case Change.Boil:
                Effects.Steam(top,10);
                Sfx.Play(Sfx.Kind.Sizzle);
                table.Busy=false;
                item.Become(outcome.becomes);
                break;
            case Change.Flare:
                Effects.Flash(top,item.Def.color);
                Sfx.Play(Sfx.Kind.Pop);
                yield return new WaitForSeconds(.1f);
                SpawnAround(item,outcome.results,top);
                table.Busy=false;
                if (outcome.becomes!=null) Replace(item,outcome.becomes);
                else item.Remove();
                break;
            case Change.Open:
                table.Busy=false;
                Effects.Flash(top,new Color(1f,.6f,.5f));
                Open(item,outcome.results);
                break;
            case Change.Split:
                table.Busy=false;
                SplitAt(item,outcome,top+Vector3.left*.5f,top+Vector3.right*.5f);
                break;
            default:
                Effects.Steam(top,8);
                Sfx.Play(Sfx.Kind.Pop);
                table.Busy=false;
                SpawnAround(item,outcome.results,top);
                Replace(item,outcome.becomes,outcome.tint);
                break;
        }
    }

    void SpawnAround(Item source,string[] ids,Vector3 top)
    {
        for (int i=0;i<ids.Length;i++)
        {
            var spot=top+Quaternion.Euler(0f,120f*i+30f,0f)*Vector3.forward*.45f;
            var result=Spawn(ids[i],spot,source);
            if (result) result.Table.HopTo(top,result.Table.FreeSpot(new Vector3(spot.x,0f,spot.z)),.3f,.25f);
        }
    }

    // ---------- Baterai Setrum ----------
    public IEnumerator Zap(Item item,BatteryRig rig)
    {
        var outcome=Rule(item,ToolType.Battery);
        if (outcome==null || item.Table.Busy || rig.Busy) yield break;
        var table=item.Table;
        table.Busy=true;
        yield return rig.Attach(table.Bounds);
        bool split=outcome.change==Change.Split;
        // Air turun sampai habis selama disetrum.
        var glass=split ? item.GetComponent<GlassContents>() : null;
        var zap=StartCoroutine(rig.Zap(split ? 1f : .55f));
        if (glass)
        {
            float start=glass.Water;
            for (float t=0f;t<1f;t+=Time.deltaTime/1f)
            {
                glass.SetWater(start*(1f-t));
                if (UnityEngine.Random.value<.3f) Effects.Bubbles(rig.BlackTip,Color.white,1);
                if (UnityEngine.Random.value<.3f) Effects.Bubbles(rig.RedTip,Color.white,1);
                yield return null;
            }
        }
        else yield return new WaitForSeconds(split ? 1f : .55f);
        if (zap!=null) yield return zap;
        if (!item)
        {
            rig.Release();
            yield break;
        }
        table.Busy=false;
        var bounds=table.Bounds;
        var top=new Vector3(bounds.center.x,bounds.max.y,bounds.center.z);
        switch (outcome.change)
        {
            case Change.Split:
                SplitAt(item,outcome,rig.BlackTip,rig.RedTip);
                break;
            case Change.Swap:
                Effects.Flash(top,Catalog.Get(outcome.becomes)?.color ?? Color.white);
                Replace(item,outcome.becomes);
                break;
            default:
                Effects.Play(outcome.fx,item,top);
                ReportUnchanged(item,ToolType.Battery);
                break;
        }
        rig.Release();
    }

    // Hasil muncul di capit hitam (−) dan capit merah (+).
    void SplitAt(Item item,Outcome outcome,Vector3 minus,Vector3 plus)
    {
        Sfx.Play(Sfx.Kind.Pop);
        if (outcome.minus!=null) SpawnAt(outcome.minus,minus,item);
        if (outcome.plus!=null) SpawnAt(outcome.plus,plus,item);
        if (outcome.becomes!=null) item.Become(outcome.becomes);
        else StartCoroutine(Vanish(item));
    }

    void SpawnAt(string id,Vector3 point,Item source)
    {
        var result=Spawn(id,point,source);
        if (!result) return;
        var ground=new Vector3(point.x,0f,point.z);
        result.Table.HopTo(point,result.Table.FreeSpot(ground),.3f,.2f);
    }

    IEnumerator Vanish(Item item)
    {
        item.Table.Busy=true;
        Effects.Sparkle(item.Table.Bounds.center,6);
        yield return item.Table.Resize(1f,0f,.3f);
        if (item) item.Remove();
    }
}
