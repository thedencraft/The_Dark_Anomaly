using System;
using UnityEngine;
using UnityEngine.UI;

public class PlayerInfo : MonoBehaviour
{
    [Header("Stats")]
    public float health, stamina, hunger, thirst, sanity, _staminaMultiplier, _hungerMultiplier, _thirstMultiplier, _sanityMultiplier;
    public bool _moving;
    private float _noMovementTimer, _MovementTimer;
    
    [Header("HUD")]
    public Slider healthBar, staminaBar, hungerBar, thirstBar, sanityBar;

    public GameObject GameplayHUD, InventoryHUD;
    
    [Header("Keybinds")]
    public KeyCode _InventoryKey = KeyCode.Tab;

    private PlayerCamera _pc;

    private void Start()
    {
        _pc = Camera.main.GetComponent<PlayerCamera>();
    }

    private void Update()
    {
        if(Input.GetKeyDown(_InventoryKey)) SwapInventory();
    }

    private void FixedUpdate()
    {
        StaminaUpdate();
        if (stamina < 100 && !_moving) stamina += Time.deltaTime * _staminaMultiplier;
        if(hunger > 0) HungerUpdate();
        if(thirst > 0) ThirstUpdate(); 
        
        if(hunger <= 0) TakeDamage(Time.deltaTime * _hungerMultiplier*10);
        if(thirst <= 0) TakeDamage(Time.deltaTime * _thirstMultiplier*10);
        
        if(_noMovementTimer < 60 && !_moving) _noMovementTimer += Time.deltaTime;
        else if(_noMovementTimer >= 60) ReduceSanity(Time.deltaTime * _sanityMultiplier);
        else _noMovementTimer = 0;
        if(_MovementTimer < 60 && _moving) _MovementTimer += Time.deltaTime;
        else if(_MovementTimer >= 60) ReduceSanity(Time.deltaTime * _sanityMultiplier);
        else _MovementTimer = 0;
    }
    
    //Reducing
    public void TakeDamage(float damage)
    {
        health -= damage;
        HealthUpdate();
    }

    public void ReduceSanity(float reduction)
    {
        sanity -= reduction;
        SanityUpdate();
    }
    
    //Restoration
    public void Regenerate(float amount)
    {
        health += amount;
        HealthUpdate();
    }
    public void Eat(float amount)
    {
        hunger += amount;
        HungerUpdate();
    }
    public void Drink(float amount)
    {
        thirst += amount;
        ThirstUpdate();
    }
    public void RestoreSanity(float amount)
    {
        sanity += amount;
        SanityUpdate();
    }
    
    
    //UI Update
    public void HealthUpdate()
    {
        if (!GameplayHUD.active) return;
        healthBar.value = health;
    }
    public void StaminaUpdate()
    {
        if (!GameplayHUD.active) return;
        staminaBar.value = stamina;
        if(stamina >= 100) staminaBar.interactable = false;
        else staminaBar.interactable = true;
    }
    public void HungerUpdate()
    {
        if (!GameplayHUD.active)
        {
            hungerBar.value = hunger;
        }
        hunger -= Time.deltaTime * _hungerMultiplier;
    }
    public void ThirstUpdate()
    {
        if (GameplayHUD.active)
        {
            thirstBar.value = thirst;
        }
        thirst -= Time.deltaTime * _thirstMultiplier;
    }
    public void SanityUpdate()
    {
        if (!GameplayHUD.active) return;
        sanityBar.value = sanity;
    }

    public void SwapInventory()
    {
        if(InventoryHUD.active) InventoryHUD.SetActive(false);
        else InventoryHUD.SetActive(true);
        if(GameplayHUD.active) GameplayHUD.SetActive(false);
        else GameplayHUD.SetActive(true);
        _pc._active = !_pc._active;
        Cursor.visible = !Cursor.visible;
        if(Cursor.lockState == CursorLockMode.Locked) Cursor.lockState = CursorLockMode.None;
        else Cursor.lockState = CursorLockMode.Locked;
    }
}
