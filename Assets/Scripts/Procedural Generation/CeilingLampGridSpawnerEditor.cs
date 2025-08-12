using UnityEditor;
using UnityEngine;

[CustomEditor(typeof(CeilingLampGridSpawner))]
public class CeilingLampGridSpawnerEditor : Editor
{
    public override void OnInspectorGUI()
    {
        DrawDefaultInspector();

        CeilingLampGridSpawner spawner = (CeilingLampGridSpawner)target;

        GUILayout.Space(10);
        if (GUILayout.Button("Spawn Lamps"))
        {
            spawner.SpawnLamps();
        }
    }
}