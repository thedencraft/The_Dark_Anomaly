using System.IO;
using UnityEngine;

public class SaveManager : MonoBehaviour
{
    private string savePath => Path.Combine(Application.persistentDataPath, "save.json");

    public void SaveGame(GameData data)
    {
        string json = JsonUtility.ToJson(data, true);
        File.WriteAllText(savePath, json);
        Debug.Log("Гра збережена у " + savePath);
    }

    public GameData LoadGame(GameObject player)
    {
        if (!File.Exists(savePath))
        {
            Debug.LogWarning("Файл збереження не знайдено");
            return null;
        }

        string json = File.ReadAllText(savePath);
        GameData data = JsonUtility.FromJson<GameData>(json);
        Debug.Log("Гру завантажено");

        player.transform.position = data.playerPosition.ToVector3();
        player.transform.rotation = data.playerRotation.ToQuaternion();

        return data;
    }
}