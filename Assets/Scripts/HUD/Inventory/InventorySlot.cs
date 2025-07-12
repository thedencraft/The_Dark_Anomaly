using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlot : MonoBehaviour, IPointerClickHandler
{
    public InventoryItem myItem { get; set; }

    public void OnPointerClick(PointerEventData eventData)
    {
        if (eventData.button == PointerEventData.InputButton.Left)
        {
            if (InventoryManager.carriedItem == null)
            {
                // Equip actual item into hand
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


    public void SetItem(InventoryItem item)
    {
        InventoryManager.carriedItem = null;

        // Reset old slot
        item.activeSlot.myItem = null;

        // Set current slot
        myItem = item;
        myItem.activeSlot = this;
        myItem.transform.SetParent(transform);
        myItem.canvasGroup.blocksRaycasts = true;
    }
    
    
}