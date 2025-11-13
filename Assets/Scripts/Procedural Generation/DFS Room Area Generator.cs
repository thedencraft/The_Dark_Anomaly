using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using Mirror;

/// <summary>
/// Networked Backrooms Generator (Mirror)
/// - Server-authoritative infinite streaming
/// - Deterministic seed-based world
/// - Clients only view server-spawned rooms
/// </summary>
public class BackroomsGenerator : NetworkBehaviour
{
    [Header("Prefabs")]
    public GameObject[] normalRoomPrefabs;
    public GameObject escapeRoomPrefab;

    [Header("Settings")]
    public int viewRadius = 12;
    public int poolSize = 400;
    public float roomSize = 10f;
    public int seed = 0;
    public bool useRandomSeed = true;
    public int escapeRoomDistance = 50;

    // Internal
    private Dictionary<Vector2Int, GameObject> activeRooms = new();
    private System.Random rng;
    private Vector2Int escapeRoomPos;
    private bool escapeRoomSpawned = false;

    public override void OnStartServer()
    {
        if (useRandomSeed) seed = Random.Range(int.MinValue, int.MaxValue);
        rng = new System.Random(seed);
        Debug.Log($"[SERVER] World seed: {seed}");

        // Decide escape room location
        Vector2Int dir = new Vector2Int(rng.Next(-1, 2), rng.Next(-1, 2));
        if (dir == Vector2Int.zero) dir = Vector2Int.right;
        escapeRoomPos = dir * escapeRoomDistance;

        StartCoroutine(WorldRoutine());
    }

    private IEnumerator WorldRoutine()
    {
        while (true)
        {
            foreach (var conn in NetworkServer.connections.Values)
            {
                if (conn == null || conn.identity == null) continue;
                Transform playerTransform = conn.identity.transform;

                Vector2Int playerGrid = WorldToGrid(playerTransform.position);
                UpdateWorldAround(playerGrid);
            }


            yield return new WaitForSeconds(0.5f);
        }
    }

    void UpdateWorldAround(Vector2Int playerGridPos)
    {
        HashSet<Vector2Int> needed = new();

        for (int x = -viewRadius; x <= viewRadius; x++)
        {
            for (int y = -viewRadius; y <= viewRadius; y++)
            {
                Vector2Int coord = new Vector2Int(playerGridPos.x + x, playerGridPos.y + y);
                needed.Add(coord);

                if (!activeRooms.ContainsKey(coord))
                {
                    SpawnRoomServer(coord);
                }
            }
        }

        List<Vector2Int> toRemove = new();
        foreach (var kvp in activeRooms)
        {
            if (!needed.Contains(kvp.Key))
            {
                DespawnRoomServer(kvp.Key);
                toRemove.Add(kvp.Key);
            }
        }

        foreach (var r in toRemove) activeRooms.Remove(r);
    }

    void SpawnRoomServer(Vector2Int coord)
    {
        GameObject prefab;

        if (!escapeRoomSpawned && coord == escapeRoomPos)
        {
            prefab = escapeRoomPrefab;
            escapeRoomSpawned = true;
        }
        else
        {
            prefab = normalRoomPrefabs[Mathf.Abs(coord.GetHashCode()) % normalRoomPrefabs.Length];
        }

        GameObject room = Instantiate(prefab, GridToWorld(coord), Quaternion.identity);
        NetworkServer.Spawn(room);
        activeRooms[coord] = room;
    }

    void DespawnRoomServer(Vector2Int coord)
    {
        if (activeRooms.TryGetValue(coord, out GameObject obj))
        {
            NetworkServer.Destroy(obj);
        }
    }

    Vector2Int WorldToGrid(Vector3 pos) =>
        new Vector2Int(Mathf.RoundToInt(pos.x / roomSize), Mathf.RoundToInt(pos.z / roomSize));

    Vector3 GridToWorld(Vector2Int grid) =>
        new Vector3(grid.x * roomSize, 0, grid.y * roomSize);
}
