using UnityEngine;

public class HotbarSelector : MonoBehaviour
{
    public InventorySlot[] hotbarSlots; // assign in inspector
    private int selectedIndex = 0;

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
            }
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