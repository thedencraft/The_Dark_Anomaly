using UnityEngine;

[CreateAssetMenu(menuName = "Scriptable Objects/Items/Heal")]
public class HealItem : Item
{
    public float healAmount = 20f;
    public bool destroyAfterUse;

    public override bool Use(GameObject user)
    {
        Debug.Log($"Healing {healAmount} Points");

        // Приклад — звернення до компоненту PlayerHealth
        PlayerInfo pi = user.GetComponent<PlayerInfo>();
        if (pi != null)
        {
            if (pi.health < 100)
            {
                pi.Regenerate(healAmount);
                return destroyAfterUse;
            }
            else return false;
        }
        else
        {
            return false;
        }
    }
}
