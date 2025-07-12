using UnityEngine;

[CreateAssetMenu(fileName = "LightItem", menuName = "Scriptable Objects/Items/LightItem")]
public class LightItem : Item
{
    public override bool Use(GameObject user)
    {
        return false;
    }
}
