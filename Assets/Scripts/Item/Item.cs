using UnityEngine;

//[CreateAssetMenu(menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite sprite;

    [Header("If the item can be equipped")]
    public GameObject equipmentPrefab;

    // Use effect (can be extended later)
    public virtual bool Use(GameObject user)
    {
        Debug.Log($"Used {name}!");
        return false;
    }
}