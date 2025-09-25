using System.Collections;
using System.Collections.Generic;
using Unity.AI.Navigation;
using UnityEngine;

/// <summary>
/// Backrooms Generator:
/// - Infinite streaming
/// - Room pooling
/// - Multiple prefabs
/// - Exactly 1 escape room guaranteed
/// </summary>
public class BackroomsGenerator : MonoBehaviour
{
    [Header("Prefabs")]
    public GameObject[] normalRoomPrefabs;
    public GameObject escapeRoomPrefab;

    [Header("References")]
    public GameObject[] players;

    [Header("World Settings")]
    public int viewRadius = 12;
    public int poolSize = 400;
    public float roomSize = 10f;
    public int seed = 0;
    public bool useRandomSeed = true;

    [Header("Escape Room Settings")]
    public Vector2Int? forcedEscapeRoomPos = null; // leave null = auto-random
    public int escapeRoomDistance = 50; // how far from origin the escape room is

    // Internal
    private Dictionary<Vector2Int, GameObject> activeRooms = new();
    private Queue<GameObject> roomPool = new();
    private Vector2Int playerGridPos;
    private System.Random rng;

    private bool escapeRoomSpawned = false;
    private Vector2Int escapeRoomPos;

    void Start()
    {
        players = GameObject.FindGameObjectsWithTag("Player");
        
        // Init seed
        if (useRandomSeed) seed = UnityEngine.Random.Range(int.MinValue, int.MaxValue);
        rng = new System.Random(seed);
        Debug.Log("seed: " + seed);

        // Decide escape room position once (deterministic)
        if (forcedEscapeRoomPos.HasValue)
        {
            escapeRoomPos = forcedEscapeRoomPos.Value;
        }
        else
        {
            // Pick a random direction, push it far away
            Vector2Int dir = new Vector2Int(rng.Next(-1, 2), rng.Next(-1, 2));
            if (dir == Vector2Int.zero) dir = Vector2Int.right;
            escapeRoomPos = dir * escapeRoomDistance;
        }
        Debug.Log("Escape room will be at " + escapeRoomPos);

        // Preload pool with random normal prefabs
        for (int i = 0; i < poolSize; i++)
        {
            var prefab = normalRoomPrefabs[rng.Next(normalRoomPrefabs.Length)];
            var obj = Instantiate(prefab);
            obj.SetActive(false);
            roomPool.Enqueue(obj);
        }

        // Initial load
        UpdateWorld(true);
    }

    void Update()
    {
        foreach (GameObject player in players)
        {
            Vector2 playerPos2D = new Vector2(player.transform.position.x, player.transform.position.z);
            Vector2Int newGridPos = Vector2Int.RoundToInt(playerPos2D / roomSize);
            if (newGridPos != playerGridPos)
            {
                playerGridPos = newGridPos;
                UpdateWorld();
            }
        }
    }

    void UpdateWorld(bool instant = false)
    {
        HashSet<Vector2Int> neededCoords = new();

        // Collect which coords are needed
        for (int x = -viewRadius; x <= viewRadius; x++)
        {
            for (int y = -viewRadius; y <= viewRadius; y++)
            {
                Vector2Int coord = new Vector2Int(playerGridPos.x + x, playerGridPos.y + y);
                neededCoords.Add(coord);

                if (!activeRooms.ContainsKey(coord))
                {
                    if (instant)
                        SpawnRoom(coord);
                    else
                        StartCoroutine(SpawnRoomAsync(coord)); // spread load
                }
            }
        }

        // Remove unneeded rooms
        List<Vector2Int> toRemove = new();
        foreach (var kvp in activeRooms)
        {
            if (!neededCoords.Contains(kvp.Key))
            {
                DespawnRoom(kvp.Key);
                toRemove.Add(kvp.Key);
            }
        }
        foreach (var r in toRemove) activeRooms.Remove(r);
        GetComponent<NavMeshSurface>().BuildNavMesh();
    }

    IEnumerator SpawnRoomAsync(Vector2Int coord)
    {
        SpawnRoom(coord);
        yield return null; // wait one frame before next
    }

    void SpawnRoom(Vector2Int coord)
    {
        GameObject obj;

        // Spawn escape room at its forced location
        if (!escapeRoomSpawned && coord == escapeRoomPos)
        {
            obj = Instantiate(escapeRoomPrefab);
            escapeRoomSpawned = true;
            Debug.Log("Escape room spawned at " + coord);
        }
        else
        {
            if (roomPool.Count > 0)
            {
                obj = roomPool.Dequeue();
            }
            else
            {
                // Emergency expand pool
                var prefab = normalRoomPrefabs[rng.Next(normalRoomPrefabs.Length)];
                obj = Instantiate(prefab);
            }
        }

        obj.transform.position = new Vector3(coord.x * roomSize, 0, coord.y * roomSize);
        obj.SetActive(true);

        activeRooms[coord] = obj;
    }

    void DespawnRoom(Vector2Int coord)
    {
        if (activeRooms.TryGetValue(coord, out GameObject obj))
        {
            if (coord == escapeRoomPos)
            {
                // never despawn escape room once found
                return;
            }

            obj.SetActive(false);
            roomPool.Enqueue(obj);
        }
    }
}
