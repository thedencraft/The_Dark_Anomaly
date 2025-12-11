using UnityEngine;

public class LightmapLoader : MonoBehaviour
{
    void Awake()
    {
        var maps = Resources.LoadAll<Texture2D>("Lightmaps");
        if (maps.Length > 0)
        {
            LightmapData[] data = new LightmapData[maps.Length];
            for (int i = 0; i < maps.Length; i++)
                data[i] = new LightmapData { lightmapColor = maps[i] };

            LightmapSettings.lightmaps = data;
            Debug.Log($"Loaded {maps.Length} lightmaps from Resources!");
        }
        else
        {
            Debug.LogWarning("No lightmaps found in Resources/Lightmaps");
        }
    }
}