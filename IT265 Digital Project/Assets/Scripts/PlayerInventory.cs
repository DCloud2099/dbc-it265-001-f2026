
using UnityEngine;

public class PlayerInventory : MonoBehaviour
{
    public const int Capacity = 2;

    private ItemType[] items = new ItemType[Capacity];

    // Check whether both inventory slots are occupied.
    public bool IsFull
    {
        get
        {
            return GetEmptySlot() == -1;
        }
    }

    // Find the first empty inventory slot.
    public int GetEmptySlot()
    {
        for (int i = 0; i < items.Length; i++)
        {
            if (items[i] == ItemType.None)
            {
                return i;
            }
        }

        return -1;
    }

    // Retrieve the item in a specific slot.
    public ItemType GetItem(int slot)
    {
        if (slot < 0 || slot >= Capacity)
        {
            return ItemType.None;
        }

        return items[slot];
    }

    // Attempt to add an item to an empty slot.
    public bool TryAddItem(ItemType item)
    {
        if (item == ItemType.None)
        {
            return false;
        }

        int emptySlot = GetEmptySlot();

        if (emptySlot == -1)
        {
            return false;
        }

        items[emptySlot] = item;

        Debug.Log(gameObject.name + " received a " +
                  GetItemName(item) + "!");

        return true;
    }

    // Replace an existing item.
    public void ReplaceItem(int slot, ItemType newItem)
    {
        if (slot < 0 || slot >= Capacity ||
            newItem == ItemType.None)
        {
            return;
        }

        ItemType oldItem = items[slot];

        items[slot] = newItem;

        Debug.Log(gameObject.name + " replaced " +
                  GetItemName(oldItem) + " with " +
                  GetItemName(newItem) + "!");
    }

    // Remove an item from a specific slot.
    public void RemoveItem(int slot)
    {
        if (slot < 0 || slot >= Capacity)
        {
            return;
        }

        items[slot] = ItemType.None;
    }

    // Return a readable name for the UI.
    public static string GetItemName(ItemType item)
    {
        switch (item)
        {
            case ItemType.Coin:
                return "Coin";

            case ItemType.FalseArtifact:
                return "False Artifact";

            case ItemType.Lasso:
                return "Lasso";

            default:
                return "Empty";
        }
    }
}
