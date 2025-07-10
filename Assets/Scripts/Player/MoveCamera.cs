using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    [SerializeField] Transform _cameraPosition;
    void Start()
    {
        transform.position = _cameraPosition.position;
        transform.parent = _cameraPosition;
    }
}
