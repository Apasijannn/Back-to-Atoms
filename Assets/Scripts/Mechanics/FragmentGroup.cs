using UnityEngine;

// Satu barang yang terdiri dari banyak potongan. Tiap potongan mengikuti dengan jeda yang sedikit berbeda.
public class FragmentGroup : MonoBehaviour
{
    const float MaxLag=.3f;

    public Transform[] pieces;

    // 0 berarti diam di meja, 1 berarti beterbangan di dalam blender.
    public float Stir { get; set; }

    Vector3[] homes;
    Quaternion[] rotations;
    Vector3[] current;
    Vector3[] velocity;

    void Awake()
    {
        homes=new Vector3[pieces.Length];
        rotations=new Quaternion[pieces.Length];
        current=new Vector3[pieces.Length];
        velocity=new Vector3[pieces.Length];
        for (int i=0;i<pieces.Length;i++)
        {
            // Potongan bisa berada di bawah induk yang diskalakan, jadi posisinya dihitung dari akar barang.
            homes[i]=transform.InverseTransformPoint(pieces[i].position);
            rotations[i]=pieces[i].localRotation;
            current[i]=pieces[i].position;
        }
    }

    void LateUpdate()
    {
        if (Time.deltaTime<=0f) return;
        float maxLag=MaxLag*transform.lossyScale.x;
        for (int i=0;i<pieces.Length;i++)
        {
            float height=.2f+.7f*Mathf.Repeat(i*.37f,1f)+.12f*Mathf.Sin(Time.time*13f+i*2f);
            var target=transform.TransformPoint(homes[i]+Vector3.up*(height*Stir));
            current[i]=Vector3.SmoothDamp(current[i],target,ref velocity[i],.03f+.01f*i);
            current[i]=target+Vector3.ClampMagnitude(current[i]-target,maxLag);
            pieces[i].position=current[i];
            // Putarannya ikut berhenti saat Stir kembali ke 0.
            pieces[i].localRotation=Quaternion.Euler(Time.time*400f%360f*Stir,0f,i*70f*Stir)*rotations[i];
        }
    }
}
