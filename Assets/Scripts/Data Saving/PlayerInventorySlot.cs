[System.Serializable]
public class PlayerInventorySlot
{
    public string itemName;
    public int quantity;
    public int index;

    public PlayerInventorySlot(string name, int qty, int idx)
    {
        itemName = name;
        quantity = qty;
        index = idx;
    }
}