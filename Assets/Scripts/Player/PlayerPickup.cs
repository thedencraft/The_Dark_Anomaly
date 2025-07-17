using UnityEngine;

public class PlayerPickup : MonoBehaviour
{
    public float pickupRange = 3f;

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.E))
        {
            TryPickup();
        }
    }

    void TryPickup()
    {
        Ray ray = new Ray(Camera.main.transform.position, Camera.main.transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, pickupRange))
        {
            WorldItem worldItem = hit.collider.GetComponent<WorldItem>();
            if (worldItem != null)
            {
                // Add the item to inventory
                bool added = InventoryManager.Singleton.TryAddItem(worldItem.itemData);
                if (added)
                {
                    Destroy(worldItem.gameObject);
                }
                else
                {
                    Debug.Log("Inventory full or unable to add item");
                }
            }
        }
    }
}