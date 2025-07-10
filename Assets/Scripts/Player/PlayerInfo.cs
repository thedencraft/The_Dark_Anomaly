using UnityEngine;

public class PlayerInfo : MonoBehaviour
{
    public float health, stamina, hunger, thirst, sanity, _staminaMultiplier, _hungerMultiplier, _thirstMultiplier, _sanityMultiplier;
    public bool _moving;
    private float _noMovementTimer, _MovementTimer;
    

    private void FixedUpdate()
    {
        if(stamina < 100 && !_moving) stamina += Time.deltaTime * _staminaMultiplier;
        if(hunger > 0) hunger -= Time.deltaTime * _hungerMultiplier;
        if(thirst > 0) thirst -= Time.deltaTime * _thirstMultiplier;
        
        if(hunger <= 0) health -= Time.deltaTime * _hungerMultiplier*10;
        if(thirst <= 0) health -= Time.deltaTime * _thirstMultiplier*10;
        
        if(_noMovementTimer < 60 && !_moving) _noMovementTimer += Time.deltaTime;
        else if(_noMovementTimer >= 60) sanity -= Time.deltaTime * _sanityMultiplier;
        else _noMovementTimer = 0;
        if(_MovementTimer < 60 && _moving) _MovementTimer += Time.deltaTime;
        else if(_MovementTimer >= 60) sanity -= Time.deltaTime * _sanityMultiplier;
        else _MovementTimer = 0;
    }

    public void Eat(float amount)
    {
        hunger += amount;
    }

    public void Drink(float amount)
    {
        thirst += amount;
    }

    public void RestoreSanity(float amount)
    {
        sanity += amount;
    }
}
