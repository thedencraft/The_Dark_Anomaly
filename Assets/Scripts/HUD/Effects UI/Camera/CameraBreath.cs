using UnityEngine;

public class CameraBreath : MonoBehaviour
{
    public float amplitude = 1.5f;   // угол наклона
    public float frequency = 1.2f;   // скорость дыхания

    private Quaternion startRot;

    void Start()
    {
        startRot = transform.localRotation;
    }

    void Update()
    {
        float tilt = Mathf.Sin(Time.time * frequency) * amplitude;
        transform.localRotation = startRot * Quaternion.Euler(tilt, 0f, 0f);
    }
}
