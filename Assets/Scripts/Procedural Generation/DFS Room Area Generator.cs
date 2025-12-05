using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class DFSRoomAreaGenerator : MonoBehaviour
{
    public GameObject[] roomPrefabs;
    public GameObject exitRoomPrefab;
    public GameObject borderWallPrefab;

    public int totalRooms = 100;
    public float roomSpacing = 10f;
    public int areaSize = 100;
    public int maxDepth = 12;
    public Transform generationCenter;
    public int seed;

    private HashSet<Vector2Int> visitedPositions = new HashSet<Vector2Int>();
    private int roomsPlaced = 0;
    private bool exitPlaced = false;

    void Start()
    {
        GenerateFrom(Vector2Int.zero, 0);
        PlaceBorderWalls();
    }

    void GenerateFrom(Vector2Int position, int depth)
    {
        if (roomsPlaced >= totalRooms || visitedPositions.Contains(position))
            return;

        int halfArea = areaSize / 2;
        if (position.x < -halfArea || position.x > halfArea || position.y < -halfArea || position.y > halfArea)
            return;

        if (depth > maxDepth) return;

        visitedPositions.Add(position);
        Vector3 spawnPos = new Vector3(position.x * roomSpacing, 0, position.y * roomSpacing) + generationCenter.position;

        GameObject roomToSpawn = (!exitPlaced && roomsPlaced >= totalRooms - 1)
            ? exitRoomPrefab
            : roomPrefabs[Random.Range(0, roomPrefabs.Length)];

        GameObject room = Instantiate(roomToSpawn, spawnPos, Quaternion.identity, generationCenter);
        room.transform.localScale = Vector3.one;

        roomsPlaced++;

        Vector2Int[] directions = new Vector2Int[]
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };
        directions = directions.OrderBy(d => Random.Range(0f, 1f)).ToArray();

        foreach (var dir in directions)
        {
            GenerateFrom(position + dir, depth + 1);
        }
    }

    void PlaceBorderWalls()
    {
        if (visitedPositions.Count == 0) return;

        int minX = visitedPositions.Min(p => p.x) - 1;
        int maxX = visitedPositions.Max(p => p.x) + 1;
        int minY = visitedPositions.Min(p => p.y) - 1;
        int maxY = visitedPositions.Max(p => p.y) + 1;

        for (int x = minX; x <= maxX; x++)
        {
            for (int y = minY; y <= maxY; y++)
            {
                Vector2Int pos = new Vector2Int(x, y);
                bool isBorder =
                    x == minX || x == maxX ||
                    y == minY || y == maxY;

                if (isBorder && !visitedPositions.Contains(pos))
                {
                    Vector3 spawnPos = new Vector3(pos.x * roomSpacing, 0, pos.y * roomSpacing) + generationCenter.position;
                    Instantiate(borderWallPrefab, spawnPos, Quaternion.identity, generationCenter);
                }
            }
        }
    }
}
