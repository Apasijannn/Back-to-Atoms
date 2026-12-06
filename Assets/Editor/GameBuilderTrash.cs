using System;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

public static partial class GameBuilder
{
    const string TrashModelPath=TeamPath+"Alat/trash.fbx";
    // Badan memakai hijau zamrud dari latar, tutup memakai logam tim.
    const string TrashBodyMaterial="Assets/Art/Materials/zamrud.mat";
    const string TrashLidMaterial=GeneratedMaterials+"team_logam.mat";
    // Di meja, di depan kiri talenan, sehingga terlihat di pojok kiri bawah layar.
    static readonly Vector3 TrashSpot=new Vector3(-3.4f,0f,-5.6f);
    const float TrashYaw=-138f;

    // Tempat sampah dari model tim. Slot "body" jadi badan, slot "lid" jadi tutup.
    // Setelah dibuat, posisi dan materialnya bisa diatur langsung di scene.
    public static TrashDropZone PlaceTrash(Transform parent)
    {
        var source=AssetDatabase.LoadAssetAtPath<GameObject>(TrashModelPath);
        var body=AssetDatabase.LoadAssetAtPath<Material>(TrashBodyMaterial);
        var metal=AssetDatabase.LoadAssetAtPath<Material>(TrashLidMaterial);
        if (!source || !body || !metal) throw new InvalidOperationException("Missing trash model or materials.");

        var root=new GameObject("Tempat sampah").transform;
        root.SetParent(parent,false);
        root.SetPositionAndRotation(TrashSpot,Quaternion.Euler(0f,TrashYaw,0f));
        var model=Object.Instantiate(source,root,false);
        model.name="Model";
        // Engsel tutup di model ada di sisi +X. Model diputar supaya engselnya di belakang, jauh dari kamera.
        model.transform.localRotation=Quaternion.Euler(0f,-90f,0f);

        Transform lidPart=null;
        foreach (var part in model.GetComponentsInChildren<MeshRenderer>())
        {
            var slots=part.sharedMaterials;
            for (int i=0;i<slots.Length;i++)
            {
                bool isLid=slots[i] && slots[i].name.ToLowerInvariant().Contains("lid");
                if (isLid) lidPart=part.transform;
                slots[i]=isLid ? metal : body;
            }
            part.sharedMaterials=slots;
        }
        if (!lidPart) throw new InvalidOperationException("trash.fbx needs a part with the \"lid\" material.");

        // Pivot tutup dari Blender ada di engselnya. Engsel dibuat lurus terhadap tempat sampah
        // supaya tutup cukup diputar di sumbu X.
        var hinge=new GameObject(TrashDropZone.HingeName).transform;
        hinge.SetParent(root,false);
        hinge.position=lidPart.position;
        lidPart.SetParent(hinge,true);

        // Dasar tempat sampah tepat di permukaan meja.
        var bounds=new Bounds(root.position,Vector3.zero);
        bool first=true;
        foreach (var part in root.GetComponentsInChildren<Renderer>())
        {
            if (first) bounds=part.bounds;
            else bounds.Encapsulate(part.bounds);
            first=false;
        }
        root.position+=Vector3.up*(TrashSpot.y-bounds.min.y);

        var trash=root.gameObject.AddComponent<TrashDropZone>();
        trash.lid=hinge;
        return trash;
    }
}
