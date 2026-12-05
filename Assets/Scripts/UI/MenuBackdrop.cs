using UnityEngine;

// Barang di latar menu mengapung pelan, dan kamera bergeser sedikit mengikuti kursor.
public class MenuBackdrop : MonoBehaviour
{
    public Transform[] floaters;
    public Camera view;

    Vector3[] homes;
    Quaternion[] rotations;
    Vector3 cameraHome;

    void Start()
    {
        homes=new Vector3[floaters.Length];
        rotations=new Quaternion[floaters.Length];
        for (int i=0;i<floaters.Length;i++)
        {
            homes[i]=floaters[i].position;
            rotations[i]=floaters[i].rotation;
        }
        if (view) cameraHome=view.transform.position;
    }

    void Update()
    {
        float time=Time.time;
        for (int i=0;i<floaters.Length;i++)
        {
            if (!floaters[i]) continue;
            floaters[i].position=homes[i]+Vector3.up*(.12f+.12f*Mathf.Sin(time*.9f+i*1.7f));
            floaters[i].rotation=Quaternion.Euler(0f,Mathf.Sin(time*.4f+i)*10f,Mathf.Sin(time*.7f+i*2f)*3f)*rotations[i];
        }
        if (!view) return;
        var mouse=new Vector2(Input.mousePosition.x/Mathf.Max(1,Screen.width)-.5f,Input.mousePosition.y/Mathf.Max(1,Screen.height)-.5f);
        var target=cameraHome+new Vector3(mouse.x*.6f,0f,mouse.y*.3f);
        view.transform.position=Vector3.Lerp(view.transform.position,target,1f-Mathf.Exp(-3f*Time.deltaTime));
    }
}
