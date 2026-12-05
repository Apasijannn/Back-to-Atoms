using System;
using System.Linq;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.UI;

public static partial class GameBuilder
{
    const string PeriodicAssets=TeamPath+"Periodic/";

    static BoxCollider PlacePeriodicBoard(Transform parent)
    {
        var asset=AssetDatabase.LoadAssetAtPath<GameObject>(PeriodicAssets+"PeriodicClipboard.fbx");
        var print=AssetDatabase.LoadAssetAtPath<Texture2D>(PeriodicAssets+"periodic_print.png");
        if (!asset || !print) throw new InvalidOperationException("Import the PeriodicClipboard FBX and print before building.");

        var root=new GameObject("Periodic Table Clipboard");
        root.transform.SetParent(parent,false);
        var model=(GameObject)PrefabUtility.InstantiatePrefab(asset,root.transform);
        model.transform.localScale=Vector3.one*5.5f;
        model.transform.localRotation=Quaternion.Euler(0f,180f,0f);
        var wood=Toon("periodic_wood","#896344");
        var paper=Toon("periodic_paper","#F2E2BF");
        var metal=Toon("periodic_clip","#434945");
        var pin=Toon("periodic_rivets","#877963");
        var face=Toon("periodic_print","#FFFFFF");
        face.SetTexture("_BaseMap",print);
        face.SetTextureScale("_BaseMap",new Vector2(.85f,1f));
        face.SetTextureOffset("_BaseMap",new Vector2(.075f,0f));
        EditorUtility.SetDirty(face);
        if (AssetImporter.GetAtPath(AssetDatabase.GetAssetPath(print)) is TextureImporter importer && importer.wrapMode!=TextureWrapMode.Clamp)
        {
            importer.wrapMode=TextureWrapMode.Clamp;
            importer.SaveAndReimport();
        }

        var renderers=model.GetComponentsInChildren<Renderer>();
        var bounds=renderers[0].bounds;
        bool hasPrint=false;
        foreach (var renderer in renderers)
        {
            bounds.Encapsulate(renderer.bounds);
            var materials=renderer.sharedMaterials;
            for (int i=0;i<materials.Length;i++)
            {
                string name=materials[i] ? materials[i].name : "";
                if (name.Contains("Periodic table print",StringComparison.OrdinalIgnoreCase))
                {
                    materials[i]=face;
                    hasPrint=true;
                }
                else if (name.Contains("walnut",StringComparison.OrdinalIgnoreCase)) materials[i]=wood;
                else if (name.Contains("parchment",StringComparison.OrdinalIgnoreCase)) materials[i]=paper;
                else if (name.Contains("rivet",StringComparison.OrdinalIgnoreCase)) materials[i]=pin;
                else materials[i]=metal;
            }
            renderer.sharedMaterials=materials;
        }
        if (!hasPrint) throw new InvalidOperationException("Clipboard FBX has no periodic print material slot.");

        var hit=root.AddComponent<BoxCollider>();
        hit.center=bounds.center;
        hit.size=new Vector3(bounds.size.x,Mathf.Max(.08f,bounds.size.y),bounds.size.z);
        root.transform.localPosition=new Vector3(3.15f,.026f-bounds.min.y,-3.05f);
        return hit;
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
