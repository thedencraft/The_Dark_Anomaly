using System;
using UnityEngine;

public class LightingFix : MonoBehaviour
{
    private bool stuck;

    private void OnCollisionEnter(Collision other)
    {
        stuck = true;
    }

    void Start()
    {
        if (stuck) Destroy(this.gameObject);
    }
}
