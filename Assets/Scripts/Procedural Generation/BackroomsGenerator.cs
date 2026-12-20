using System;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;
using Mirror;
using Random = UnityEngine.Random;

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
    public float roomSize = 10f;
    [SyncVar] public int seed;
    public bool useRandomSeed = true;
    public int escapeRoomDistance = 50;
    public int monsterMinDistance = 20;
    public int monsterMaxDistance = 80;

    private bool isUpdating;

    // Internal
    private Dictionary<Vector2Int, GameObject> activeRooms = new();
    private System.Random rng;

    [SyncVar] private Vector2Int escapeRoomPos;
    private bool escapeRoomSpawned;

    private Vector2Int monsterRoomPos;
    private GameObject monsterInstance;

    private List<Vector2Int> lastGridPos = new();
    private List<Vector2Int> currentGridPos = new();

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
        escapeRoomPos = RandomDirection(1) * escapeRoomDistance;

        // Monster spawn location
        monsterRoomPos = RandomDirection(2) * rng.Next(monsterMinDistance, monsterMaxDistance);
        UpdateWorldAround(currentGridPos);
    }

    private void FixedUpdate()
    {
        currentGridPos.Clear();
        if (isServer)
        {
            foreach (var conn in NetworkServer.connections.Values)
            {
                if (conn != null && conn.identity != null)
                {
                    currentGridPos.Add(WorldToGrid(conn.identity.transform.position));
                }
            }
        }
        else if (isClient && NetworkClient.localPlayer != null)
        {
            currentGridPos.Add(WorldToGrid(NetworkClient.localPlayer.transform.position));
        }
        if(currentGridPos.Count == 0) return;
        
        if (HavePositionsChanged() && !isUpdating)
        {
            lastGridPos.Clear();
            lastGridPos.AddRange(currentGridPos);
            //Awaitable.Run(UpdateWorldAround(currentGridPos));
            _ = UpdateWorldAround(new List<Vector2Int>(currentGridPos));
        }
    }

    private bool HavePositionsChanged()
    {
        if (lastGridPos.Count != currentGridPos.Count) return true;

        for (int i = 0; i < currentGridPos.Count; i++)
        {
            if (lastGridPos[i] != currentGridPos[i]) return true;
        }

        return false;
    }
    private async Awaitable UpdateWorldAround(List<Vector2Int> playerGridPos)
    {
        isUpdating = true;
        try
        {
            HashSet<Vector2Int> needed = new();
            int spawnedThisFrame = 0;

            foreach (Vector2Int playerGridPosition in playerGridPos)
            {
                for (int x = -1; x <= 1; x++)
                {
                    for (int y = -1; y <= 1; y++)
                    {
                        Vector2Int coord = new Vector2Int(playerGridPosition.x + x, playerGridPosition.y + y);
                        needed.Add(coord);
                        if (!activeRooms.ContainsKey(coord))
                            SpawnRoomServer(coord);
                    }
                }
                for (int x = -viewRadius; x <= viewRadius; x++)
                {
                    for (int y = -viewRadius; y <= viewRadius; y++)
                    {
                        Vector2Int coord = new Vector2Int(playerGridPosition.x + x, playerGridPosition.y + y);
                        needed.Add(coord);
                        if (!activeRooms.ContainsKey(coord))
                        {
                            SpawnRoomServer(coord);
                            spawnedThisFrame++;

                            if (spawnedThisFrame >= 2) // tweak this number (1-5) for speed vs smoothness
                            {
                                spawnedThisFrame = 0;
                                await Awaitable.NextFrameAsync();
                            }
                        }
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
        finally
        {
            isUpdating = false;
        }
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
        activeRooms[coord] = room;

        if (isServer)
        {
            // Try spawn item
            TrySpawnItem(coord, room);

            // Try spawn monster
            TrySpawnMonster(coord, room);
        }
    }
    
    void DespawnRoomServer(Vector2Int coord)
    {
        if (activeRooms.TryGetValue(coord, out GameObject obj))
        {
            Destroy(obj);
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
            (coord.x * 13) % 5 - 2.5f,
            1f,
            (coord.y * 7) % 5 - 2.5f
        );

        Instantiate(itemPrefab, spawnPos, Quaternion.identity);
    }

    // ---------------------------------------------------------
    // MONSTER SPAWN
    // ---------------------------------------------------------
    void TrySpawnMonster(Vector2Int coord, GameObject room)
    {
        if (monsterInstance == null || monsterPrefab == null || coord != monsterRoomPos) return;
        
        BuildNavmesh(room);
        monsterInstance = Instantiate(monsterPrefab, room.transform.position + Vector3.up, Quaternion.identity);
    }

    // ---------------------------------------------------------
    // NAVMESH REBUILD
    // ---------------------------------------------------------
    void BuildNavmesh(GameObject room)
    {
        NavMeshSurface surface = room.GetComponentInChildren<NavMeshSurface>();
        if (surface != null)
            surface.BuildNavMesh();
    }

    // ---------------------------------------------------------
    // UTILITIES
    // ---------------------------------------------------------
    Vector2Int RandomDirection(int num)
    {
        int x = GetDigit(num); //rng.Next(-1, 2);
        int y = GetDigit(num*-1);
        if (x == 0 && y == 0) x = 1;
        return new Vector2Int(x, y);
    }
    
    int GetDigit( int k)
    {
        // k is the positioning of the digit I want to get from the number
        // I want to divide integer number to 10....0 (number of 0s is k) and then % 10
        // to get the last digit of the new number
        return (int)(seed / Math.Pow(10, k)) % 10;
        
        //From Stack Overflow <3
    }

    Vector2Int WorldToGrid(Vector3 pos) => new Vector2Int(Mathf.RoundToInt(pos.x / roomSize), Mathf.RoundToInt(pos.z / roomSize));
    Vector3 GridToWorld(Vector2Int grid) => new Vector3(grid.x * roomSize, 0, grid.y * roomSize);
}
//Got to rewrite this entire script because game freezes when waking from room to room