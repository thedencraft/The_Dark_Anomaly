using UnityEngine;
using System.Collections.Generic;
using System.Linq;

public class LevelGenerator : MonoBehaviour
{
    public GameObject[] roomPrefabs;
    public GameObject exitRoomPrefab;

    public int totalRooms = 10;
    public float roomSpacing = 10f;
    public Transform generationArea;

    private HashSet<Vector2Int> visitedPositions = new HashSet<Vector2Int>();
    private int roomsPlaced = 0;
    private bool exitPlaced = false;

    void Start()
    {
        GenerateFrom(Vector2Int.zero);
    }

    void GenerateFrom(Vector2Int position)
    {
        if (roomsPlaced >= totalRooms || visitedPositions.Contains(position))
            return;

        visitedPositions.Add(position);
        Vector3 spawnPos = new Vector3(position.x * roomSpacing, 0, position.y * roomSpacing) + generationArea.position;

        GameObject roomToSpawn;

        if (!exitPlaced && roomsPlaced >= totalRooms - 1)
        {
            roomToSpawn = exitRoomPrefab;
            exitPlaced = true;
        }
        else
        {
            roomToSpawn = roomPrefabs[Random.Range(0, roomPrefabs.Length)];
        }

        GameObject room = Instantiate(roomToSpawn, spawnPos, Quaternion.identity, generationArea);
        room.transform.localScale = Vector3.one;
        roomsPlaced++;

        Vector2Int[] directions = new Vector2Int[]
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };
        System.Random rnd = new System.Random();
        directions = directions.OrderBy(x => rnd.Next()).ToArray();

        foreach (var dir in directions)
        {
            GenerateFrom(position + dir);
        }
    }
}
