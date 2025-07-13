using UnityEngine;

[CreateAssetMenu(fileName = "DrinkItem", menuName = "Scriptable Objects/Items/DrinkItem")]
public class DrinkItem : Item
{
    public float drinkAmount = 20f;
    public bool destroyAfterUse;

    public override bool Use(GameObject user)
    {
        Debug.Log($"Drank {drinkAmount} Points");

        // Приклад — звернення до компоненту PlayerHealth
        PlayerInfo pi = user.GetComponent<PlayerInfo>();
        if (pi != null)
        {
            if (pi.thirst < 100)
            {
                pi.Drink(drinkAmount);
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
