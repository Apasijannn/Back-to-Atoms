using System.Collections.Generic;
using UnityEngine;

// Membelah mesh dengan bidang datar. Bekas potongannya tidak ditutup, jadi cocok untuk barang berongga.
public static class MeshCutter
{
    struct Vertex
    {
        public Vector3 position;
        public Vector3 normal;
        public Vector2 uv;
    }

    class Builder
    {
        readonly List<Vector3> positions=new List<Vector3>();
        readonly List<Vector3> normals=new List<Vector3>();
        readonly List<Vector2> uvs=new List<Vector2>();
        readonly List<List<int>> triangles=new List<List<int>>();

        public void NextSubMesh() { triangles.Add(new List<int>()); }

        public void AddPolygon(List<Vertex> polygon)
        {
            if (polygon.Count<3) return;
            int start=positions.Count;
            foreach (var v in polygon)
            {
                positions.Add(v.position);
                normals.Add(v.normal);
                uvs.Add(v.uv);
            }
            var list=triangles[triangles.Count-1];
            for (int i=1;i<polygon.Count-1;i++)
            {
                list.Add(start);
                list.Add(start+i);
                list.Add(start+i+1);
            }
        }

        public Mesh Build(string name)
        {
            if (positions.Count==0) return null;
            var mesh=new Mesh { name=name };
            if (positions.Count>65535) mesh.indexFormat=UnityEngine.Rendering.IndexFormat.UInt32;
            mesh.SetVertices(positions);
            mesh.SetNormals(normals);
            mesh.SetUVs(0,uvs);
            mesh.subMeshCount=triangles.Count;
            for (int i=0;i<triangles.Count;i++) mesh.SetTriangles(triangles[i],i);
            mesh.RecalculateBounds();
            return mesh;
        }
    }

    // Plane memakai koordinat lokal mesh. Hasilnya null kalau sisi itu kosong.
    public static void Cut(Mesh source,Plane plane,out Mesh positive,out Mesh negative)
    {
        var positions=source.vertices;
        var normals=source.normals;
        var uvs=source.uv;
        var front=new Builder();
        var back=new Builder();
        var triangle=new Vertex[3];
        for (int sub=0;sub<source.subMeshCount;sub++)
        {
            front.NextSubMesh();
            back.NextSubMesh();
            var indices=source.GetTriangles(sub);
            for (int i=0;i<indices.Length;i+=3)
            {
                for (int k=0;k<3;k++)
                {
                    int index=indices[i+k];
                    triangle[k]=new Vertex
                    {
                        position=positions[index],
                        normal=normals.Length>0 ? normals[index] : Vector3.up,
                        uv=uvs.Length>0 ? uvs[index] : Vector2.zero
                    };
                }
                front.AddPolygon(Clip(triangle,plane,1f));
                back.AddPolygon(Clip(triangle,plane,-1f));
            }
        }
        positive=front.Build(source.name+"_a");
        negative=back.Build(source.name+"_b");
    }

    static List<Vertex> Clip(Vertex[] triangle,Plane plane,float sign)
    {
        var result=new List<Vertex>(4);
        bool hasArea=false;
        for (int i=0;i<3;i++)
        {
            var a=triangle[i];
            var b=triangle[(i+1)%3];
            float da=plane.GetDistanceToPoint(a.position)*sign;
            float db=plane.GetDistanceToPoint(b.position)*sign;
            if (da>0f) hasArea=true;
            if (da>=0f) result.Add(a);
            if ((da>0f && db<0f) || (da<0f && db>0f))
            {
                float t=da/(da-db);
                result.Add(new Vertex
                {
                    position=Vector3.Lerp(a.position,b.position,t),
                    normal=Vector3.Slerp(a.normal,b.normal,t),
                    uv=Vector2.Lerp(a.uv,b.uv,t)
                });
            }
        }
        // Segitiga yang pas di garis potong hanya masuk ke sisi depan.
        if (!hasArea && !(sign>0f && result.Count==3)) result.Clear();
        return result;
    }
}
