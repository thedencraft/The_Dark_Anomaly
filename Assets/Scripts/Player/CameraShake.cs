using System;
using System.Collections;
using UnityEngine;
using Random = UnityEngine.Random;

public class CameraShake : MonoBehaviour
{
    public float magnitude = 0.05f;
    public float speed = 25f;
    bool isShaking = false;

    public void StartShake()
    {
        if (!isShaking)
        {
            isShaking = true;
            StartCoroutine(ShakeLoop());
        }
    }

    public void StopShake()
    {
        isShaking = false;
        StopAllCoroutines();
        transform.localPosition = new Vector3(0, 0, 0);
    }

    IEnumerator ShakeLoop()
    {
        while (isShaking)
        {
            float x = Mathf.PerlinNoise(Time.time * speed, 0f) * 2f - 1f;
            float y = Mathf.PerlinNoise(0f, Time.time * speed) * 2f - 1f;

            transform.localPosition = new Vector3(x, y, 0) * magnitude;

            yield return null;
        }
    }
}

