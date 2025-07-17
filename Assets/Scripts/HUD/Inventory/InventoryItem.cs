using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public class InventoryItem : MonoBehaviour, IPointerClickHandler
{
    Image itemIcon;
    public CanvasGroup canvasGroup { get; private set; }

    public Item myItem { get; set; }
    public InventorySlot activeSlot { get; set; }

    void Awake()
    {
        canvasGroup = GetComponent<CanvasGroup>();
    }

    private void FixedUpdate()
    {
        if(transform.parent != null)transform.position = transform.parent.position;
    }

    public void Initialize(Item item, InventorySlot parent)
    {
        if (item == null)
        {
            Debug.LogError("InventoryItem.Initialize received null Item!");
            return;
        }
        itemIcon = GetComponent<Image>();
        activeSlot = parent;
        activeSlot.myItem = this;
        myItem = item;
        if (itemIcon != null) itemIcon.sprite = item.sprite;
    }

    public void OnPointerClick(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Left)
        {
            InventoryManager.Singleton.SetCarriedItem(this);
        }
    }
}