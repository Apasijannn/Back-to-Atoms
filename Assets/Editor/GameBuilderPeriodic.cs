using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class GameBuilder
{
    const string PeriodicAssets=TeamPath+"Periodic/";
    // Model papan di meja. Slot "Board" jadi kayu, "paper" jadi kertas, dan "clip" jadi logam.
    // Slot model PeriodicClipboard.fbx juga masih dikenali.
    const string PeriodicModel=PeriodicAssets+"tabel periodik.fbx";
    // Lebar papan di meja, sama dengan papan PeriodicClipboard.
    const float PeriodicBoardWidth=1.95f;
    // Plane di atas kertas yang memuat gambar tabel periodik. Gambarnya diatur di Texture material periodic_print.
    const string PeriodicSheetName="Gambar tabel periodik";
    const float PeriodicSheetFill=.94f;

    static BoxCollider PlacePeriodicBoard(Transform parent)
    {
        var root=new GameObject("Periodic Table Clipboard");
        root.transform.SetParent(parent,false);
        var hit=root.AddComponent<BoxCollider>();
        DressPeriodicBoard(hit,new Vector3(3.15f,0f,-3.05f));
        return hit;
    }

    // Memasang model, warna, plane gambar, collider, dan tinggi papan di meja. Isi lama papan dihapus dulu,
    // jadi bisa dipakai lagi untuk papan yang sudah ada di scene setelah modelnya diganti.
    static void DressPeriodicBoard(BoxCollider hit,Vector3 spot)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(PeriodicModel);
        if (!asset) throw new InvalidOperationException("Import the periodic table FBX before building.");

        var root=hit.gameObject;
        foreach (var old in root.transform.Cast<Transform>().ToList()) UnityEngine.Object.DestroyImmediate(old.gameObject);
        root.transform.localPosition=Vector3.zero;
        var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,root.transform);
        // Penjepit di kiri, sama dengan gambar di panel tabel periodik.
        model.transform.localRotation=Quaternion.Euler(0f,180f,0f);
        model.transform.localScale*=PeriodicBoardWidth/BoundsOf(model).size.x;
        // Titik pusat model belum tentu di tengah papan, jadi modelnya digeser ke tengah.
        var middle=root.transform.InverseTransformPoint(BoundsOf(model).center);
        model.transform.localPosition-=new Vector3(middle.x,0f,middle.z);
        var wood=Toon("periodic_wood","#896344");
        var paper=Toon("periodic_paper","#F2E2BF");
        var metal=Toon("periodic_clip","#434945");
        var pin=Toon("periodic_rivets","#877963");

        var renderers=model.GetComponentsInChildren<Renderer>();
        var bounds=renderers[0].bounds;
        Bounds? sheet=null;
        foreach (var renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
            var materials=renderer.sharedMaterials;
            for (int i=0;i<materials.Length;i++)
            {
                string name=materials[i] ? materials[i].name : "";
                if (name.Equals("paper",StringComparison.OrdinalIgnoreCase) || name.Contains("Periodic table print",StringComparison.OrdinalIgnoreCase))
                {
                    // Permukaan kertas. Plane gambar diletakkan tepat di atasnya.
                    materials[i]=paper;
                    var part=SubmeshBounds(renderer,i);
                    if (sheet is Bounds found)
                    {
                        found.Encapsulate(part);
                        part=found;
                    }
                    sheet=part;
                }
                else if (name.Contains("walnut",StringComparison.OrdinalIgnoreCase) || name.Equals("Board",StringComparison.OrdinalIgnoreCase)) materials[i]=wood;
                else if (name.Contains("parchment",StringComparison.OrdinalIgnoreCase)) materials[i]=paper;
                else if (name.Contains("rivet",StringComparison.OrdinalIgnoreCase)) materials[i]=pin;
                else materials[i]=metal;
            }
            renderer.sharedMaterials=materials;
        }
        if (!(sheet is Bounds area)) throw new InvalidOperationException("Periodic table FBX has no paper material slot.");
        AddPeriodicSheet(root.transform,area);

        hit.center=root.transform.InverseTransformPoint(bounds.center);
        hit.size=new Vector3(bounds.size.x,Mathf.Max(.08f,bounds.size.y),bounds.size.z);
        root.transform.localPosition=new Vector3(spot.x,.026f-bounds.min.y,spot.z);
    }

    // Plane tipis di atas kertas. UV plane penuh dari 0 sampai 1, jadi seluruh gambar terlihat di plane.
    // Gambar bawaan periodic_print.png hanya dipasang kalau Texture material masih kosong, jadi gambar pilihanmu tidak ditimpa Build Game.
    static void AddPeriodicSheet(Transform root,Bounds area)
    {
        var face=Toon("periodic_print","#FFFFFF");
        if (!face.GetTexture("_BaseMap")) face.SetTexture("_BaseMap",AssetDatabase.LoadAssetAtPath<Texture2D>(PeriodicAssets+"periodic_print.png"));
        face.SetTextureScale("_BaseMap",Vector2.one);
        face.SetTextureOffset("_BaseMap",Vector2.zero);
        EditorUtility.SetDirty(face);
        var image=face.GetTexture("_BaseMap");
        if (image && AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(image)) is TextureImporter importer && importer.wrapMode!=TextureWrapMode.Clamp)
        {
            importer.wrapMode=TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        var sheet=GameObject.CreatePrimitive(PrimitiveType.Quad);
        sheet.name=PeriodicSheetName;
        // Klik diterima collider papan, jadi plane tidak boleh punya collider sendiri.
        UnityEngine.Object.DestroyImmediate(sheet.GetComponent<Collider>());
        sheet.transform.SetParent(root,false);
        sheet.transform.SetPositionAndRotation(new Vector3(area.center.x,area.max.y+.004f,area.center.z),Quaternion.Euler(90f,0f,0f));
        // Sedikit lebih kecil dari kertas supaya sudut kertas yang membulat tetap terlihat.
        sheet.transform.localScale=new Vector3(area.size.x*PeriodicSheetFill,area.size.z*PeriodicSheetFill,1f);
        var renderer=sheet.GetComponent<MeshRenderer>();
        renderer.sharedMaterial=face;
        renderer.shadowCastingMode=UnityEngine.Rendering.ShadowCastingMode.Off;
    }

    static Bounds SubmeshBounds(Renderer renderer,int slot)
    {
        var mesh=renderer.GetComponent<MeshFilter>().sharedMesh;
        var vertices=mesh.vertices;
        var matrix=renderer.transform.localToWorldMatrix;
        var indices=mesh.GetTriangles(slot);
        var bounds=new Bounds(matrix.MultiplyPoint3x4(vertices[indices[0]]),Vector3.zero);
        foreach (var index in indices) bounds.Encapsulate(matrix.MultiplyPoint3x4(vertices[index]));
        return bounds;
    }

    static CollectionPanel BuildPeriodicPanel(Transform canvas,CardPopup card,ToolController controller)
    {
        var front=AssetDatabase.LoadAssetAtPath<Texture2D>(PeriodicAssets+"PeriodicClipboardFront.png");
        if (!front) throw new InvalidOperationException("Import the orthographic clipboard render before building.");
        var center=new Vector2(.5f,.5f);
        const float width=1180f;
        const float height=width*900f/1440f;
        var (overlay,board)=Overlay(canvas,"Periodic Table Panel",new Vector2(width,height));
        UnityEngine.Object.DestroyImmediate(board.Find("Isi").gameObject);
        UnityEngine.Object.DestroyImmediate(board.Find("Bayangan").gameObject);
        var artwork=Rect(board,"Orthographic clipboard",center,Vector2.zero,new Vector2(width,height),center).gameObject.AddComponent<RawImage>();
        artwork.texture=front;
        artwork.raycastTarget=false;

        var panel=overlay.gameObject.AddComponent<CollectionPanel>();
        panel.overlay=overlay;
        panel.card=board;
        panel.cardPopup=card;
        panel.tools=controller;
        panel.periodicLayout=true;
        panel.counter=Text(board,"Count","0/18 discovered",25f,Cream,TextAlignmentOptions.Center,FontStyles.Normal,new Vector2(.5f,0f),new Vector2(0f,-13f),new Vector2(550f,35f),center);
        panel.close=IconButton(board,"Close","icon_close",new Vector2(1f,1f),new Vector2(36f,11f),Cream,BrownInk);

        // These hit areas follow the original print UVs through the Blender orthographic camera.
        const float worldToCanvas=width/.4f;
        var cellSize=new Vector2(.317f*.85f*84f/1800f,.198f*92f/1140f)*worldToCanvas;
        panel.tiles=Elements.All.Select(info =>
        {
            int n=info.number;
            int row=n<=2 ? 0 : n<=10 ? 1 : 2;
            int col=n switch {1=>0,2=>17,<=4=>n-3,<=10=>n+7,<=12=>n-11,_=>n-1};
            float u=(144f+(col+.5f)*84f)/1800f;
            float v=(230f+(row+.5f)*92f)/1140f;
            var position=new Vector2(-.1565f+.317f*(.075f+.85f*u)+.008f,.099f-.198f*v)*worldToCanvas;
            var cell=Tile(board,center,position,cellSize-Vector2.one*2f,false,true,center);
            cell.border.sprite=null;
            cell.border.type=Image.Type.Simple;
            cell.background.sprite=null;
            cell.background.type=Image.Type.Simple;
            cell.symbol.fontSize=21f;
            return cell;
        }).ToArray();
        return panel;
    }
}
