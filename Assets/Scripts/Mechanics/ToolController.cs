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
    public BoxCollider periodicBoard;
    public CollectionPanel periodicPanel;
    bool hoveringBoard;
    public RectTransform hoverLabel;
    public Transform itemsRoot;
    [Tooltip("Tool position on the right side of the table. A ToolPlace marker in the scene overrides it.")]
    public Vector3 knifeSpot=new Vector3(6.7f,.1f,2.3f);
    public Vector3 torchSpot=new Vector3(6.6f,0f,-.2f);
    public Vector3 batterySpot=new Vector3(6.7f,0f,-2.7f);
    [Tooltip("A tool button puts the tool in the hand, and right-click drops it on the table under the cursor. Tools on the table can be dragged anywhere, or clicked to pick them up again. The Blender is carried the same way.")]
    public bool freeTools;

    // Di mode bebas, alat, blender, dan papan bisa ditaruh di mana saja di atas alas potong, sama dengan barang.
    static Rect TableTop => TableItem.TableArea;

    public TableTool ActiveTool { get; private set; }
    public BlenderMachine Blender { get; private set; }
    public ToolType ActiveType => ActiveTool ? ActiveTool.type : ToolType.Hand;
    public bool Locked { get; set; }
    public bool TableInteractionActive => pressed || moving || torching || holdingLid || carryingBlender;
    public event System.Action TableStep;
    public bool KeepDraggingOverUi { get; set; }
    public TrashDropZone Trash { get; set; }
    // Mode bebas: blender sedang dibawa dan belum ditaruh di meja.
    public bool CarryingBlender => carryingBlender;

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
    // Mode bebas: alat atau blender yang sedang ditekan. Kalau digeser, tempatnya pindah. Kalau hanya diklik, alatnya dipegang.
    Transform moving;
    Vector3 moveOffset;
    bool moved;
    bool moveRefused;
    // Tempat terakhir tiap alat di mode bebas, supaya alat yang disimpan lalu dimunculkan lagi kembali ke sana.
    readonly Dictionary<ToolType,Vector3> lastSpots=new Dictionary<ToolType,Vector3>();
    // Titik meja di bawah kursor. Di mode bebas, alat yang dilepas jatuh di sini.
    Vector3 pointer;
    // Mode bebas: blender yang dibawa mengikuti kursor sampai ditaruh dengan klik.
    bool carryingBlender;
    float blenderFloor;
    Coroutine blenderFall;
    const float CarryHeight=.6f;
    // Mode bebas: barang yang tertimpa alat atau blender dicek beberapa kali per detik.
    float nextRoomCheck;

    void Awake()
    {
        if (knifeButton) knifeButton.button.onClick.AddListener(() => ToggleTool(ToolType.Knife));
        if (torchButton) torchButton.button.onClick.AddListener(() => ToggleTool(ToolType.Torch));
        if (batteryButton) batteryButton.button.onClick.AddListener(() => ToggleTool(ToolType.Battery));
        if (blenderButton) blenderButton.button.onClick.AddListener(ToggleBlender);
        if (hoverLabel) hoverText=hoverLabel.GetComponentInChildren<TMP_Text>();
        TableItem.Obstacles=Obstacles;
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
        if (TableItem.Obstacles!=null && TableItem.Obstacles.Target==(object)this) TableItem.Obstacles=null;
    }

    void Update()
    {
        if (freeTools && Time.time>=nextRoomCheck)
        {
            nextRoomCheck=Time.time+.1f;
            MakeRoom();
        }
        bool overUI=EventSystem.current && EventSystem.current.IsPointerOverGameObject();
        if (Locked)
        {
            if (Trash) Trash.SetAiming(false);
            hoveringBoard=false;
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
    // Tombol memunculkan alat dan langsung memegangnya. Klik lagi untuk mengembalikannya.
    // Di mode bebas, klik kanan menjatuhkan alat ke meja di bawah kursor, dan alat di meja diambil lagi dengan mengkliknya.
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
        var rotation=prefab.transform.rotation;
        var place=Place(type);
        if (place)
        {
            spot=place.transform.position;
            rotation=place.transform.rotation;
        }
        if (lastSpots.TryGetValue(type,out var last)) spot=last;
        var tool=Instantiate(prefab,spot+Vector3.up*1.5f,rotation);
        // Bagian bawah pisau dan blowtorch menempel di meja, di mana pun pivot modelnya.
        if (type!=ToolType.Battery) spot.y=tool.transform.position.y-BoundsOf(tool.transform).min.y;
        if (!TryFindToolSpot(tool.transform,spot,out spot))
        {
            tool.gameObject.SetActive(false);
            Destroy(tool.gameObject);
            ShowMessage("Move an item or store a tool to make room");
            return null;
        }
        tool.SetRest(spot);
        StartCoroutine(Drop(tool.transform,spot));
        tools[type]=tool;
        Sfx.Play(Sfx.Kind.Whoosh,.6f);
        // Alat yang baru muncul langsung dipegang supaya pemain tidak perlu klik dua kali.
        SelectTool(tool);
        if (freeTools && !tool.Battery)
            ShowMessage("Right-click to put the "+(type==ToolType.Knife ? "Knife" : "Blowtorch")+" down on the table");
        return tool;
    }

    // Penanda tempat alat di scene Gameplay dan Tutorial. Kalau tidak ada, alat memakai posisi bawaan di atas.
    static ToolPlace Place(ToolType type)
    {
        foreach (var place in FindObjectsByType<ToolPlace>(FindObjectsSortMode.None))
            if (place.type==type) return place;
        return null;
    }

    IEnumerator Drop(Transform tool,Vector3 spot)
    {
        var from=tool.position;
        var table=tool.GetComponent<TableTool>();
        // Berhenti kalau alat sudah dipegang, atau sudah digeser pemain ke tempat lain.
        bool Stopped() => !tool || table.Held && !table.Battery || table.RestPosition!=spot;
        for (float t=0f;t<1f;t+=Time.deltaTime/.25f)
        {
            if (Stopped()) yield break;
            tool.position=Vector3.Lerp(from,spot,1f-(1f-t)*(1f-t));
            yield return null;
        }
        if (!Stopped()) tool.position=spot;
    }

    public void ToggleBlender()
    {
        if (freeTools)
        {
            // Mode bebas: tombol mengambil blender ke tangan. Kalau sedang dibawa, tombol menyimpannya.
            if (carryingBlender)
            {
                StoreBlender();
                return;
            }
            if (!Blender) ShowBlender();
            if (!Blender) return;
            if (MoveRefusal(Blender.transform) is string reason)
            {
                ShowMessage(reason);
                return;
            }
            StartCarry();
            return;
        }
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
        var place=Place(ToolType.Blender);
        var position=place ? place.transform.position : blenderPrefab.transform.position;
        var rotation=place ? place.transform.rotation : blenderPrefab.transform.rotation;
        blenderFloor=position.y;
        Blender=Instantiate(blenderPrefab,position,rotation);
        if (!TryFindToolSpot(Blender.transform,position,out var spot))
        {
            StoreBlender();
            ShowMessage("Move an item or store a tool to make room");
            return;
        }
        Blender.MoveBy(spot-position);
        Sfx.Play(Sfx.Kind.Whoosh,.6f);
        ShowMessage("Drag an item into the Blender and press its button");
        RefreshButtons();
    }

    void StoreBlender()
    {
        carryingBlender=false;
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
        if (freeTools) lastSpots[tool.type]=tool.RestPosition;
        tools.Remove(tool.type);
        Destroy(tool.gameObject);
        UpdateStatus();
        RefreshButtons();
    }

    void SelectTool(TableTool tool)
    {
        if (tool && carryingBlender)
        {
            DropBlender();
            if (carryingBlender) return;
        }
        // Di mode bebas, alat yang diganti turun kembali ke tempat terakhirnya di meja.
        if (ActiveTool)
        {
            if (freeTools && !ActiveTool.Battery)
            {
                var previous=ActiveTool;
                if (!DropTool(previous,previous.RestPosition,true)) StoreTool(previous);
            }
            else ActiveTool.PutDown();
        }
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
        if (blenderButton) blenderButton.SetState(Blender,carryingBlender);
    }

    void Refresh(ToolButton button,ToolType type)
    {
        if (button) button.SetState(tools.ContainsKey(type),ActiveType==type);
    }

    // Alat kembali ke tempatnya di meja, dan pemain memakai Tangan lagi.
    // Di mode bebas, alat dan blender yang dibawa turun ke meja di bawah kursor.
    public void ReleaseTool()
    {
        if (carryingBlender)
        {
            DropBlender();
            return;
        }
        if (!ActiveTool) return;
        StopTorch();
        CancelDrag();
        if (freeTools && !ActiveTool.Battery)
        {
            var tool=ActiveTool;
            if (!DropTool(tool,pointer)) return;
            ActiveTool=null;
            UpdateStatus();
            RefreshButtons();
            return;
        }
        SelectTool(null);
    }

    void CancelDrag()
    {
        if (Trash) Trash.SetAiming(false);
        if (pressed) pressed.Lower();
        if (Blender) Blender.Contents.SetAiming(false);
        pressed=null;
        dragging=overBlender=false;
        moving=null;
        moved=moveRefused=false;
    }

    // ---------- Pointer ----------
    // Dipisahkan dari Update supaya bisa dites tanpa mouse.
    public void HandlePointer(Vector2 position,bool down,bool held,bool up,bool overUI)
    {
        var ray=gameCamera.ScreenPointToRay(position);
        bool hasHit=Physics.Raycast(ray,out var hit,100f);
        hoveringBoard=!overUI && hasHit && periodicBoard && hit.collider==periodicBoard && ActiveType==ToolType.Hand && !carryingBlender && !pressed;
        var item=hasHit ? hit.collider.GetComponentInParent<TableItem>() : null;
        var tool=hasHit ? hit.collider.GetComponentInParent<TableTool>() : null;
        var machine=hasHit ? hit.collider.GetComponentInParent<BlenderMachine>() : null;
        var target=item || machine ? hit.point : PointAtHeight(ray,0f);
        if (down && !overUI && (item || machine) && !Locked) TableStep?.Invoke();
        pointer=PointAtHeight(ray,0f);

        if (carryingBlender && Blender)
        {
            // Blender yang dibawa mengikuti kursor. Klik kiri juga menaruhnya di meja.
            CarryTo(pointer,1f-Mathf.Exp(-18f*Time.deltaTime));
            SetHovered(null);
            if (down && !overUI) DropBlender();
            return;
        }
        carryingBlender=false;

        if (down && hoveringBoard && !Locked && periodicPanel)
        {
            StartMove(periodicBoard.transform,position);
            SetHovered(null);
            return;
        }

        SetHovered(overUI || pressed || holdingLid ? null : item);
        if (down && !overUI && !(machine && Blender==machine && PressBlender(position,machine.PartOf(hit.collider),target)))
            Press(position,item,tool,target);
        bool overTrash=CanTrashPressedItem() && Trash.Contains(position);
        bool capturedDrag=(periodicBoard && moving==periodicBoard.transform) ||
            (KeepDraggingOverUi && pressed && ActiveType==ToolType.Hand) || overTrash;
        if (held && (!overUI || capturedDrag)) Hold(position,ray,item,target,overTrash);
        else if (!held) StopTorch();
        if (Trash) Trash.SetAiming(held && dragging && overTrash);
        if (ActiveTool) ActiveTool.Follow(target,gameCamera);
        if (up) Release(overUI,overTrash);
    }

    bool CanTrashPressedItem() => Trash && !Locked && ActiveType==ToolType.Hand &&
        pressed && !pressed.Busy && pressed.Item && !pressed.Item.Leaving && pressed.Item.Def!=null;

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
        if (!doubleClick || Blender.IsOn)
        {
            // Di mode bebas, badan blender bisa ditekan lalu digeser.
            if (freeTools) StartMove(Blender.transform,position);
            return true;
        }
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
            // Di mode bebas, alat di meja bisa digeser. Kalau hanya diklik, alatnya dipegang saat klik dilepas.
            if (freeTools && tool!=ActiveTool)
            {
                StartMove(tool.transform,position);
                return;
            }
            SelectTool(tool);
            pickTime=Time.unscaledTime;
            pickPosition=position;
            return;
        }
        // Sisi kanan meja adalah tempat alat. Klik di sana untuk kembali ke Tangan.
        // Di mode bebas, alat bisa di mana saja, jadi alat dilepas dengan klik kanan.
        if (!freeTools && !item && point.x>TableItem.TableArea.xMax)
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

    void Hold(Vector2 position,Ray ray,TableItem item,Vector3 point,bool overTrash)
    {
        if (moving)
        {
            if (!moved && !moveRefused && Vector2.Distance(position,pressPosition)>=ClickDistance)
            {
                string reason=MoveRefusal(moving);
                moved=reason==null;
                moveRefused=!moved;
                if (moveRefused) ShowMessage(reason);
            }
            if (moved) MoveTool(moving,PointAtHeight(ray,0f)+moveOffset);
            return;
        }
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
        if (dragging) DragItem(ray,overTrash);
    }

    // Barang yang bisa masuk melayang di atas blender. Barang lain tetap di meja.
    void DragItem(Ray ray,bool overTrash)
    {
        overBlender=!overTrash && Blender && Blender.Contains(ray);
        bool accepted=overBlender && Blender.Contents.RejectReason(pressed)==null;
        if (Blender) Blender.Contents.SetAiming(accepted);
        if (overTrash) pressed.Lift(Trash.Mouth);
        else if (accepted) pressed.Lift(Blender.Contents.HoverPoint);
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

    void Release(bool overUI,bool overTrash)
    {
        if (moving)
        {
            var target=moving;
            bool wasMoved=moved;
            moving=null;
            moved=moveRefused=false;
            if (wasMoved)
            {
                Sfx.Play(Sfx.Kind.Soft,.5f);
                return;
            }
            // Papan tabel periodik: tahan lalu geser untuk memindah, klik sekali tanpa geser untuk membuka.
            if (periodicBoard && target==periodicBoard.transform)
            {
                if (overUI || !hoveringBoard) return;
                Sfx.Play(Sfx.Kind.Click);
                periodicPanel.Open();
                UpdateHoverLabel(null);
                return;
            }
            // Klik tanpa geser: alat dipegang dan siap dipakai. Klik pada badan blender sudah ditangani saat ditekan.
            var tool=target.GetComponent<TableTool>();
            if (tool)
            {
                SelectTool(tool);
                pickTime=Time.unscaledTime;
                pickPosition=pressPosition;
            }
            return;
        }
        if (holdingLid)
        {
            if (Blender && dragging) Blender.ReleaseLid();
            else if (Blender) Blender.ToggleLid();
            holdingLid=dragging=false;
            return;
        }
        var item=pressed;
        bool clicked=item && !dragging && !overTrash && !item.Busy;
        bool dropped=item && dragging && !item.Busy && overBlender && Blender;
        bool discard=overTrash && dragging;
        pressed=null;
        dragging=overBlender=false;
        if (discard)
        {
            if (Blender) Blender.Contents.SetAiming(false);
            Trash.Drop(item.Item);
            return;
        }
        if (dropped) DropInBlender(item);
        else if (item)
        {
            if (Blender) Blender.Contents.SetAiming(false);
            item.Lower();
        }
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

    // ---------- Alat dan blender sebagai penghalang barang ----------
    // Alat dan blender yang diam di meja. Alat yang dipegang, sedang jatuh, atau blender yang dibawa tidak dihitung.
    List<Bounds> Obstacles()
    {
        var list=new List<Bounds>();
        if (periodicBoard) list.Add(periodicBoard.bounds);
        foreach (var tool in tools.Values)
            if (tool && tool.Resting && TableTool.Footprint(tool.transform,out var box)) list.Add(box);
        if (Blender && !carryingBlender && blenderFall==null && TableTool.Footprint(Blender.transform,out var body)) list.Add(body);
        return list;
    }

    // Barang yang tertimpa alat atau blender melompat ke tempat kosong terdekat.
    void MakeRoom()
    {
        if (!Interactions.Instance || !Interactions.Instance.itemsRoot) return;
        var blocks=Obstacles();
        if (blocks.Count==0) return;
        foreach (Transform child in Interactions.Instance.itemsRoot)
            if (child.TryGetComponent<TableItem>(out var item) && item!=pressed && item.Resting) item.MakeRoom(blocks);
    }

    // ---------- Mode bebas: menggeser alat dan blender ----------
    void StartMove(Transform target,Vector2 position)
    {
        moving=target;
        moved=moveRefused=false;
        pressPosition=position;
        moveOffset=target.position-PointAtHeight(gameCamera.ScreenPointToRay(position),0f);
        moveOffset.y=0f;
    }

    // Hasilnya null kalau boleh digeser. Blender yang menyala atau berisi tidak bisa dipindah.
    string MoveRefusal(Transform target)
    {
        if (!Blender || target!=Blender.transform) return null;
        if (Blender.IsOn) return "Turn off the Blender first";
        return Blender.Contents.IsEmpty ? null : "Empty the Blender first";
    }

    void MoveTool(Transform target,Vector3 wanted)
    {
        var tool=target.GetComponent<TableTool>();
        wanted.y=tool ? tool.RestPosition.y : target.position.y;
        var position=SlidePastTools(target,OnTable(target,wanted));
        if (periodicBoard && target==periodicBoard.transform)
        {
            target.position=position;
            return;
        }
        if (tool) tool.SetRest(position);
        else Blender.MoveBy(position-target.position);
    }

    // Sweep short steps so dragged equipment slides along obstacles and cannot jump through them.
    Vector3 SlidePastTools(Transform target,Vector3 to)
    {
        var from=target.position;
        var blocks=ToolPlacementObstacles(target);
        var start=EquipmentBounds(target);
        var delta=to-from;
        delta.y=0f;
        int steps=Mathf.Max(1,Mathf.CeilToInt(delta.magnitude/.05f));
        var step=delta/steps;
        var offset=Vector3.zero;
        var covered=new float[blocks.Count];
        for (int i=0;i<blocks.Count;i++) covered[i]=FlatOverlap(start,blocks[i]);
        bool Free(Vector3 shift)
        {
            var box=start;
            box.center+=shift;
            for (int i=0;i<blocks.Count;i++)
                if (FlatOverlap(box,blocks[i])>covered[i]+1e-5f) return false;
            return true;
        }
        void Take(Vector3 shift)
        {
            offset=shift;
            var box=start;
            box.center+=shift;
            for (int i=0;i<blocks.Count;i++) covered[i]=FlatOverlap(box,blocks[i]);
        }
        for (int i=0;i<steps;i++)
        {
            if (Free(offset+step)) Take(offset+step);
            else if (Free(offset+new Vector3(step.x,0f,0f))) Take(offset+new Vector3(step.x,0f,0f));
            else if (Free(offset+new Vector3(0f,0f,step.z))) Take(offset+new Vector3(0f,0f,step.z));
        }
        return new Vector3(from.x+offset.x,to.y,from.z+offset.z);
    }

    static float FlatOverlap(Bounds a,Bounds b) =>
        Mathf.Max(0f,Mathf.Min(a.max.x,b.max.x)-Mathf.Max(a.min.x,b.min.x))*Mathf.Max(0f,Mathf.Min(a.max.z,b.max.z)-Mathf.Max(a.min.z,b.min.z));

    List<Bounds> ToolPlacementObstacles(Transform target)
    {
        var blocks=new List<Bounds>();
        if (periodicBoard && periodicBoard.transform!=target) blocks.Add(periodicBoard.bounds);
        foreach (var tool in tools.Values)
        {
            if (!tool || tool.transform==target || (tool.Held && !tool.Battery)) continue;
            var bounds=EquipmentBounds(tool.transform);
            bounds.center+=tool.RestPosition-tool.transform.position;
            blocks.Add(bounds);
        }
        if (Blender && Blender.transform!=target) blocks.Add(EquipmentBounds(Blender.transform));
        return blocks;
    }

    Bounds EquipmentBounds(Transform target) => periodicBoard && target==periodicBoard.transform
        ? periodicBoard.bounds : BoundsOf(target);

    bool TryFindToolSpot(Transform target,Vector3 wanted,out Vector3 position)
    {
        var bounds=EquipmentBounds(target);
        var offset=bounds.center-target.position;
        var blocks=ToolPlacementObstacles(target);
        position=OnTable(target,wanted);
        bool Free(Vector3 spot)
        {
            var candidate=bounds;
            candidate.center=spot+offset;
            return !blocks.Exists(block => OverlapFlat(candidate,block));
        }
        if (Free(position)) return true;

        var preferred=position;
        float shortest=float.PositiveInfinity;
        const int steps=48;
        for (int x=0;x<=steps;x++)
        for (int z=0;z<=steps;z++)
        {
            var candidate=new Vector3(
                Mathf.Lerp(TableTop.xMin+bounds.extents.x,TableTop.xMax-bounds.extents.x,x/(float)steps)-offset.x,
                preferred.y,
                Mathf.Lerp(TableTop.yMin+bounds.extents.z,TableTop.yMax-bounds.extents.z,z/(float)steps)-offset.z);
            float distance=(candidate-preferred).sqrMagnitude;
            if (distance>=shortest || !Free(candidate)) continue;
            shortest=distance;
            position=candidate;
        }
        return !float.IsInfinity(shortest);
    }

    static bool OverlapFlat(Bounds a,Bounds b) =>
        a.min.x<b.max.x && a.max.x>b.min.x && a.min.z<b.max.z && a.max.z>b.min.z;

    // Alat yang dipegang turun ke meja di bawah kursor. Seluruh badannya tetap di dalam tepi meja.
    bool DropTool(TableTool tool,Vector3 point,bool useRestPivot=false)
    {
        var heldPosition=tool.transform.position;
        var heldRotation=tool.transform.rotation;
        var heldScale=tool.transform.localScale;
        // Ukuran alat diukur dalam posisi dan ukuran diamnya, lalu alat dikembalikan ke tangan sebelum turun.
        // Bagian bawahnya diletakkan tepat di permukaan meja.
        tool.transform.SetPositionAndRotation(tool.RestPosition,tool.RestRotation);
        tool.transform.localScale=tool.RestScale;
        var bounds=BoundsOf(tool.transform);
        var center=bounds.center-tool.transform.position;
        float height=tool.transform.position.y-bounds.min.y;
        var wanted=useRestPivot ? point : new Vector3(point.x-center.x,height,point.z-center.z);
        bool placed=TryFindToolSpot(tool.transform,wanted,out var rest);
        tool.transform.SetPositionAndRotation(heldPosition,heldRotation);
        tool.transform.localScale=heldScale;
        if (!placed)
        {
            ShowMessage("Move or store a tool to make room");
            return false;
        }
        tool.Land(rest);
        Sfx.Play(Sfx.Kind.Soft,.5f);
        return true;
    }

    void StartCarry()
    {
        if (ActiveTool)
        {
            StopTorch();
            SelectTool(null);
        }
        CancelDrag();
        if (blenderFall!=null) StopCoroutine(blenderFall);
        blenderFall=null;
        carryingBlender=true;
        CarryTo(pointer,1f);
        ShowMessage("Right-click to put the Blender down on the table");
        RefreshButtons();
    }

    // Blender yang dibawa melayang sedikit di atas meja, di bawah kursor.
    void CarryTo(Vector3 point,float follow)
    {
        var target=OnTable(Blender.transform,new Vector3(point.x,blenderFloor+CarryHeight,point.z));
        target=SlidePastTools(Blender.transform,target);
        Blender.MoveBy((target-Blender.transform.position)*follow);
    }

    void DropBlender()
    {
        if (!Blender) { carryingBlender=false; return; }
        if (!TryFindToolSpot(Blender.transform,Blender.transform.position,out var floor))
        {
            ShowMessage("Move or store a tool to make room");
            return;
        }
        carryingBlender=false;
        Blender.MoveBy(new Vector3(floor.x-Blender.transform.position.x,0f,floor.z-Blender.transform.position.z));
        blenderFall=StartCoroutine(BlenderFall(Blender));
        RefreshButtons();
    }

    IEnumerator BlenderFall(BlenderMachine machine)
    {
        float from=machine.transform.position.y;
        for (float t=0f;t<1f;)
        {
            t=Mathf.Min(1f,t+Time.deltaTime/.22f);
            if (!machine) yield break;
            float height=Mathf.Lerp(from,blenderFloor,t*t);
            machine.MoveBy(Vector3.up*(height-machine.transform.position.y));
            yield return null;
        }
        blenderFall=null;
        Sfx.Play(Sfx.Kind.Soft,.6f);
    }

    static Bounds BoundsOf(Transform target)
    {
        var bounds=new Bounds(target.position,Vector3.zero);
        bool first=true;
        foreach (var part in target.GetComponentsInChildren<MeshRenderer>())
        {
            if (part.GetComponent<TMP_Text>()) continue;
            if (first) bounds=part.bounds;
            else bounds.Encapsulate(part.bounds);
            first=false;
        }
        return bounds;
    }

    // Seluruh badan alat tetap di atas alas potong, bukan hanya pivot-nya.
    static Vector3 OnTable(Transform target,Vector3 position)
    {
        var bounds=BoundsOf(target);
        var offset=bounds.center-target.position;
        var center=position+offset;
        center.x=Mathf.Clamp(center.x,TableTop.xMin+bounds.extents.x,TableTop.xMax-bounds.extents.x);
        center.z=Mathf.Clamp(center.z,TableTop.yMin+bounds.extents.z,TableTop.yMax-bounds.extents.z);
        return center-offset;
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
        string text=hoveringBoard ? "Periodic Table" : def!=null ? def.name : item && item.Opener ? "Box" : null;
        bool show=text!=null && !dragging && !torching && !moving && !Locked;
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
        status.transform.parent.gameObject.SetActive(true);
        status.text=text;
        yield return new WaitForSeconds(text.StartsWith("Hint:") ? 5f : 2.4f);
        message=null;
        UpdateStatus();
    }

    void UpdateStatus()
    {
        if (!status || message!=null) return;
        status.text="";
        status.transform.parent.gameObject.SetActive(false);
    }
}
