using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(SceneScanner))]
public class SceneScannerEditor : Editor
{
    override public void OnInspectorGUI()
    {
        DrawDefaultInspector();
        SceneScanner scanner = (SceneScanner)target;
        if (GUILayout.Button("Scan"))
        {
            scanner.Scan(scanner.transform.position, true);
        }
    }
}
