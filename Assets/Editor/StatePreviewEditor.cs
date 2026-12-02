using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

// Dropdown state di Inspector untuk StatePreview.
[CustomEditor(typeof(StatePreview))]
public class StatePreviewEditor : Editor
{
    public override void OnInspectorGUI()
    {
        var preview=(StatePreview)target;
        var names=new[] { "Semua" }.Concat(preview.states.Select(state => state.name)).ToArray();
        EditorGUI.BeginChangeCheck();
        int picked=EditorGUILayout.Popup("Tampilkan",Mathf.Clamp(preview.current+1,0,names.Length-1),names)-1;
        if (EditorGUI.EndChangeCheck())
        {
            Undo.RecordObject(preview,"Ganti state");
            preview.current=picked;
            Apply(preview);
        }
        EditorGUILayout.Space();
        EditorGUI.BeginChangeCheck();
        DrawDefaultInspector();
        if (EditorGUI.EndChangeCheck()) Apply(preview);
        if (GUILayout.Button("Terapkan lagi")) Apply(preview);
    }

    static void Apply(StatePreview preview)
    {
        if (preview.model)
            Undo.RecordObjects(preview.model.GetComponentsInChildren<Renderer>(true).Select(part => (Object)part).ToArray(),"Ganti state");
        preview.Apply();
        EditorSceneManager.MarkSceneDirty(preview.gameObject.scene);
    }
}
