using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraMouseFollow : MonoBehaviour
{
    public float sensitivity = 5f;
    public float maxRotation = 10f;
    public float delay = 4f;

    private Vector3 initialRotation;
    private bool isFollowingMouse = false;
    private bool isMoving = false;

    void Start()
    {
        initialRotation = transform.localEulerAngles;
        StartCoroutine(ActivateMouseFollowAfterDelay());
    }

    void Update()
    {
        if (!isMoving && isFollowingMouse)
        {
            float mouseX = (Input.mousePosition.x / Screen.width) * 2 - 1;
            float mouseY = (Input.mousePosition.y / Screen.height) * 2 - 1;

            mouseX = Mathf.Clamp(mouseX, -1f, 1f);
            mouseY = Mathf.Clamp(mouseY, -1f, 1f);

            float rotationX = -mouseY * maxRotation;
            float rotationY = mouseX * maxRotation;

            Vector3 targetRotation = new Vector3(
                initialRotation.x + rotationX,
                initialRotation.y + rotationY,
                initialRotation.z
            );

            transform.localRotation = Quaternion.Lerp(
                transform.localRotation,
                Quaternion.Euler(targetRotation),
                Time.deltaTime * sensitivity
            );
        }
    }

    private IEnumerator ActivateMouseFollowAfterDelay()
    {
        yield return new WaitForSeconds(delay);
        isFollowingMouse = true;
    }

    public void SetCameraFollowing(bool following)
    {
        GetComponent<CameraMouseFollow>().enabled = following;
    }

    public void SetCameraMoving(bool moving)
    {
        isMoving = moving;
    }
}
