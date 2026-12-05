using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Mengatur klik, geser, dan pemakaian alat (DESIGN_SYSTEM 6.1). Kalau tidak ada alat yang aktif, pemain memakai Tangan.
public class ToolController : MonoBehaviour
{
    const float ClickDistance=8f;
    const float DoubleClickTime=.35f;
    const float AirSlashLength=.7f;

    public Camera gameCamera;
    public SlashLine slash;
    public TableTool knifePrefab;
    public TableTool torchPrefab;
    public TableTool batteryPrefab;
    public BlenderMachine blenderPrefab;
    public ToolButton knifeButton;
    public ToolButton torchButton;
    public ToolButton batteryButton;
    public ToolButton blenderButton;
    public TMP_Text status;
    public RectTransform hoverLabel;
    public Transform itemsRoot;
    [Tooltip("Tool position on the right side of the table.")]
    public Vector3 knifeSpot=new Vector3(6.7f,.1f,2.3f);
    public Vector3 torchSpot=new Vector3(6.6f,.5f,-.2f);
    public Vector3 batterySpot=new Vector3(6.7f,0f,-2.7f);

    public TableTool ActiveTool { get; private set; }
    public BlenderMachine Blender { get; private set; }
    public ToolType ActiveType => ActiveTool ? ActiveTool.type : ToolType.Hand;
    public bool Locked { get; set; }
    public bool KeepDraggingOverUi { get; set; }

    readonly Dictionary<ToolType,TableTool> tools=new Dictionary<ToolType,TableTool>();
    TableItem hovered;
    TableItem pressed;
    Vector3 pressPoint;
    Vector3 dragOffset;
    Vector2 pressPosition;
    Vector2 pickPosition;
    float pickTime=-1f;
    bool dragging;
    bool torching;
    bool holdingLid;
    bool overBlender;
    Coroutine message;
    float lidStart;
    float blenderClickTime=-1f;
    Vector2 blenderClickPosition;
    TMP_Text hoverText;

    void Awake()
    {
        if (knifeButton) knifeButton.button.onClick.AddListener(() => ToggleTool(ToolType.Knife));
        if (torchButton) torchButton.button.onClick.AddListener(() => ToggleTool(ToolType.Torch));
        if (batteryButton) batteryButton.button.onClick.AddListener(() => ToggleTool(ToolType.Battery));
        if (blenderButton) blenderButton.button.onClick.AddListener(ToggleBlender);
        if (hoverLabel) hoverText=hoverLabel.GetComponentInChildren<TMP_Text>();
    }

    void Start()
    {
        if (Interactions.Instance) Interactions.Instance.Message+=ShowMessage;
        UpdateStatus();
        RefreshButtons();
    }

    void OnDestroy()
    {
        if (Interactions.Instance) Interactions.Instance.Message-=ShowMessage;
    }

    void Update()
    {
        bool overUI=EventSystem.current && EventSystem.current.IsPointerOverGameObject();
        if (Locked)
        {
            SetHovered(null);
            StopTorch();
            UpdateHoverLabel(null);
            return;
        }
        if (Input.GetMouseButtonDown(1) || Input.GetKeyDown(KeyCode.Escape)) ReleaseTool();
        if (Input.GetKeyDown(KeyCode.Alpha1)) ToggleTool(ToolType.Knife);
        if (Input.GetKeyDown(KeyCode.Alpha2)) ToggleTool(ToolType.Torch);
        if (Input.GetKeyDown(KeyCode.Alpha3)) ToggleBlender();
        if (Input.GetKeyDown(KeyCode.Alpha4)) ToggleTool(ToolType.Battery);
        HandlePointer(Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0),overUI);
        UpdateHoverLabel(overUI ? null : hovered);
    }

    // ---------- Tombol alat ----------
    // Tombol memunculkan alat di meja. Klik lagi untuk mengembalikannya.
    public void ToggleTool(ToolType type)
    {
        if (tools.TryGetValue(type,out var existing))
        {
            if (ActiveTool==existing) StoreTool(existing);
            else SelectTool(existing);
            return;
        }
        ShowTool(type);
    }

    public TableTool ShowTool(ToolType type)
    {
        if (tools.TryGetValue(type,out var existing)) return existing;
        var prefab=type==ToolType.Knife ? knifePrefab : type==ToolType.Torch ? torchPrefab : batteryPrefab;
        var spot=type==ToolType.Knife ? knifeSpot : type==ToolType.Torch ? torchSpot : batterySpot;
        var tool=Instantiate(prefab,spot+Vector3.up*1.5f,prefab.transform.rotation);
        tool.SetRest(spot);
        StartCoroutine(Drop(tool.transform,spot));
        tools[type]=tool;
        Sfx.Play(Sfx.Kind.Whoosh,.6f);
        // Alat yang baru muncul langsung dipegang supaya pemain tidak perlu klik dua kali.
        SelectTool(tool);
        return tool;
    }

    IEnumerator Drop(Transform tool,Vector3 spot)
    {
        var from=tool.position;
        for (float t=0f;t<1f;t+=Time.deltaTime/.25f)
        {
            if (!tool) yield break;
            var table=tool.GetComponent<TableTool>();
            if (table && table.Held && !table.Battery) yield break;
            tool.position=Vector3.Lerp(from,spot,1f-(1f-t)*(1f-t));
            yield return null;
        }
        if (tool && !(tool.GetComponent<TableTool>().Held && !tool.GetComponent<BatteryRig>())) tool.position=spot;
    }

    public void ToggleBlender()
    {
        if (Blender)
        {
            if (Blender.IsOn || !Blender.Contents.IsEmpty) ShowMessage("Empty the Blender first");
            else StoreBlender();
            return;
        }
        ShowBlender();
    }

    public void ShowBlender()
    {
        if (Blender) return;
        Blender=Instantiate(blenderPrefab);
        Sfx.Play(Sfx.Kind.Whoosh,.6f);
        ShowMessage("Drag an item into the Blender and press its button");
        RefreshButtons();
    }

    void StoreBlender()
    {
        Destroy(Blender.gameObject);
        Blender=null;
        RefreshButtons();
    }

    void StoreTool(TableTool tool)
    {
        if (ActiveTool==tool)
        {
            StopTorch();
            ActiveTool=null;
        }
        tools.Remove(tool.type);
        Destroy(tool.gameObject);
        UpdateStatus();
        RefreshButtons();
    }

    void SelectTool(TableTool tool)
    {
        if (ActiveTool) ActiveTool.PutDown();
        ActiveTool=tool;
        if (tool) tool.PickUp();
        UpdateStatus();
        RefreshButtons();
    }

    void RefreshButtons()
    {
        Refresh(knifeButton,ToolType.Knife);
        Refresh(torchButton,ToolType.Torch);
        Refresh(batteryButton,ToolType.Battery);
        if (blenderButton) blenderButton.SetState(Blender,false);
    }

    void Refresh(ToolButton button,ToolType type)
    {
        if (button) button.SetState(tools.ContainsKey(type),ActiveType==type);
    }

    // Alat kembali ke tempatnya di meja, dan pemain memakai Tangan lagi.
    public void ReleaseTool()
    {
        if (!ActiveTool) return;
        StopTorch();
        CancelDrag();
        SelectTool(null);
    }

    void CancelDrag()
    {
        if (pressed) pressed.Lower();
        if (Blender) Blender.Contents.SetAiming(false);
        pressed=null;
        dragging=overBlender=false;
    }

    // ---------- Pointer ----------
    // Dipisahkan dari Update supaya bisa dites tanpa mouse.
    public void HandlePointer(Vector2 position,bool down,bool held,bool up,bool overUI)
    {
        var ray=gameCamera.ScreenPointToRay(position);
        bool hasHit=Physics.Raycast(ray,out var hit,100f);
        var item=hasHit ? hit.collider.GetComponentInParent<TableItem>() : null;
        var tool=hasHit ? hit.collider.GetComponentInParent<TableTool>() : null;
        var machine=hasHit ? hit.collider.GetComponentInParent<BlenderMachine>() : null;
        var target=item || machine ? hit.point : PointAtHeight(ray,0f);

        SetHovered(overUI || pressed || holdingLid ? null : item);
        if (down && !overUI && !(machine && Blender==machine && PressBlender(position,machine.PartOf(hit.collider),target)))
            Press(position,item,tool,target);
        bool capturedDrag=KeepDraggingOverUi && pressed && ActiveType==ToolType.Hand;
        if (held && (!overUI || capturedDrag)) Hold(position,ray,item,target);
        else if (!held) StopTorch();
        if (ActiveTool) ActiveTool.Follow(target,gameCamera.transform);
        if (up) Release();
    }

    // Hasilnya true kalau klik sudah dipakai oleh blender.
    bool PressBlender(Vector2 position,BlenderMachine.Part part,Vector3 point)
    {
        if (part==BlenderMachine.Part.Button)
        {
            if (Blender.Contents.IsEmpty && !Blender.IsOn) ShowMessage("The Blender is empty");
            Blender.Toggle();
            return true;
        }
        if (part==BlenderMachine.Part.Lid)
        {
            holdingLid=true;
            dragging=false;
            lidStart=Blender.LidOpen;
            pressPoint=point;
            pressPosition=position;
            return true;
        }
        if (ActiveTool) return false;
        var contents=Blender.Contents;
        if (part==BlenderMachine.Part.Glass && contents.Item && !Blender.IsOn)
        {
            blenderClickTime=-1f;
            if (contents.CanTakeOut) contents.TakeOut();
            else if (contents.Progress>0f && contents.Progress<1f) ShowMessage("Turn the Blender back on to finish");
            return true;
        }
        // Klik dua kali pada badan mengembalikan blender ke tombolnya.
        bool doubleClick=Time.unscaledTime-blenderClickTime<DoubleClickTime &&
            Vector2.Distance(position,blenderClickPosition)<ClickDistance;
        blenderClickTime=doubleClick ? -1f : Time.unscaledTime;
        blenderClickPosition=position;
        if (!doubleClick || Blender.IsOn) return true;
        if (contents.IsEmpty) StoreBlender();
        else ShowMessage("Empty the Blender first");
        return true;
    }

    void Press(Vector2 position,TableItem item,TableTool tool,Vector3 point)
    {
        // Klik dua kali pada alat yang sedang dipegang mengembalikannya ke tombol.
        bool doubleClick=tool && ActiveTool==tool && Time.unscaledTime-pickTime<DoubleClickTime &&
            Vector2.Distance(position,pickPosition)<ClickDistance;
        if (doubleClick)
        {
            StoreTool(ActiveTool);
            return;
        }
        if (tool)
        {
            SelectTool(tool);
            pickTime=Time.unscaledTime;
            pickPosition=position;
            return;
        }
        // Sisi kanan meja adalah tempat alat. Klik di sana untuk kembali ke Tangan.
        if (!item && point.x>TableItem.TableArea.xMax)
        {
            ReleaseTool();
            return;
        }
        if (ActiveType==ToolType.Torch)
        {
            torching=true;
            ActiveTool.SetFlame(true);
            return;
        }
        if (!item || item.Busy)
        {
            if (ActiveType==ToolType.Knife) SlashAir(point);
            return;
        }
        pressed=item;
        pressPoint=point;
        pressPosition=position;
        dragOffset=item.transform.position-point;
        dragging=overBlender=false;
    }

    void Hold(Vector2 position,Ray ray,TableItem item,Vector3 point)
    {
        if (torching)
        {
            if (item && item.Item)
            {
                // Setelah satu tahap selesai, klik harus dilepas dulu.
                if (Interactions.Instance.Heat(item.Item,point,Time.deltaTime)) StopTorch();
            }
            else
            {
                Interactions.Instance.EndHeating();
                if (item) HeatFx.On(item).Heated();
            }
            return;
        }
        if (!holdingLid && (!pressed || pressed.Busy)) return;
        if (!dragging && Vector2.Distance(position,pressPosition)>=ClickDistance) dragging=true;
        if (holdingLid)
        {
            if (!dragging || !Blender) return;
            var moved=PointAtHeight(ray,pressPoint.y)-pressPoint;
            Blender.DragLid(lidStart+Vector3.Dot(moved,Blender.LidWorldDirection)/Blender.LidDistance);
            return;
        }
        if (dragging) DragItem(ray);
    }

    // Barang yang bisa masuk melayang di atas blender. Barang lain tetap di meja.
    void DragItem(Ray ray)
    {
        overBlender=Blender && Blender.Contains(ray);
        bool accepted=overBlender && Blender.Contents.RejectReason(pressed)==null;
        if (Blender) Blender.Contents.SetAiming(accepted);
        if (accepted) pressed.Lift(Blender.Contents.HoverPoint);
        else pressed.MoveTo(PointAtHeight(ray,pressPoint.y)+dragOffset);
    }

    void DropInBlender(TableItem item)
    {
        string reason=Blender.Contents.RejectReason(item);
        if (reason==null)
        {
            Blender.Contents.Insert(item);
            Sfx.Play(Sfx.Kind.Soft);
            return;
        }
        item.Lower();
        item.Shake();
        ShowMessage(reason);
    }

    void Release()
    {
        if (holdingLid)
        {
            if (Blender && dragging) Blender.ReleaseLid();
            else if (Blender) Blender.ToggleLid();
            holdingLid=dragging=false;
            return;
        }
        var item=pressed;
        bool clicked=item && !dragging && !item.Busy;
        bool dropped=item && dragging && !item.Busy && overBlender && Blender;
        pressed=null;
        dragging=overBlender=false;
        if (dropped) DropInBlender(item);
        else if (item && Blender) Blender.Contents.SetAiming(false);
        if (!clicked) return;
        switch (ActiveType)
        {
            case ToolType.Knife:
                StartCoroutine(UseKnife(item,pressPoint));
                break;
            case ToolType.Battery:
                if (item.Item) StartCoroutine(Interactions.Instance.Zap(item.Item,ActiveTool.Battery));
                else item.Shake();
                break;
            default:
                if (item.Item) Interactions.Instance.Hand(item.Item,pressPoint);
                else item.UseHand();
                break;
        }
    }

    void StopTorch()
    {
        if (!torching) return;
        torching=false;
        if (Interactions.Instance) Interactions.Instance.EndHeating();
        if (ActiveTool) ActiveTool.SetFlame(false);
    }

    void SlashAir(Vector3 point)
    {
        var view=gameCamera.transform;
        ActiveTool.Swing();
        Sfx.Play(Sfx.Kind.Whoosh,.5f);
        StartCoroutine(slash.Play(new[] { point+view.up*AirSlashLength,point-view.up*AirSlashLength },view));
    }

    IEnumerator UseKnife(TableItem item,Vector3 point)
    {
        ActiveTool.Swing();
        // Kardus tidak punya data barang, jadi hanya bisa dibuka.
        if (!item.Item)
        {
            if (!item.CanOpen)
            {
                item.Shake();
                yield break;
            }
            item.Busy=true;
            yield return slash.Play(SeamLine(item),gameCamera.transform);
            if (!item) yield break;
            item.Busy=false;
            item.UseHand();
            yield break;
        }

        var outcome=Interactions.Rule(item.Item,ToolType.Knife);
        bool open=outcome.change==Change.Open;
        bool cut=outcome.change==Change.Cut || outcome.change==Change.Slice || outcome.change==Change.Swap;
        if (outcome.change==Change.Slice)
        {
            var cuttable=item.GetComponent<Cuttable>();
            cut=cuttable && cuttable.CanCut;
        }
        if (!open && !cut)
        {
            // Pisau memantul atau hanya meninggalkan garis.
            if (outcome.fx==Fx.Line || outcome.fx==Fx.Squish)
                yield return slash.Play(CutLine(item,item.Bounds.center.x),gameCamera.transform);
            Interactions.Instance.Knife(item.Item,outcome,0f,point);
            yield break;
        }

        item.Busy=true;
        var cutter=item.GetComponent<Cuttable>();
        float x=cutter ? cutter.CutPosition(point) : item.Bounds.center.x;
        Sfx.Play(Sfx.Kind.Knife,.8f);
        yield return slash.Play(open ? SeamLine(item) : CutLine(item,x),gameCamera.transform);
        if (!item) yield break;
        item.Busy=false;
        Interactions.Instance.Knife(item.Item,outcome,x,point);
    }

    static Vector3[] SeamLine(TableItem item)
    {
        var bounds=item.Bounds;
        var direction=item.Opener ? item.Opener.SeamDirection : item.transform.right;
        float length=Mathf.Abs(direction.x)*bounds.extents.x+Mathf.Abs(direction.z)*bounds.extents.z;
        var center=new Vector3(bounds.center.x,bounds.max.y,bounds.center.z);
        return new[] { center-direction*length,center+direction*length };
    }

    static Vector3[] CutLine(TableItem item,float x)
    {
        var bounds=item.Bounds;
        var main=item.MainBounds;
        return new[]
        {
            new Vector3(x,bounds.max.y,bounds.max.z),
            new Vector3(x,main.max.y,main.min.z),
            new Vector3(x,main.min.y,main.min.z)
        };
    }

    void SetHovered(TableItem item)
    {
        if (hovered==item) return;
        if (hovered) hovered.Hovered=false;
        hovered=item;
        if (hovered) hovered.Hovered=true;
    }

    // Nama barang mengikuti kursor, supaya pemain mengenal nama tiap hasil.
    void UpdateHoverLabel(TableItem item)
    {
        if (!hoverLabel) return;
        var def=item && item.Item ? item.Item.Def : null;
        string text=def!=null ? def.name : item ? "Box" : null;
        bool show=text!=null && !dragging && !torching;
        if (hoverLabel.gameObject.activeSelf!=show) hoverLabel.gameObject.SetActive(show);
        if (!show) return;
        if (hoverText.text!=text) hoverText.text=text;
        var canvas=hoverLabel.GetComponentInParent<Canvas>();
        float scale=canvas ? canvas.scaleFactor : 1f;
        hoverLabel.position=(Vector2)Input.mousePosition+new Vector2(18f,-30f)*scale;
    }

    static Vector3 PointAtHeight(Ray ray,float height)
    {
        var plane=new Plane(Vector3.up,new Vector3(0f,height,0f));
        return plane.Raycast(ray,out float distance) ? ray.GetPoint(distance) : Vector3.zero;
    }

    // Pesan muncul sebentar, lalu petunjuk alat tampil lagi.
    public void ShowMessage(string text)
    {
        if (!status) return;
        if (message!=null) StopCoroutine(message);
        message=StartCoroutine(MessageRoutine(text));
    }

    IEnumerator MessageRoutine(string text)
    {
        status.text=text;
        yield return new WaitForSeconds(text.StartsWith("Hint:") ? 5f : 2.4f);
        message=null;
        UpdateStatus();
    }

    void UpdateStatus()
    {
        if (!status || message!=null) return;
        status.text=ActiveType switch
        {
            ToolType.Knife => "Knife · Click an item to cut it. Right-click to put the tool down.",
            ToolType.Torch => "Blowtorch · Click and hold an item to heat it.",
            ToolType.Battery => "Battery · Click an item to attach the clips.",
            _ => "Hand · Click to open an item or drag to move it.",
        };
    }
}
