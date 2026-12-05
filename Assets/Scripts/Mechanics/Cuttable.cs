using System.Collections.Generic;
using UnityEngine;

// Barang yang bisa dipotong.
// Kalau Pieces diisi prefab potongan dari Blender, barang diganti dengan prefab itu.
// Kalau kosong, mesh dibelah lewat kode. Mesh itu harus memakai Read/Write di import settings.
[RequireComponent(typeof(TableItem))]
public class Cuttable : MonoBehaviour
{
    public TableItem[] pieces;
    [Tooltip("Berapa kali barang dan potongannya bisa dibelah lewat kode.")]
    [Min(0)] public int cutsLeft=2;
    [Tooltip("Barang yang lebih sempit dari ini tidak bisa dibelah lewat kode.")]
    [Min(.1f)] public float minWidth=.4f;
    [Min(0f)] public float slideDistance=.22f;

    readonly List<Mesh> ownedMeshes=new List<Mesh>();

    bool HasPieces => pieces!=null && pieces.Length>0;

    public bool CanCut => HasPieces || (cutsLeft>0 && GetComponent<TableItem>().Bounds.size.x>=minWidth);

    // Posisi potong mengikuti klik, tetapi potongannya tidak boleh terlalu tipis.
    public float CutPosition(Vector3 point)
    {
        var bounds=GetComponent<TableItem>().Bounds;
        return Mathf.Clamp(point.x,Mathf.Lerp(bounds.min.x,bounds.max.x,.25f),Mathf.Lerp(bounds.min.x,bounds.max.x,.75f));
    }

    public void Cut(float x)
    {
        if (HasPieces) SwapToPieces();
        else CutMeshes(x);
        Sfx.Play(Sfx.Kind.Knife);
        if (TryGetComponent<Item>(out var item)) item.Remove();
        else Destroy(gameObject);
    }

    void SwapToPieces()
    {
        for (int i=0;i<pieces.Length;i++)
        {
            if (!pieces[i]) continue;
            var piece=Instantiate(pieces[i],transform.position,transform.rotation,transform.parent);
            if (piece.Item) piece.Item.TraceFrom(GetComponent<Item>());
            piece.SlideBy(Vector3.right*((i-(pieces.Length-1)*.5f)*slideDistance*2f));
        }
    }

    void CutMeshes(float x)
    {
        var right=new GameObject(name).transform;
        var left=new GameObject(name).transform;
        var rightMeshes=new List<Mesh>();
        var leftMeshes=new List<Mesh>();
        var point=new Vector3(x,0f,0f);
        foreach (var part in GetComponentsInChildren<MeshFilter>())
        {
            var source=part.GetComponent<MeshRenderer>();
            if (!part.sharedMesh || !source) continue;
            if (!part.sharedMesh.isReadable)
            {
                Debug.LogError($"Cuttable: nyalakan Read/Write di import settings untuk mesh {part.name}.",part);
                AddPart(part,source,part.sharedMesh,source.bounds.center.x>=x ? right : left);
                continue;
            }
            // Bidang potong diubah ke koordinat lokal mesh.
            var t=part.transform;
            var localPoint=t.InverseTransformPoint(point);
            var plane=new Plane(localPoint,t.InverseTransformPoint(point+Vector3.up),t.InverseTransformPoint(point+Vector3.forward));
            if (!plane.GetSide(t.InverseTransformPoint(point+Vector3.right))) plane.Flip();
            MeshCutter.Cut(part.sharedMesh,plane,out var positive,out var negative);
            if (positive)
            {
                AddPart(part,source,positive,right);
                rightMeshes.Add(positive);
            }
            if (negative)
            {
                AddPart(part,source,negative,left);
                leftMeshes.Add(negative);
            }
        }
        Finish(right,rightMeshes,Vector3.right);
        Finish(left,leftMeshes,Vector3.left);
    }

    static void AddPart(MeshFilter source,MeshRenderer sourceRenderer,Mesh mesh,Transform parent)
    {
        var part=new GameObject(source.name);
        part.transform.SetPositionAndRotation(source.transform.position,source.transform.rotation);
        part.transform.localScale=source.transform.lossyScale;
        part.transform.SetParent(parent,true);
        part.AddComponent<MeshFilter>().sharedMesh=mesh;
        var target=part.AddComponent<MeshRenderer>();
        target.sharedMaterials=sourceRenderer.sharedMaterials;
        target.shadowCastingMode=sourceRenderer.shadowCastingMode;
    }

    void Finish(Transform piece,List<Mesh> meshes,Vector3 direction)
    {
        var renderers=piece.GetComponentsInChildren<MeshRenderer>();
        if (renderers.Length==0)
        {
            Destroy(piece.gameObject);
            return;
        }

        // Pivot potongan dipindahkan ke tengah bawah.
        var bounds=renderers[0].bounds;
        foreach (var part in renderers) bounds.Encapsulate(part.bounds);
        foreach (var part in renderers) part.transform.SetParent(null,true);
        piece.position=new Vector3(bounds.center.x,0f,bounds.center.z);
        foreach (var part in renderers) part.transform.SetParent(piece,true);
        piece.SetParent(transform.parent,true);

        // Potongan tetap barang yang sama, termasuk kondisi gosongnya.
        var source=GetComponent<Item>();
        if (source)
        {
            var result=piece.gameObject.AddComponent<Item>();
            result.id=source.id;
            result.TraceFrom(source);
        }
        var item=piece.GetComponent<TableItem>() ? piece.GetComponent<TableItem>() : piece.gameObject.AddComponent<TableItem>();
        var cuttable=piece.gameObject.AddComponent<Cuttable>();
        cuttable.cutsLeft=cutsLeft-1;
        cuttable.minWidth=minWidth;
        cuttable.slideDistance=slideDistance;
        cuttable.ownedMeshes.AddRange(meshes);
        var heat=GetComponent<HeatFx>();
        if (heat) piece.gameObject.AddComponent<HeatFx>().CopyFrom(heat);
        item.SlideBy(direction*slideDistance);
    }

    void OnDestroy()
    {
        foreach (var mesh in ownedMeshes) if (mesh) Destroy(mesh);
    }
}
