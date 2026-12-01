using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

// Mengatur klik, geser, dan pemakaian alat. Kalau tidak ada alat yang aktif, pemain memakai Tangan.
public class ToolController : MonoBehaviour
{
    const float ClickDistance=8f;
    const float DoubleClickTime=.35f;
    // Setengah panjang garis pisau saat tidak mengenai barang.
    const float AirSlashLength=.7f;

    public Camera gameCamera;
    public SlashLine slash;
    public TableTool knifePrefab;
    public TableTool torchPrefab;
    public BlenderMachine blenderPrefab;
    public Button knifeButton;
    public Button torchButton;
    public Button blenderButton;
    public Button resetButton;
    public TMP_Text status;
    public Transform itemsRoot;
    public TableItem[] startingItems;

    public TableTool ActiveTool { get; private set; }
    public BlenderMachine Blender { get; private set; }
    public ToolType ActiveType => ActiveTool ? ActiveTool.type : ToolType.Hand;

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

    void Awake()
    {
        knifeButton.onClick.AddListener(() => ShowTool(ToolType.Knife));
        torchButton.onClick.AddListener(() => ShowTool(ToolType.Torch));
        blenderButton.onClick.AddListener(ShowBlender);
        resetButton.onClick.AddListener(ResetItems);
    }

    void Start()
    {
        ResetItems();
        UpdateStatus();
    }

    void Update()
    {
        bool overUI=EventSystem.current && EventSystem.current.IsPointerOverGameObject();
        if (Input.GetMouseButtonDown(1)) ReleaseTool();
        HandlePointer(Input.mousePosition,Input.GetMouseButtonDown(0),Input.GetMouseButton(0),Input.GetMouseButtonUp(0),overUI);
    }

    public void ResetItems()
    {
        StopTorch();
        CancelDrag();
        hovered=null;
        if (Blender) Blender.Contents.Clear();
        foreach (Transform child in itemsRoot) Destroy(child.gameObject);
        for (int i=0;i<startingItems.Length;i++)
        {
            float x=(i-(startingItems.Length-1)*.5f)*2.2f;
            Instantiate(startingItems[i],new Vector3(x,0f,0f),Quaternion.identity,itemsRoot);
        }
    }

    // Tombol alat hanya memunculkan alat di meja. Alat baru dipakai setelah diklik di meja.
    public void ShowTool(ToolType type)
    {
        if (tools.ContainsKey(type)) return;
        tools[type]=Instantiate(type==ToolType.Knife ? knifePrefab : torchPrefab);
        SetButton(type,false);
        UpdateStatus();
    }

    // Blender tidak dipegang. Tombol dan tutupnya langsung dipakai di meja.
    public void ShowBlender()
    {
        if (Blender) return;
        Blender=Instantiate(blenderPrefab);
        blenderButton.interactable=false;
    }

    void StoreBlender()
    {
        Destroy(Blender.gameObject);
        Blender=null;
        blenderButton.interactable=true;
    }

    void StoreTool(TableTool tool)
    {
        if (ActiveTool==tool) ActiveTool=null;
        tools.Remove(tool.type);
        SetButton(tool.type,true);
        Destroy(tool.gameObject);
        UpdateStatus();
    }

    void SetButton(ToolType type,bool active)
    {
        (type==ToolType.Knife ? knifeButton : torchButton).interactable=active;
    }

    void SelectTool(TableTool tool)
    {
        if (ActiveTool) ActiveTool.PutDown();
        ActiveTool=tool;
        if (tool) tool.PickUp();
        UpdateStatus();
    }

    // Alat kembali ke tempatnya di meja, dan pemain memakai Tangan lagi.
    public void ReleaseTool()
    {
        if (!ActiveTool) return;
        StopTorch();
        CancelDrag();
        SelectTool(null);
    }

    // Barang yang sedang melayang di atas blender dikembalikan ke meja.
    void CancelDrag()
    {
        if (pressed) pressed.Lower();
        if (Blender) Blender.Contents.SetAiming(false);
        pressed=null;
        dragging=overBlender=false;
    }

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
        if (down && !overUI && !(machine && PressBlender(position,machine.PartOf(hit.collider),target)))
            Press(position,item,tool,target);
        if (held) Hold(position,ray,item,target);
        else StopTorch();
        if (ActiveTool) ActiveTool.Follow(target,gameCamera.transform);
        if (up) Release();
    }

    // Hasilnya true kalau klik sudah dipakai oleh blender.
    bool PressBlender(Vector2 position,BlenderMachine.Part part,Vector3 point)
    {
        // Tombol dan tutup tetap bisa dipakai saat pemain memegang alat.
        if (part==BlenderMachine.Part.Button)
        {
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
        // Klik gelas untuk mengeluarkan barang yang belum diblender.
        var contents=Blender.Contents;
        if (part==BlenderMachine.Part.Glass && contents.Item && !Blender.IsOn)
        {
            blenderClickTime=-1f;
            if (contents.CanTakeOut) contents.TakeOut();
            else if (contents.Progress>0f && contents.Progress<1f) ShowMessage("Nyalakan blender lagi sampai selesai");
            return true;
        }
        // Klik dua kali pada badan mengembalikan blender ke tombolnya, kecuali saat menyala.
        bool doubleClick=Time.unscaledTime-blenderClickTime<DoubleClickTime &&
            Vector2.Distance(position,blenderClickPosition)<ClickDistance;
        blenderClickTime=doubleClick ? -1f : Time.unscaledTime;
        blenderClickPosition=position;
        if (!doubleClick || Blender.IsOn) return true;
        if (contents.IsEmpty) StoreBlender();
        else ShowMessage("Keluarkan isi blender dulu");
        return true;
    }

    void Press(Vector2 position,TableItem item,TableTool tool,Vector3 point)
    {
        // Klik dua kali pada alat mengembalikannya ke tombol.
        bool doubleClick=ActiveTool && Time.unscaledTime-pickTime<DoubleClickTime &&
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
        // Sisi kanan meja adalah tempat menaruh alat.
        if (!item && point.x>TableItem.TableArea.xMax)
        {
            ReleaseTool();
            return;
        }
        // Blowtorch dan pisau tetap bisa dipakai tanpa mengenai barang.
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
            if (!item) return;
            var burnable=item.GetComponent<Burnable>();
            if (!burnable) item.Shake();
            // Setelah satu tahap selesai, klik harus dilepas dulu.
            else if (burnable.Heat(point,Time.deltaTime)) StopTorch();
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

    // Barang yang bisa masuk akan melayang di atas blender. Barang lain tetap di meja.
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
        if (!clicked) return;
        if (ActiveType==ToolType.Knife) StartCoroutine(UseKnife(item,pressPoint));
        else if (ActiveType==ToolType.Hand) item.UseHand();
    }

    void StopTorch()
    {
        if (!torching) return;
        torching=false;
        if (ActiveTool) ActiveTool.SetFlame(false);
    }

    void SlashAir(Vector3 point)
    {
        var view=gameCamera.transform;
        ActiveTool.Swing();
        StartCoroutine(slash.Play(new[] { point+view.up*AirSlashLength,point-view.up*AirSlashLength },view));
    }

    IEnumerator UseKnife(TableItem item,Vector3 point)
    {
        ActiveTool.Swing();
        var opener=item.Opener;
        var cuttable=item.GetComponent<Cuttable>();
        bool open=opener && !opener.IsOpening;
        bool cut=!open && (!opener || opener.IsOpen) && cuttable && cuttable.CanCut;
        if (!open && !cut)
        {
            item.Shake();
            yield break;
        }

        item.Busy=true;
        float x=cut ? cuttable.CutPosition(point) : 0f;
        yield return slash.Play(open ? SeamLine(item) : CutLine(item,x),gameCamera.transform);
        if (!item) yield break;
        item.Busy=false;
        if (open) opener.Open();
        else cuttable.Cut(x);
    }

    static Vector3[] SeamLine(TableItem item)
    {
        var bounds=item.Bounds;
        var direction=item.Opener.SeamDirection;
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

    static Vector3 PointAtHeight(Ray ray,float height)
    {
        var plane=new Plane(Vector3.up,new Vector3(0f,height,0f));
        return plane.Raycast(ray,out float distance) ? ray.GetPoint(distance) : Vector3.zero;
    }

    // Pesan muncul sebentar, lalu petunjuk alat tampil lagi.
    void ShowMessage(string text)
    {
        if (!status) return;
        if (message!=null) StopCoroutine(message);
        message=StartCoroutine(MessageRoutine(text));
    }

    IEnumerator MessageRoutine(string text)
    {
        status.text=text;
        yield return new WaitForSeconds(2f);
        message=null;
        UpdateStatus();
    }

    void UpdateStatus()
    {
        if (!status) return;
        status.text=ActiveType==ToolType.Knife ? "Pisau: klik untuk memotong, klik kanan untuk menaruh" :
            ActiveType==ToolType.Torch ? "Blowtorch: tahan klik untuk menyalakan, klik kanan untuk menaruh" :
            tools.Count>0 ? "Tangan: klik alat di meja untuk memakainya" :
            "Tangan: klik untuk membuka, geser untuk memindahkan";
    }
}
