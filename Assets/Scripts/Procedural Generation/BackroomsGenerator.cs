using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using Mirror;

public class BackroomsGenerator : NetworkBehaviour
{
    [Header("Prefabs")]
    public GameObject[] normalRoomPrefabs;
    public GameObject escapeRoomPrefab;

    [Header("Items")]
    public List<GameObject> itemPrefabs;   // list of items to pick from
    [Range(0, 100)] public int itemChancePercent = 10;

    [Header("Monster")]
    public GameObject monsterPrefab;

    [Header("Settings")]
    public int viewRadius = 12;
    public int poolSize = 400;
    public float roomSize = 10f;
    public int seed = 0;
    public bool useRandomSeed = true;
    public int escapeRoomDistance = 50;
    public int monsterMinDistance = 20;
    public int monsterMaxDistance = 80;

    // Internal
    private Dictionary<Vector2Int, GameObject> activeRooms = new();
    private System.Random rng;

    private Vector2Int escapeRoomPos;
    private bool escapeRoomSpawned = false;

    private Vector2Int monsterRoomPos;
    private bool monsterSpawned = false;
    private GameObject monsterInstance;

    // ---------------------------------------------------------
    // SERVER START
    // ---------------------------------------------------------
    public override void OnStartServer()
    {
        if (useRandomSeed)
            seed = Random.Range(int.MinValue, int.MaxValue);

        rng = new System.Random(seed);
        Debug.Log($"[SERVER] World seed: {seed}");

        // Escape room location
        escapeRoomPos = RandomDirection() * escapeRoomDistance;

        // Monster spawn location
        monsterRoomPos = RandomDirection() * rng.Next(monsterMinDistance, monsterMaxDistance);

        StartCoroutine(WorldRoutine());
    }

    // ---------------------------------------------------------
    // WORLD LOOP
    // ---------------------------------------------------------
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

    // ---------------------------------------------------------
    // UPDATE WORLD
    // ---------------------------------------------------------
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

        foreach (var r in toRemove)
            activeRooms.Remove(r);
    }

    // ---------------------------------------------------------
    // SPAWN ROOM
    // ---------------------------------------------------------
    void SpawnRoomServer(Vector2Int coord)
    {
        GameObject prefab;

        // Spawn escape room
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

        // Try spawn item
        TrySpawnItem(coord, room);

        // Try spawn monster
        TrySpawnMonster(coord, room);
    }
    
    void DespawnRoomServer(Vector2Int coord)
    {
        if (activeRooms.TryGetValue(coord, out GameObject obj))
        {
            NetworkServer.Destroy(obj);
        }
    }

    // ---------------------------------------------------------
    // ITEM SPAWN
    // ---------------------------------------------------------
    void TrySpawnItem(Vector2Int coord, GameObject room)
    {
        if (itemPrefabs.Count == 0) return;

        // 10% deterministic chance
        int roll = Mathf.Abs((coord.GetHashCode() ^ seed) % 100);
        if (roll >= itemChancePercent) return;

        GameObject itemPrefab = itemPrefabs[Mathf.Abs((coord.GetHashCode() * seed)) % itemPrefabs.Count];

        Vector3 spawnPos = room.transform.position + new Vector3(
            (float)((coord.x * 13) % 5) - 2.5f,
            1f,
            (float)((coord.y * 7) % 5) - 2.5f
        );

        GameObject item = Instantiate(itemPrefab, spawnPos, Quaternion.identity);
        NetworkServer.Spawn(item);
    }

    // ---------------------------------------------------------
    // MONSTER SPAWN
    // ---------------------------------------------------------
    void TrySpawnMonster(Vector2Int coord, GameObject room)
    {
        if (monsterSpawned) return;
        if (monsterPrefab == null) return;

        if (coord != monsterRoomPos) return;

        monsterInstance = Instantiate(monsterPrefab, room.transform.position + Vector3.up, Quaternion.identity);
        NetworkServer.Spawn(monsterInstance);

        monsterSpawned = true;

        // Monster AI NavMesh needs navmesh at spawn
        BuildNavmesh(room);
    }

    // ---------------------------------------------------------
    // NAVMESH REBUILD
    // ---------------------------------------------------------
    public void BuildNavmesh(GameObject room)
    {
        NavMeshSurface surface = room.GetComponentInChildren<NavMeshSurface>();
        if (surface != null)
            surface.BuildNavMesh();
    }

    // ---------------------------------------------------------
    // UTILITIES
    // ---------------------------------------------------------
    Vector2Int RandomDirection()
    {
        int x = rng.Next(-1, 2);
        int y = rng.Next(-1, 2);
        if (x == 0 && y == 0) x = 1;
        return new Vector2Int(x, y);
    }

    Vector2Int WorldToGrid(Vector3 pos)
        => new Vector2Int(Mathf.RoundToInt(pos.x / roomSize), Mathf.RoundToInt(pos.z / roomSize));

    Vector3 GridToWorld(Vector2Int grid)
        => new Vector3(grid.x * roomSize, 0, grid.y * roomSize);
}
