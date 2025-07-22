using UnityEngine;

public class PlayerItemHolder : MonoBehaviour
{
    public static PlayerItemHolder Singleton;

    public Transform handTransform;
    public Item equippedItemData; // Use the ScriptableObject directly
    public GameObject visualInstance;

    [Header("Throwing")]
    public float maxChargeTime = 2f;
    public float maxThrowForce = 15f;

    private bool isChargingThrow = false;
    private float currentCharge = 0f;
    
    private InventorySlot equippedFromSlot;

    void Awake()
    {
        Singleton = this;
    }

    void Start()
    {
        handTransform = Camera.main.transform.GetChild(1).transform;
    }

    void Update()
    {
        if (equippedItemData == null) return;

        if (Input.GetMouseButtonDown(0))
        {
            UseEquippedItem();
        }

        if (Input.GetMouseButtonDown(1))
        {
            isChargingThrow = true;
            currentCharge = 0f;
        }

        if (isChargingThrow && Input.GetMouseButton(1))
        {
            currentCharge += Time.deltaTime;
            currentCharge = Mathf.Clamp(currentCharge, 0f, maxChargeTime);
        }

        if (isChargingThrow && Input.GetMouseButtonUp(1))
        {
            float throwForce = (currentCharge / maxChargeTime) * maxThrowForce;
            ThrowEquippedItem(throwForce);
            isChargingThrow = false;
        }
    }
    
    public void Equip(Item item, InventorySlot sourceSlot)
    {
        equippedItemData = item;
        equippedFromSlot = sourceSlot;
        //equippedFromSlot.SetHighlight(true);
        if (visualInstance != null) Destroy(visualInstance);

        if (item.equipmentPrefab != null)
        {
            visualInstance = Instantiate(item.equipmentPrefab, handTransform);
            visualInstance.GetComponent<Rigidbody>().isKinematic = true;
            visualInstance.GetComponent<Collider>().isTrigger = true;
            visualInstance.transform.localPosition = Vector3.zero;
            visualInstance.transform.localRotation = Quaternion.identity;
        }
    }

    private void UseEquippedItem()
    {
        if (equippedItemData == null) return;

        bool shouldRemove = equippedItemData.Use(gameObject);

        if (shouldRemove) DeleteFromSlot();
    }

    void DeleteFromSlot()
    {
        // Fully delete from inventory UI too
        if (equippedFromSlot != null)
        {
            //equippedFromSlot.SetHighlight(false);
            if (equippedFromSlot.myItem != null)
            {
                Destroy(equippedFromSlot.myItem.gameObject); // This line actually removes it from the inventory UI
                equippedFromSlot.myItem = null;
            }
        }

        // Clear hand visuals and data
        Destroy(visualInstance);
        visualInstance = null;
        equippedItemData = null;
        equippedFromSlot = null;
    }

    private void ThrowEquippedItem(float force)
    {
        if (equippedItemData == null || equippedItemData.equipmentPrefab == null)
        {
            Debug.LogWarning("Nothing to throw.");
            return;
        }

        GameObject thrown = Instantiate(equippedItemData.equipmentPrefab, handTransform.position, Quaternion.identity);
        thrown.transform.rotation = handTransform.rotation;
        Rigidbody rb = thrown.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.AddForce(Camera.main.transform.forward * force, ForceMode.Impulse);
        }
        DeleteFromSlot();
    }
}

