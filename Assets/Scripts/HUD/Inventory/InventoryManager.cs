using System;
using UnityEngine;
using UnityEngine.UI;
using Random = UnityEngine.Random;

public class InventoryManager : MonoBehaviour
{
    public static InventoryManager Singleton;
    public static InventoryItem carriedItem;

    [SerializeField] private InventorySlot[] inventorySlots;
    
    [SerializeField] private Transform draggablesTransform;
    [SerializeField] InventoryItem itemPrefab;

    [Header("Item List")] 
    [SerializeField] private Item[] items;
    
    [Header("Debug")]
    [SerializeField] Button giveItemButton;

    private void Awake()
    {
        Singleton = this;
        giveItemButton.onClick.AddListener(delegate { SpawnInventoryItem(); });
    }

    public void SpawnInventoryItem(Item item = null)
    {
        Item _item = item;
        if (_item == null)
        {
            int random = Random.Range(0, items.Length);
            _item = items[random];
        }

        for (int i = 0; i < items.Length; i++)
        {
            if (inventorySlots[i].myItem == null)
            {
                Instantiate(itemPrefab, inventorySlots[i].transform).Initialize(_item,inventorySlots[i]);
                break;
            }
        }
    }


    private void Update()
    {
        if(carriedItem == null) return;
        
        carriedItem.transform.position = Input.mousePosition;
    }

    public void SetCarriedItem(InventoryItem item)
    {
        if (carriedItem != null)
        {
            item.activeSlot.SetItem(carriedItem);
        }
        
        carriedItem = item;
        carriedItem.canvasGroup.blocksRaycasts = false;
        item.transform.SetParent(draggablesTransform);
    }
}
