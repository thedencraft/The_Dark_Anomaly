using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public InventoryItem myItem;

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (InventoryManager.carriedItem == null) return;
            SetItem(InventoryManager.carriedItem);
        }
    }

    public void SetItem(InventoryItem item)
    {
        InventoryManager.carriedItem = null;
        
        //Reset old slot
        item.activeSlot.myItem = null;
        
        //Set current slot
        myItem = item;
        myItem.activeSlot = this;
        myItem.transform.SetParent(transform);
    }
}
