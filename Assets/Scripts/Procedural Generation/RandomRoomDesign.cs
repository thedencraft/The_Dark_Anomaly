using System.Collections.Generic;
using UnityEngine;
using Random = System.Random;

public class RandomRoomDesign : MonoBehaviour
{
    private List<GameObject> _objects = new List<GameObject>();

    private void Start()
    {
        Random random = new Random();
        foreach (Transform child in transform)
        {
            _objects.Add(child.gameObject);
        }
        int count = random.Next(0, _objects.Count/2);
        for (int i = 0; i < count; i++)
        {
            int rnd = random.Next(0, _objects.Count);
            Destroy(_objects[rnd]);
        }
    }
}
