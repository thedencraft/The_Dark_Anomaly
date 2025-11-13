using System;
using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public class RandomRoomBg : MonoBehaviour
{
    [SerializeField] List<GameObject> rooms;

    private void Start()
    {
        Random rand = new Random();
        Instantiate(rooms[rand.Next(0, rooms.Count)], transform);
    }
}
