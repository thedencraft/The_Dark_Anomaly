using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Scriptable Objects/Item")]
public class Item : ScriptableObject
{
    public Sprite sprite;
    public string name;
    public string description;
    
    [Header("If item can used for restoring Player stats")]
    public bool food;
    public bool drink;
    public bool medicine;

    public float amount;
    
}
