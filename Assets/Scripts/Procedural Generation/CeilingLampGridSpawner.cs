using UnityEngine;
using UnityEditor;

public class CeilingLampGridSpawner : MonoBehaviour
{
    public GameObject lampPrefab;
    public float spacing = 4f;
    public float ceilingWidth = 20f;
    public float ceilingLength = 20f;
    public float ceilingHeight = 3f;

    [HideInInspector] public bool autoClear = true;

    public void SpawnLamps()
    {
        if (lampPrefab == null)
        {
            Debug.LogError("Lamp prefab not assigned.");
            return;
        }

        if (autoClear)
        {
            // Remove old children
            for (int i = transform.childCount - 1; i >= 0; i--)
                DestroyImmediate(transform.GetChild(i).gameObject);
        }

        int lampsX = Mathf.FloorToInt(ceilingWidth / spacing);
        int lampsZ = Mathf.FloorToInt(ceilingLength / spacing);

        float startX = -ceilingWidth / 2f;
        float startZ = -ceilingLength / 2f;

        for (int x = 0; x <= lampsX; x++)
        {
            for (int z = 0; z <= lampsZ; z++)
            {
                Vector3 pos = new Vector3(startX + x * spacing, ceilingHeight, startZ + z * spacing);
                GameObject lamp = PrefabUtility.InstantiatePrefab(lampPrefab, transform) as GameObject;
                lamp.transform.position = pos;
            }
        }

        Debug.Log($"Spawned {(lampsX + 1) * (lampsZ + 1)} lamps.");
    }
}