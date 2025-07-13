using System;
using UnityEngine;
using UnityEngine.UIElements;

public class Flashlight : MonoBehaviour
{
    [SerializeField] GameObject modelLight;
    [SerializeField] GameObject playerLight;
    private bool activated;

    private void FixedUpdate()
    {
        if (GetComponent<Rigidbody>().isKinematic == false)
        {
            modelLight.SetActive(true);
            playerLight.SetActive(false);
        }
        else
        {
            modelLight.SetActive(false);
            if(activated) playerLight.SetActive(true);
            else playerLight.SetActive(false);
        }
    }

    private void Update()
    {
        if(Input.GetMouseButtonDown(0)) activated = !activated;
    }
}
