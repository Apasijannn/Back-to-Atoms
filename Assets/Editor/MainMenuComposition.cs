using System;
using TMPro;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public static partial class GameBuilder
{
    const string MenuMaterials = "Assets/Art/Materials/MainMenu";

    [MenuItem("Tools/Back to Atoms/Apply Tabletop Main Menu")]
    public static void ApplyTabletopMenu()
    {
        if (!EditorSceneManager.SaveCurrentModifiedScenesIfUserWantsTo()) return;
        var scene = EditorSceneManager.OpenScene(MenuScene);
        ComposeTabletopMenu();
        EditorSceneManager.MarkSceneDirty(scene);
        if (!EditorSceneManager.SaveScene(scene)) throw new InvalidOperationException("MainMenu scene could not be saved.");
        Debug.Log("Tabletop main menu saved.");
    }

    static void ComposeTabletopMenu()
    {
        var controller = Object.FindFirstObjectByType<MainMenuController>();
        var camera = Camera.main;
        var light = GameObject.Find("Cahaya").GetComponent<Light>();
        var room = GameObject.Find("Lab malam");
        var previousCanvas = GameObject.Find("Menu di meja");
        var oldParts = new GameObject[room.transform.childCount];
        for (int i = 0; i < oldParts.Length; i++)
            oldParts[i] = room.transform.GetChild(i).gameObject;

        camera.orthographic = false;
        camera.usePhysicalProperties = true;
        camera.sensorSize = new Vector2(36f, 20.25f);
        camera.gateFit = Camera.GateFitMode.Overscan;
        camera.focalLength = camera.sensorSize.y / (2f*Mathf.Tan(19.4f*Mathf.Deg2Rad));
        camera.transform.position = new Vector3(-7.4f, 8.45f, -12.55f);
        camera.transform.LookAt(new Vector3(.17f, -.56f, .65f));
        camera.allowMSAA = true;
        camera.backgroundColor = Hex("#2C1933");

        RenderSettings.ambientMode = AmbientMode.Flat;
        RenderSettings.ambientLight = Hex("#8F839E");
        light.color = Hex("#FFF2DC");
        light.intensity = .89f;
        light.shadows = LightShadows.Soft;
        light.shadowStrength = .75f;
        light.transform.rotation = Quaternion.Euler(48f, -37f, 0f);

        var lamp = new GameObject("Lampu kardus", typeof(Light)).GetComponent<Light>();
        lamp.transform.SetParent(room.transform, false);
        lamp.transform.position = new Vector3(5.8f, 6.3f, -3.6f);
        lamp.transform.LookAt(new Vector3(2.45f, 1.12f, -1.9f));
        lamp.type = LightType.Spot;
        lamp.range = 11f;
        lamp.spotAngle = 63f;
        lamp.innerSpotAngle = 27f;
        lamp.color = Hex("#FFE7C5");
        lamp.intensity = 22f;
        lamp.shadows = LightShadows.None;

        var wallLight = new GameObject("Pantulan cahaya", typeof(Light)).GetComponent<Light>();
        wallLight.transform.SetParent(room.transform, false);
        wallLight.transform.localPosition = new Vector3(6.0f, 4.8f, 2.05f);
        wallLight.type = LightType.Point;
        wallLight.range = 5.2f;
        wallLight.color = Hex("#FFE4C6");
        wallLight.intensity = 5f;
        wallLight.shadows = LightShadows.None;

        if (!AssetDatabase.IsValidFolder(MenuMaterials))
            AssetDatabase.CreateFolder("Assets/Art/Materials", "MainMenu");
        Material Solid(string name, string color)
        {
            var path = MenuMaterials + "/" + name + ".mat";
            var material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (!material)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
                AssetDatabase.CreateAsset(material, path);
            }
            material.SetColor("_BaseColor", Hex(color));
            material.SetColor("_SpecColor", Color.black);
            material.SetFloat("_Smoothness", 0f);
            EditorUtility.SetDirty(material);
            return material;
        }

        GameObject Block(GameObject parent, string name, Material material,
            float x, float y, float z, float width, float height, float depth, Vector3 rotation = default)
        {
            return Part(parent, PrimitiveType.Cube, name, new Vector3(x,y,z), rotation,
                new Vector3(width,height,depth), material);
        }

        var table = Solid("Ubin meja", "#8AAB83");
        table.SetTexture("_BaseMap", AssetDatabase.LoadAssetAtPath<Texture2D>("Assets/Art/Scenery/meja_grid.png"));
        table.SetTextureScale("_BaseMap", new Vector2(2.55f, 2.72f));
        var trim = Solid("Tepi meja", "#2C5356");
        var wall = Solid("Dinding plum", "#3A2546");
        var cardboard = Solid("Karton", "#C29C7A");
        var paper = Solid("Kertas", "#E2D9C8");

        const float floorY = -8.60f;
        const float tableBaseY = -.49f;
        const float wallTopY = 6.35f;
        float wallHeight = wallTopY-floorY;
        float wallCenter = (wallTopY+floorY)/2f;
        var floor = Solid("Lantai lab", "#352A3F");
        Block(room, "Lantai", floor, 0f, floorY-.10f, 2.48f, 34f, .20f, 30f);
        Block(room, "Dinding belakang", wall, 0f, wallCenter, 10.76f, 24f, wallHeight, .26f);
        Block(room, "Dinding samping", wall, 7.85f, wallCenter, 2.65f, .25f, wallHeight, 16.2f);

        var tableFrame = new GameObject("Meja");
        tableFrame.transform.SetParent(room.transform, false);
        Block(tableFrame, "Badan meja", trim, 0f, -.25f, 2.48f, 15.5f, .48f, 16.22f);
        Block(tableFrame, "Ubin meja", table, 0f, -.035f, 2.48f, 15.5f, .07f, 16.22f);
        foreach (float x in new[] { -6.89f, 6.89f })
            foreach (float z in new[] { -4.05f, 9.74f })
                Block(tableFrame, "Kaki meja", trim, x, (floorY+tableBaseY)/2f, z,
                    .63f, tableBaseY-floorY, .63f);

        var box = new GameObject("Kardus terbuka");
        box.transform.SetParent(room.transform, false);
        box.transform.localPosition = new Vector3(1.96f, 0f, -2.6f);
        box.transform.localRotation = Quaternion.Euler(0f, -5f, 0f);
        box.transform.localScale = Vector3.one*1.10f;
        const float halfWidth = 2.35f, halfDepth = 1.65f, height = 1.65f, thickness = .105f;
        Block(box, "Dasar", cardboard, 0f,.06f,0f,4.7f,.12f,3.30f);
        float edgeX = halfWidth-thickness/2f;
        float edgeZ = halfDepth-thickness/2f;
        float sideDepth = 2f*(halfDepth-thickness);
        Block(box, "Depan", cardboard, 0f,height/2,-edgeZ,4.7f,height,thickness);
        Block(box, "Belakang", cardboard, 0f,height/2,edgeZ,4.7f,height,thickness);
        Block(box, "Kiri", cardboard, -edgeX,height/2,0f,thickness,height,sideDepth);
        Block(box, "Kanan", cardboard, edgeX,height/2,0f,thickness,height,sideDepth);
        Block(box, "Klep belakang", cardboard, 0f,height+.46f,halfDepth+.45f,4.66f,.075f,1.30f,new Vector3(-45f,0f,0f));
        Block(box, "Klep kiri", cardboard, -halfWidth-.61f,height+.34f,0f,1.42f,.075f,3.26f,new Vector3(0f,0f,-28f));
        Block(box, "Klep kanan", cardboard, halfWidth+.46f,height+.5f,0f,1.36f,.075f,3.26f,new Vector3(0f,0f,47f));

        void Prop(string label, string asset, Vector3 local, float size, float yaw)
        {
            var item = MenuProp(room, label, asset, box.transform.TransformPoint(local), size*box.transform.localScale.x, yaw-5f);
            item.transform.SetParent(box.transform, true);
        }

        Prop("Blender tim", ToolFolder+"blender.prefab", new Vector3(.17f,.64f,.53f), 2.57f, -10f);
        Prop("Kaleng soda", ItemFolder+"kaleng_soda.prefab", new Vector3(-1.00f,.79f,-.40f), 1.47f, 32f);
        Prop("Baterai", ToolFolder+"baterai.prefab", new Vector3(1.31f,.87f,.13f), 1.52f, 7f);
        Prop("Korek", ItemFolder+"korek.prefab", new Vector3(.82f,1.24f,-1.02f), 1.25f, 13f);
        var fruit = Solid("Jeruk", "#F68C36");
        Part(box, PrimitiveType.Sphere, "Jeruk", new Vector3(-.36f,1.45f,-1.05f),
            Vector3.zero, new Vector3(1.16f,1.08f,1.12f), fruit);

        var random = new System.Random(31);
        float Range(float a, float b) => Mathf.Lerp(a, b, (float)random.NextDouble());
        for (int i = 0; i < 7; i++)
        {
            float x = -1.78f+i*.59f;
            var angle = new Vector3(Range(-30f,30f), Range(-26f,26f), Range(-29f,29f));
            Block(box,"Lipatan kertas",paper,x,Range(.99f,1.25f),-1.10f,.72f,.07f,.61f,angle);
            Block(box,"Lipatan kertas",paper,x,Range(1.05f,1.30f),1.10f,.69f,.08f,.63f,-angle);
        }
        for (int i = 0; i < 3; i++)
        {
            float z = -.76f+i*.70f;
            Block(box,"Lipatan kertas",paper,-1.76f,1.2f,z,.58f,.08f,.73f,new Vector3(22f,0f,-31f));
            Block(box,"Lipatan kertas",paper,1.76f,1.2f,z,.57f,.07f,.84f,new Vector3(-12f,13f,33f));
        }

        string[] colors = { "#AD403C", "#C4773E", "#BF5538", "#AA9375", "#467088",
            "#4B415F", "#99403E", "#D05143", "#D38944", "#47734F" };
        float[] heights = { 2.23f,2.51f,2.45f,2.35f,2.55f,2.26f,2.59f,2.52f,2.78f,2.66f };
        float[] leans = { 3f,4f,4f,6f,6f,6f,-2f,-2f,-4f,-4f };
        for (int i = 0; i < colors.Length; i++)
        {
            var cover = Solid("Sampul "+(i+1), colors[i]);
            var book = new GameObject($"Buku {i+1}");
            book.transform.SetParent(room.transform, false);
            book.transform.localPosition = new Vector3(-5.63f+i*.61f+(i>=6?.23f:0f), .03f, 9.79f);
            book.transform.localRotation = Quaternion.Euler(0f,0f,leans[i]);
            var h = heights[i]+.68f;
            Block(book,"Halaman",paper,0f,h/2,0f,.36f,h-.10f,.76f);
            Block(book,"Punggung",cover,0f,h/2,-.42f,.47f,h,.11f);
            Block(book,"Sampul kiri",cover,-.205f,h/2,.015f,.060f,h,.87f);
            Block(book,"Sampul kanan",cover,.205f,h/2,.015f,.060f,h,.87f);
        }

        var stack = new GameObject("Buku bertumpuk");
        stack.transform.SetParent(room.transform,false);
        stack.transform.localPosition = new Vector3(1.44f,0f,8.44f);
        stack.transform.localRotation = Quaternion.Euler(0f, -8f, 0f);
        for (int i = 0; i < 2; i++)
        {
            var y = .06f+i*.25f;
            var cover = Solid(i==0 ? "Sampul jingga" : "Sampul hijau", i==0 ? "#B76242" : "#4D754F");
            Block(stack,"Halaman",paper,0f,y+.09f,0f,1.62f,.17f,1.04f);
            Block(stack,"Sampul",cover,0f,y,0f,1.70f,.05f,1.11f);
            Block(stack,"Sampul",cover,0f,y+.20f,0f,1.70f,.05f,1.11f);
            Block(stack,"Punggung",cover,0f,y+.1f,.51f,1.70f,.20f,.12f);
        }

        var board = new GameObject("Papan catatan");
        board.transform.SetParent(room.transform,false);
        board.transform.localPosition = new Vector3(7.61f,2.73f,.90f);
        board.transform.localRotation = Quaternion.Euler(0f,90f,0f);
        board.transform.localScale = new Vector3(1.18f,1.04f,1f);
        var frame = Solid("Bingkai papan", "#75523C");
        var cork = Solid("Gabus", "#A98360");
        var note = Solid("Kertas kuning", "#E9C68B");
        Block(board,"Bingkai",frame,0f,0f,0f,3.45f,2.35f,.17f);
        Block(board,"Gabus",cork,0f,0f,-.105f,3.24f,2.14f,.065f);
        Block(board,"Tabel unsur",paper,-.74f,.34f,-.16f,1.42f,1.12f,.022f,new Vector3(0f,0f,-5f));
        Block(board,"Catatan atom",paper,.82f,.36f,-.16f,.84f,1.00f,.022f,new Vector3(0f,0f,8f));
        Block(board,"Catatan kuning",note,.72f,-.65f,-.16f,.66f,.54f,.022f,new Vector3(0f,0f,-8f));
        Material[] groups = {Solid("Unsur biru","#6D909F"),Solid("Unsur kuning","#C6A966"),
            Solid("Unsur hijau","#749586"),Solid("Unsur merah","#B87C79")};
        for (int row=0; row<4; row++)
            for (int col=0; col<9; col++)
            {
                if (row==0 && col>0 && col<8 || row==1 && col>1 && col<6) continue;
                int group = col<2 ? 0 : col>6 ? 3 : row<3 ? 1 : 2;
                Block(board,"Petak unsur",groups[group],-1.22f+col*.111f,.66f-row*.126f,-.18f,.093f,.106f,.009f);
            }
        var pin = Solid("Pin", "#AC514A");
        Part(board,PrimitiveType.Sphere,"Pin",new Vector3(-.76f,.84f,-.19f),Vector3.zero,Vector3.one*.12f,pin);

        var atom = new GameObject("Sketsa atom", typeof(SpriteRenderer)).GetComponent<SpriteRenderer>();
        atom.transform.SetParent(board.transform,false);
        atom.transform.localPosition = new Vector3(.82f,.36f,-.19f);
        atom.transform.localRotation = Quaternion.Euler(0f,0f,8f);
        atom.sprite = LoadSprite("logo_atom");
        float ratio = .56f / atom.sprite.bounds.size.x;
        atom.transform.localScale = Vector3.one*ratio;
        atom.color = Hex("#62818B");

        foreach (var oldPart in oldParts) Object.DestroyImmediate(oldPart);

        var fireflies = Dust(room);
        fireflies.name = "Kunang-kunang";
        fireflies.transform.localPosition = new Vector3(.35f,1.45f,-1.05f);
        var particleShape = fireflies.shape;
        particleShape.scale = new Vector3(12f,2.6f,7f);
        var particleEmission = fireflies.emission;
        particleEmission.rateOverTime = 2.4f;

        // Remove the two objects left in scenes saved before shipment selection was retired.
        var oldShipmentPanel = GameObject.Find("Canvas").transform.Find("Pilih kiriman");
        if (oldShipmentPanel) Object.DestroyImmediate(oldShipmentPanel.gameObject);

        var surfaceUI = new GameObject("Menu di meja", typeof(RectTransform), typeof(Canvas), typeof(GraphicRaycaster));
        var ui = surfaceUI.GetComponent<Canvas>();
        ui.renderMode = RenderMode.WorldSpace;
        ui.worldCamera = camera;
        ui.sortingOrder = -1;
        var canvasRect = surfaceUI.GetComponent<RectTransform>();
        canvasRect.sizeDelta = new Vector2(650f, 700f);
        canvasRect.position = new Vector3(-4.19f,1.05f,-.28f);
        // Rotate around the table's long edge so horizontal baselines keep the same vanishing point.
        canvasRect.rotation = Quaternion.Euler(63f,0f,0f);
        canvasRect.localScale = new Vector3(.0088f,.00965f,.0088f);

        var main = controller.mainPanel;
        main.SetParent(canvasRect, false);
        main.anchorMin = Vector2.zero;
        main.anchorMax = Vector2.one;
        main.offsetMin = main.offsetMax = Vector2.zero;
        main.localScale = Vector3.one;
        if (previousCanvas) Object.DestroyImmediate(previousCanvas);
        var panel = (RectTransform)main.Find("Judul dan navigasi");
        panel.anchorMin = panel.anchorMax = new Vector2(0f,.5f);
        panel.anchoredPosition = Vector2.zero;
        var oldShipmentButton = panel.Find("Pilih kiriman");
        if (oldShipmentButton) Object.DestroyImmediate(oldShipmentButton.gameObject);
        var title = panel.Find("Judul").GetComponent<TMP_Text>();
        title.rectTransform.localRotation = Quaternion.identity;
        title.fontSize = 124f;
        title.rectTransform.anchoredPosition = new Vector2(0,180f);
        title.lineSpacing = -13f;
        panel.Find("Atom").localPosition = new Vector3(450f,141f,0f);
        panel.Find("Garis judul").localRotation = Quaternion.identity;
        var rule = (RectTransform)panel.Find("Garis judul");
        rule.anchoredPosition = new Vector2(9f,58f);
        rule.sizeDelta = new Vector2(377f,8f);
        Button[] buttons = { controller.play, controller.collection, controller.settings, controller.quit };
        for (int i = 0; i < buttons.Length; i++)
        {
            var button = buttons[i];
            var row = (RectTransform)button.transform;
            row.anchoredPosition = new Vector2(0f,-4f-i*67f);
            StyleTabletopOption(button);
        }

        foreach (string guid in AssetDatabase.FindAssets("t:Material", new[] { MenuMaterials }))
        {
            var material = AssetDatabase.LoadAssetAtPath<Material>(AssetDatabase.GUIDToAssetPath(guid));
            AssetDatabase.SaveAssetIfDirty(material);
        }
    }

    static void StyleTabletopOption(Button button)
    {
        var row = (RectTransform)button.transform;
        foreach (var name in new[] { "Penanda", "Ikon", "Panah" })
        {
            var existing = row.Find(name);
            if (existing) Object.DestroyImmediate(existing.gameObject);
        }

        var label = row.Find("Teks").GetComponent<TMP_Text>();
        label.fontSize = 50f;
        label.color = MenuCream;
        label.raycastTarget = false;
        button.targetGraphic = row.GetComponent<Image>();
        button.transition = Selectable.Transition.None;

        var left = new Vector2(0f,.5f);
        var yellow = Hex("#FFD369");
        var arrow = Rect(row,"Panah",left,new Vector2(3f,0f),new Vector2(40f,38f),left);
        var shaft = Rect(arrow,"Batang",left,new Vector2(3f,0f),new Vector2(25f,5.5f),left)
            .gameObject.AddComponent<Image>();
        shaft.sprite = RoundSprite;
        shaft.color = yellow;
        shaft.raycastTarget = false;
        var tip = Rect(arrow,"Ujung",left,new Vector2(21f,0f),new Vector2(38f,38f),new Vector2(.5f,.5f));
        tip.localRotation = Quaternion.Euler(0f,0f,180f);
        var head = tip.gameObject.AddComponent<Image>();
        head.sprite = LoadSprite("icon_back");
        head.color = yellow;
        head.raycastTarget = false;
        arrow.gameObject.SetActive(false);

        if (!row.TryGetComponent<MenuHover>(out var hover))
            hover = row.gameObject.AddComponent<MenuHover>();
        hover.label = label;
        hover.arrow = arrow.gameObject;
        hover.idleColor = MenuCream;
        hover.highlightedColor = yellow;
    }

}
