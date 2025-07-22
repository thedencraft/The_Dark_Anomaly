using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public InventoryItem myItem { get; set; }
    private bool big;

    // Set slot with an existing UI item (used for drag/drop or swapping)
    public void SetItem(InventoryItem item)
    {
        InventoryManager.carriedItem = null;

        // Clear old slot reference
        if (item.activeSlot != null)
            item.activeSlot.myItem = null;

        // Assign this slot to the new item
        myItem = item;
        myItem.activeSlot = this;
        myItem.transform.SetParent(transform);
        myItem.canvasGroup.blocksRaycasts = true;
    }

    // Set slot by creating a new UI item from Item data (used when picking up items)
    public void SetItem(Item item)
    {
        // If slot already has an item, destroy it
        if (myItem != null)
            Destroy(myItem.gameObject);
        if (item == null)
        {
            Debug.LogError("Trying to SetItem with a null item!");
            return;
        }

        // Instantiate new InventoryItem UI prefab
        InventoryItem newInventoryItem = Instantiate(InventoryManager.Singleton.ItemPrefab, transform);
        newInventoryItem.Initialize(item, this);

        myItem = newInventoryItem;
    }
    /*public void SetHighlight(bool highlight)
    {
        if (highlight && !big)
        {
            transform.localScale = transform.localScale * 1.1f; // 20% bigger
            big = true;
        }
        else if (big) transform.localScale = transform.localScale;
        else transform.localScale = Vector3.one;
    }*/

    // Handle mouse clicks on the slot (e.g. equip item)
    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (InventoryManager.carriedItem == null)
            {
                if (myItem != null)
                {
                    PlayerItemHolder.Singleton.Equip(myItem.myItem, this);
                }
            }
            else
            {
                SetItem(InventoryManager.carriedItem);
            }
        }
    }
}