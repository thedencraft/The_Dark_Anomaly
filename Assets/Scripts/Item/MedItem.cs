using UnityEngine;

[CreateAssetMenu(fileName = "MedItem", menuName = "Scriptable Objects/Items/MedItem")]
public class MedItem : Item
{
    public float sanityAmount = 20f;
    public bool destroyAfterUse;

    public override bool Use(GameObject user)
    {
        Debug.Log($"Sanity Increased by {sanityAmount} Points");

        // Приклад — звернення до компоненту PlayerHealth
        PlayerInfo pi = user.GetComponent<PlayerInfo>();
        if (pi != null)
        {
            pi.RestoreSanity(sanityAmount);
            return destroyAfterUse;
        }
        else
        {
            return false;
        }
    }
}
