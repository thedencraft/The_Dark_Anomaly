using System;
using UnityEngine;

public class StuckFix : MonoBehaviour
{
    private bool stuck;
    private void OnCollisionEnter(Collision other)
    {
        if(other.gameObject.tag == "Player") stuck = true;
    }
    void Start()
    {
        if(stuck) Destroy(this.gameObject);
    }
}
