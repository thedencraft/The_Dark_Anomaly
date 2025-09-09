using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;
using Unity.AI.Navigation;

public class RoomGenerator : MonoBehaviour
{
    public GameObject[] roomPrefabs;
    public GameObject exitRoomPrefab;
    public GameObject borderWallPrefab;

    public int totalRooms = 100;
    public float roomSpacing = 10f;
    public int areaSize = 100;
    public Transform generationCenter;

    private Dictionary<Vector2Int, GameObject> placedRooms = new();
    private Queue<Vector2Int> frontier = new();

    [Header("Optimization")]
    public List<GameObject> chunks = new();
    public Transform player;
    public float viewDistance = 50f;

    void Start()
    {
        if (!player) player = GameObject.FindGameObjectWithTag("Player")?.transform;

        GenerateMap();
        PlaceBorderWalls();
    }

    private void FixedUpdate()
    {
        foreach (GameObject chunk in chunks) 
        {
            float dist = Vector3.Distance(player.position, chunk.transform.position);
            /*foreach (Transform child in chunk.transform)
            {
                child.gameObject.GetComponent<Renderer>().enabled = dist < viewDistance;
            }*/
            chunk.SetActive(dist < viewDistance);
        }
    }

    void GenerateMap()
    {
        Vector2Int start = Vector2Int.zero;
        frontier.Enqueue(start);
        placedRooms[start] = PlaceRoom(start, false);

        while (placedRooms.Count < totalRooms && frontier.Count > 0)
        {
            Vector2Int current = frontier.Dequeue();
            foreach (Vector2Int dir in GetShuffledDirections())
            {
                Vector2Int next = current + dir;

                if (placedRooms.ContainsKey(next)) continue;
                if (!IsWithinBounds(next)) continue;

                bool isLastRoom = placedRooms.Count >= totalRooms - 1;
                placedRooms[next] = PlaceRoom(next, isLastRoom);
                frontier.Enqueue(next);

                if (isLastRoom) return;
            }
        }
        GetComponent<NavMeshSurface>().BuildNavMesh();
    }

    GameObject PlaceRoom(Vector2Int gridPos, bool isExit)
    {
        Vector3 worldPos = new Vector3(gridPos.x * roomSpacing, 0f, gridPos.y * roomSpacing) + generationCenter.position;
        GameObject prefab = isExit ? exitRoomPrefab : roomPrefabs[Random.Range(0, roomPrefabs.Length)];
        GameObject room = Instantiate(prefab, worldPos, Quaternion.identity, generationCenter);
        chunks.Add(room);
        return room;
    }

    bool IsWithinBounds(Vector2Int pos)
    {
        int half = areaSize / 2;
        return pos.x >= -half && pos.x <= half && pos.y >= -half && pos.y <= half;
    }

    Vector2Int[] GetShuffledDirections()
    {
        Vector2Int[] dirs = new Vector2Int[]
        {
            Vector2Int.up,
            Vector2Int.down,
            Vector2Int.left,
            Vector2Int.right
        };
        for (int i = 0; i < dirs.Length; i++)
        {
            Vector2Int temp = dirs[i];
            int j = Random.Range(i, dirs.Length);
            dirs[i] = dirs[j];
            dirs[j] = temp;
        }
        return dirs;
    }
    void PlaceBorderWalls()
    {
        if (placedRooms.Count == 0) return;

        int minX = int.MaxValue, maxX = int.MinValue, minY = int.MaxValue, maxY = int.MinValue;
        foreach (var pos in placedRooms.Keys)
        {
            if (pos.x < minX) minX = pos.x;
            if (pos.x > maxX) maxX = pos.x;
            if (pos.y < minY) minY = pos.y;
            if (pos.y > maxY) maxY = pos.y;
        }

        for (int x = minX - 1; x <= maxX + 1; x++)
        {
            for (int y = minY - 1; y <= maxY + 1; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                if (placedRooms.ContainsKey(pos)) continue;
                
                if (x == minX - 1)
                {
                    Vector3 worldPos = new Vector3(pos.x * roomSpacing, 0f, pos.y * roomSpacing) + generationCenter.position;
                    Instantiate(borderWallPrefab, worldPos, Quaternion.Euler(0f, 90f, 0f), generationCenter);
                }
                if (x == maxX + 1)
                {
                    Vector3 worldPos = new Vector3(pos.x * roomSpacing, 0f, pos.y * roomSpacing) + generationCenter.position;
                    Instantiate(borderWallPrefab, worldPos, Quaternion.Euler(0f, -90f, 0f), generationCenter);
                }
                if (y == minY - 1)
                {
                    Vector3 worldPos = new Vector3(pos.x * roomSpacing, 0f, pos.y * roomSpacing) + generationCenter.position;
                    Instantiate(borderWallPrefab, worldPos, Quaternion.identity, generationCenter);
                }
                if (y == maxY + 1)
                {
                    Vector3 worldPos = new Vector3(pos.x * roomSpacing, 0f, pos.y * roomSpacing) + generationCenter.position;
                    Instantiate(borderWallPrefab, worldPos, Quaternion.Euler(0f, 180, 0f), generationCenter);
                }
            }
        }
    }
}
