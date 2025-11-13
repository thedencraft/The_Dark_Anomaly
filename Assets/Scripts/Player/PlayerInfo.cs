using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.HighDefinition;
using UnityEngine.UI;

public class PlayerInfo : MonoBehaviour
{
    
    
    [Header("Stats")]
    public float health, stamina, hunger, thirst, sanity, _staminaMultiplier, _hungerMultiplier, _thirstMultiplier, _sanityMultiplier;
    public bool _moving;
    public bool _running;
    private float _noMovementTimer, _MovementTimer;
    
    [Header("HUD")]
    public Slider hungerBar, thirstBar; 
    public GameObject[] InventoryHUD;
    public CanvasGroup HotbarHUD;
    public bool inInventory;
    
    
    [Header("Keybinds")]
    public KeyCode _InventoryKey = KeyCode.Tab;

    [Header("Effects")]
    private PlayerCamera _pc;
    [SerializeField] Volume volume;
    public Vignette vignette;
    public ColorAdjustments colorAdjustments;
    public MotionBlur motionBlur;

    private void Start()
    {
        volume = GameObject.FindGameObjectWithTag("Volume").GetComponent<Volume>();
        _pc = Camera.main.GetComponent<PlayerCamera>();
        if (volume.profile.TryGet(out vignette))
        {
            vignette.active = true; // Make sure it's enabled
        }
        if (volume.profile.TryGet(out colorAdjustments))
        {
            colorAdjustments.active = true; // Make sure it's enabled
        }
        if (volume.profile.TryGet(out motionBlur))
        {
            motionBlur.active = true; // Make sure it's enabled
        }
    }

    private void Update()
    {
        if(Input.GetKeyDown(_InventoryKey)) SwapInventory();
    }

    private void FixedUpdate()
    {
        if(health > 100) health = 100;
        if (hunger > 100) hunger = 100;
        if(thirst > 100) thirst = 100;
        if(sanity > 100) sanity = 100;
        
        StaminaUpdate();
        if (stamina < 100 && !_moving) stamina += Time.deltaTime * _staminaMultiplier * 2f;
        if(_moving && stamina < 100 && !_running) stamina += Time.deltaTime * _staminaMultiplier;
        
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
        vignette.color.value = new Color((100f - health) / 100f, 0f, 0f);
    }
    public void StaminaUpdate()
    {
        vignette.intensity.value = Mathf.Lerp(0.5f, 0.3f, stamina / 100f);
    }
    public void HungerUpdate()
    {
        hungerBar.value = hunger;
        hunger -= Time.deltaTime * _hungerMultiplier;
    }
    public void ThirstUpdate()
    {
        thirstBar.value = thirst;
        thirst -= Time.deltaTime * _thirstMultiplier;
    }
    public void SanityUpdate()
    {
        colorAdjustments.saturation.value = -100f + sanity - 5;
        motionBlur.intensity.value = 0.5f + sanity/5;
    }

    public void SwapInventory()
    {
        if (inInventory == false)
        {
            HotbarHUD.alpha = 1;
            HotbarHUD.blocksRaycasts = true;
            foreach (GameObject hud in InventoryHUD)
            {
                hud.SetActive(true);
            }
            inInventory = true;
        }
        else
        {
            HotbarHUD.alpha = 0.5f;
            HotbarHUD.blocksRaycasts = false;
            foreach (GameObject hud in InventoryHUD)
            {
                hud.SetActive(false);
            }
            inInventory = false;
        }
        _pc._active = !_pc._active;
        Cursor.visible = !Cursor.visible;
        if(Cursor.lockState == CursorLockMode.Locked) Cursor.lockState = CursorLockMode.None;
        else Cursor.lockState = CursorLockMode.Locked;
        GetComponent<PlayerItemHolder>().enabled = !GetComponent<PlayerItemHolder>().enabled;
    }
}
