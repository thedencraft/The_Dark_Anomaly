using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    [SerializeField] Transform _cameraPosition;
    void Start()
    {
        _cameraPosition = GameObject.FindGameObjectWithTag("Player").transform.GetChild(2).transform;
        transform.position = _cameraPosition.position;
        transform.parent = _cameraPosition;
    }
}
