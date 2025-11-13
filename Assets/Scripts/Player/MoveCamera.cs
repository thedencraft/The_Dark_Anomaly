using UnityEngine;

public class MoveCamera : MonoBehaviour
{
    public Transform _cameraPosition;
    void Update()
    {
        if (_cameraPosition != null)
        {
            if(transform.position != _cameraPosition.position || transform.parent != _cameraPosition)
            {
                transform.position = _cameraPosition.position;
                transform.parent = _cameraPosition;
            }
        }
    }
}
