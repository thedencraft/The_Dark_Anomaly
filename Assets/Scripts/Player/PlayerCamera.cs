using Unity.Cinemachine;
using UnityEngine;

public class PlayerCamera : MonoBehaviour
{
    public float _sensX, _sensY;
    public Transform _orientation;
    public bool _active = true;
    float _xRotation, _yRotation;
    Quaternion lastRotation;
    void Start()
    {
        _orientation = GameObject.FindGameObjectWithTag("Player").transform.GetChild(1).transform;
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void FixedUpdate()
    {
        if (_active)
        {
            float mouseX = Input.GetAxis("Mouse X") * Time.deltaTime * _sensX;
            float mouseY = Input.GetAxis("Mouse Y") * Time.deltaTime * _sensY;

            _yRotation += mouseX;
            _xRotation += mouseY;
            _xRotation = Mathf.Clamp(_xRotation, -90f, 90f);

            lastRotation = Quaternion.Euler(_xRotation, _yRotation, 0f);

            transform.rotation = lastRotation;
            _orientation.rotation = Quaternion.Euler(0f, _yRotation, 0f);
        }
        else
        {
            transform.rotation = lastRotation; // Keep it steady
        }
    }
}
