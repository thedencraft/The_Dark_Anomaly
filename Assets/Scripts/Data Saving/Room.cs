using UnityEngine;

public class Room : MonoBehaviour
{
    // Всі кімнати мають мати цей скрипт

    public string roomID;

    private void Awake()
    {
        if (string.IsNullOrEmpty(roomID))
        {
            roomID = System.Guid.NewGuid().ToString();
        }
    }
}