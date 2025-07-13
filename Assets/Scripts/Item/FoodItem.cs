using UnityEngine;

[CreateAssetMenu(fileName = "FoodItem", menuName = "Scriptable Objects/Items/FoodItem")]
public class FoodItem : Item
{
    public float foodAmount = 20f;
    public bool destroyAfterUse;

    public override bool Use(GameObject user)
    {
        Debug.Log($"Ate {foodAmount} Points");

        // Приклад — звернення до компоненту PlayerHealth
        PlayerInfo pi = user.GetComponent<PlayerInfo>();
        
        if (pi != null)
        {
            if (pi.hunger < 100)
            {
                pi.Eat(foodAmount);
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
