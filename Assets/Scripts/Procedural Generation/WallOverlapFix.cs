using System.Collections.Generic;
using UnityEngine;

public class WallOverlapFix : MonoBehaviour
{
    public float overlapThreshold = 0.01f; // tolerance for floating point errors

    void Start()
    {
        RemoveDuplicateWalls();
    }

    void RemoveDuplicateWalls()
    {
        // Get all walls in the scene (tag them as "Wall" in the Inspector)
        GameObject[] walls = GameObject.FindGameObjectsWithTag("Wall");
        HashSet<GameObject> toDelete = new HashSet<GameObject>();

        for (int i = 0; i < walls.Length; i++)
        {
            if (toDelete.Contains(walls[i])) continue;

            for (int j = i + 1; j < walls.Length; j++)
            {
                if (toDelete.Contains(walls[j])) continue;

                // Compare positions and rotations
                if (Vector3.Distance(walls[i].transform.position, walls[j].transform.position) < overlapThreshold &&
                    Quaternion.Angle(walls[i].transform.rotation, walls[j].transform.rotation) < 0.1f)
                {
                    // Delete only the second wall in the pair
                    toDelete.Add(walls[j]);
                }
            }
        }

        // Actually delete duplicates
        foreach (GameObject wall in toDelete)
        {
            Destroy(wall);
        }

        Debug.Log($"Removed {toDelete.Count} duplicate walls.");
    }
}
