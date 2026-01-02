using UnityEngine;
using System.Collections.Generic;

public class Inventory : MonoBehaviour
{
    // ÷ей скрипт треба додати до гравц€

    public List<PlayerInventorySlot> slots = new List<PlayerInventorySlot>();

    // ƒл€ прикладу - заповненн€ ≥нвентар€ вручну
    void Start()
    {
        slots.Add(new PlayerInventorySlot("Almond Water", 3, 0));
        slots.Add(new PlayerInventorySlot("Flashlight", 1, 1));
    }
}