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

    // Kertas tabel periodik dari Figma (@2x). Tata letaknya dihitung dalam ukuran 1x, 1107 x 688.
    const string PanelArt=PeriodicAssets+"Frame 3.png";
    const string CellArt=PeriodicAssets+"cell.png";
    // Ukuran kertas dan letak grid abu-abunya (piksel 1x, dari kiri atas gambar).
    // Ukuran kertas 1x. Versi lama panel_bg.png lebarnya 1247, kertas baru lebih sempit 70 px di tiap sisi.
    static readonly Vector2 ArtSize=new Vector2(1107f,688f);
    // Skala sama seperti sebelum gambar dipotong (lebar 1247 tampil 1180), jadi kotak unsur tetap seukuran.
    const float PanelScale=1180f/1247f;
    static readonly Vector2 PanelSize=ArtSize*PanelScale;
    const float CellSize=48f*PanelScale;
    const float GridLeft=101f;
    const float GridColumn=50.41f;
    const float PeriodFourTop=306.5f;
    const float GridRow=50.33f;

    static CollectionPanel BuildPeriodicPanel(Transform canvas,CardPopup card,ToolController controller)
    {
        var center=new Vector2(.5f,.5f);
        var (overlay,board)=Overlay(canvas,"Periodic Table Panel",PanelSize);
        UnityEngine.Object.DestroyImmediate(board.Find("Isi").gameObject);
        UnityEngine.Object.DestroyImmediate(board.Find("Bayangan").gameObject);

        var panel=overlay.gameObject.AddComponent<CollectionPanel>();
        panel.overlay=overlay;
        panel.card=board;
        panel.cardPopup=card;
        panel.tools=controller;
        panel.periodicLayout=true;
        panel.counter=Text(board,"Count","0/18 discovered",25f,Ink,TextAlignmentOptions.Center,FontStyles.Normal,center,Vector2.zero,new Vector2(550f,35f),center);
        panel.tiles=Elements.All.Select(_ => Tile(board,center,Vector2.zero,Vector2.one*CellSize,false,true,center)).ToArray();
        DressPeriodicPanel(panel);
        return panel;
    }

    // Memasang Frame 3.png dan cell.png ke panel yang sudah ada. Posisi awalnya mengikuti grid di gambar,
    // setelah itu semuanya bisa digeser langsung di Canvas.
    public static void DressPeriodicPanel(CollectionPanel panel)
    {
        var board=panel.card;
        var old=board.Find("Orthographic clipboard");
        if (old) UnityEngine.Object.DestroyImmediate(old.gameObject);
        if (panel.close)
        {
            UnityEngine.Object.DestroyImmediate(panel.close.gameObject);
            panel.close=null;
        }
        var title=board.Find("Title");
        var titleText=title ? title.GetComponent<TMP_Text>() : null;
        if (!titleText) titleText=Text(board,"Title","Periodic Table",46f,Ink,TextAlignmentOptions.Center,FontStyles.Bold,new Vector2(.5f,.5f),Vector2.zero,new Vector2(700f,64f),new Vector2(.5f,.5f));
        PeriodicBoard(board,panel.tiles,titleText,panel.counter);
    }

    // Panel "Collection complete" memakai papan yang sama: judul di tempat judul tabel,
    // subjudul di tempat hitungan, 18 unsur di kotaknya. Tombol ada di bawah papan.
    public static void DressCompletePanel(CompletePanel panel)
    {
        var board=panel.card;
        foreach (var name in new[] {"Isi","Bayangan","Logo"})
        {
            var part=board.Find(name);
            if (part) UnityEngine.Object.DestroyImmediate(part.gameObject);
        }
        float rim=PeriodicBoard(board,panel.tiles,panel.title,panel.subtitle);
        panel.title.fontSize=46f;
        panel.subtitle.fontSize=25f;
        panel.subtitle.color=Ink;
        // Papan dinaikkan supaya papan dan tombol di bawahnya berada di tengah layar, di atas toolbar.
        board.anchoredPosition=new Vector2(0f,60f);
        PlaceBelowBoard(panel.stay,-175f,300f,rim);
        PlaceBelowBoard(panel.next,175f,330f,rim);
    }

    // Bagian atas tombol 24 di bawah tepi bawah papan kayu.
    static void PlaceBelowBoard(Button button,float x,float width,float rim)
    {
        var rect=(RectTransform)button.transform;
        rect.anchorMin=rect.anchorMax=new Vector2(.5f,0f);
        rect.pivot=new Vector2(.5f,1f);
        rect.anchoredPosition=new Vector2(x,-24f-rim);
        rect.sizeDelta=new Vector2(width,rect.sizeDelta.y);
        var label=button.GetComponentInChildren<TMP_Text>();
        if (label) ((RectTransform)label.transform).sizeDelta=rect.sizeDelta-new Vector2(24f,8f);
        rect.SetAsLastSibling();
    }

    // Memasang Frame 3.png dan cell.png ke papan. Posisi awalnya mengikuti grid di gambar,
    // setelah itu semuanya bisa digeser langsung di Canvas.
    // Mengembalikan tebal tepi bawah papan kayu di bawah kertas (0 kalau gambar papan belum dirender).
    static float PeriodicBoard(RectTransform board,ElementTile[] tiles,TMP_Text title,TMP_Text counter)
    {
        ImportUiSprite(PanelArt,Vector4.zero);
        ImportUiSprite(CellArt,new Vector4(10f,10f,10f,10f));
        var panelSprite=AssetDatabase.LoadAssetAtPath<Sprite>(PanelArt);
        var cellSprite=AssetDatabase.LoadAssetAtPath<Sprite>(CellArt);
        if (!panelSprite || !cellSprite) throw new InvalidOperationException("Frame 3.png and cell.png must be in "+PeriodicAssets);
        var center=new Vector2(.5f,.5f);
        board.sizeDelta=PanelSize;

        var art=board.Find("Panel");
        if (!art) art=Rect(board,"Panel",center,Vector2.zero,PanelSize,center);
        art.SetAsFirstSibling();
        var image=art.GetComponent<Image>();
        if (!image) image=art.gameObject.AddComponent<Image>();
        image.sprite=panelSprite;
        image.type=Image.Type.Simple;
        image.color=Color.white;
        // Menahan klik di atas papan supaya hanya klik di luar papan yang menutup panel.
        image.raycastTarget=true;
        ((RectTransform)art).sizeDelta=PanelSize;
        float rim=AddPeriodicBoardArt(board);

        var titleRect=(RectTransform)title.transform;
        titleRect.anchorMin=titleRect.anchorMax=titleRect.pivot=center;
        titleRect.anchoredPosition=FromArt(ArtSize.x/2f,62f);
        titleRect.sizeDelta=new Vector2(700f,64f);
        var counterRect=(RectTransform)counter.transform;
        counterRect.anchorMin=counterRect.anchorMax=counterRect.pivot=center;
        counterRect.anchoredPosition=FromArt(ArtSize.x/2f,112f);
        counterRect.sizeDelta=new Vector2(550f,35f);

        for (int i=0;i<tiles.Length && i<Elements.All.Length;i++)
        {
            var info=Elements.All[i];
            var tile=tiles[i];
            int n=info.number;
            int row=n<=2 ? 0 : n<=10 ? 1 : 2;
            int col=n switch {1=>0,2=>17,<=4=>n-3,<=10=>n+7,<=12=>n-11,_=>n-1};
            float top=PeriodFourTop-(3-row)*GridRow;
            var rect=(RectTransform)tile.transform;
            rect.name="Cell "+info.symbol;
            rect.anchorMin=rect.anchorMax=rect.pivot=center;
            rect.anchoredPosition=FromArt(GridLeft+col*GridColumn+24f,top+24f);
            rect.sizeDelta=Vector2.one*CellSize;
            // Kotak induk hanya area klik. Gambar sel ada di anak "Isi" dan ikut ukuran induknya.
            tile.border.sprite=null;
            tile.border.type=Image.Type.Simple;
            tile.border.color=Color.clear;
            tile.background.sprite=cellSprite;
            tile.background.type=Image.Type.Sliced;
            tile.background.pixelsPerUnitMultiplier=1f;
            Fill((RectTransform)tile.background.transform);
            Fill((RectTransform)tile.symbol.transform);
            tile.symbol.fontSize=21f;
            if (tile.button) tile.button.targetGraphic=tile.background;
        }
        return rim;
    }

    static Vector2 FromArt(float x,float y) => new Vector2(x-ArtSize.x/2f,ArtSize.y/2f-y)*PanelScale;

    static void Fill(RectTransform rect)
    {
        rect.anchorMin=Vector2.zero;
        rect.anchorMax=Vector2.one;
        rect.pivot=new Vector2(.5f,.5f);
        rect.anchoredPosition=Vector2.zero;
        rect.sizeDelta=Vector2.zero;
    }

    static void ImportUiSprite(string path,Vector4 border)
    {
        var importer=AssetImporter.GetAtPath(path) as TextureImporter;
        if (!importer) return;
        // Gambar @2x dari Figma lebih lebar dari 2048, jadi batas ukurannya dinaikkan supaya tidak diperkecil.
        if (importer.textureType==TextureImporterType.Sprite && importer.spriteBorder==border && importer.maxTextureSize>=4096) return;
        importer.textureType=TextureImporterType.Sprite;
        importer.spriteImportMode=SpriteImportMode.Single;
        importer.alphaIsTransparency=true;
        importer.mipmapEnabled=false;
        importer.textureCompression=TextureImporterCompression.Uncompressed;
        importer.spriteBorder=border;
        importer.maxTextureSize=4096;
        importer.SaveAndReimport();
    }
}
