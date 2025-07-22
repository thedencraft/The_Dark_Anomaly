using UnityEngine;

public class HotbarSelector : MonoBehaviour
{
    [SerializeField] InventorySlot[] hotbarSlots;
    private int selectedIndex = 0;
    [SerializeField] PlayerInfo playerInfo;
    [SerializeField] float transparancy;
    [SerializeField] float transitionSpeed;
    [SerializeField] float hideSpeed = 5;
    private float hideTimer;

    void Start()
    {
        SelectHotbarSlot(0);
    }

    void Update()
    {
        // Number key selection
        for (int i = 0; i < hotbarSlots.Length; i++)
        {
            if (Input.GetKeyDown((KeyCode)((int)KeyCode.Alpha1 + i)))
            {
                SelectHotbarSlot(i);
                hideTimer = 0;
            }
        }

        CanvasGroup hotbarGroup = hotbarSlots[0].transform.parent.GetComponent<CanvasGroup>();

        if (!playerInfo.inInventory)
        {
            hideTimer += Time.deltaTime;

            if (hideTimer < hideSpeed)
            {
                // While timer is running, keep hotbar fully visible
                hotbarGroup.alpha = transparancy;
            }
            else
            {
                // Gradually fade out
                hotbarGroup.alpha = Mathf.MoveTowards(hotbarGroup.alpha, 0f, Time.deltaTime * transitionSpeed);
            }
        }
        else
        {
            // Optional: reset timer and make sure hotbar is visible when inventory is open
            hideTimer = 0f;
            hotbarGroup.alpha = 1f;
        }
    }


    void SelectHotbarSlot(int index)
    {
        selectedIndex = index;

        InventorySlot slot = hotbarSlots[selectedIndex];
        if (slot.myItem != null)
        {
            PlayerItemHolder.Singleton.Equip(slot.myItem.myItem, slot);
        }

        // Optional: add visual highlight on selected slot
    }
}