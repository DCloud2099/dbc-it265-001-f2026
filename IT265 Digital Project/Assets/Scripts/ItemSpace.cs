
using UnityEngine;
using System.Collections;

public class ItemSpace : SpecialSpace
{
    [Header("Item Settings")]
    public bool randomItem = false;

    public ItemType grantedItem = ItemType.Coin;

    [Header("UI Reference")]
    public ItemReplacementUI replacementUI;

    public override IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves)
    {
        // Retrieve the player's inventory component.
        PlayerInventory inventory =
            player.GetComponent<PlayerInventory>();

        if (inventory == null)
        {
            Debug.LogWarning(
                "Player does not have an inventory!"
            );

            yield break;
        }

        ItemType newItem = GetGrantedItem();

        if (newItem == ItemType.None)
        {
            Debug.LogWarning(
                "Item space has no valid item assigned."
            );

            yield break;
        }

        Debug.Log(player.gameObject.name +
                  " encountered an item space!");

        // Automatically collect the item if space exists.
        if (inventory.TryAddItem(newItem))
        {
            yield break;
        }

        // Inventory is full.
        if (replacementUI == null)
        {
            Debug.LogWarning(
                "Item Replacement UI has not been assigned."
            );

            yield break;
        }

        Debug.Log(player.gameObject.name +
                  "'s inventory is full!");

        // Display the replacement prompt.
        replacementUI.ShowPrompt(
            inventory,
            newItem,
            remainingMoves
        );

        // Pause until the player makes a decision.
        yield return new WaitUntil(
            () => replacementUI.DecisionMade
        );

        // Replace the selected item.
        if (replacementUI.SelectedSlot >= 0)
        {
            inventory.ReplaceItem(
                replacementUI.SelectedSlot,
                newItem
            );
        }
        else
        {
            Debug.Log(player.gameObject.name +
                      " declined the " +
                      PlayerInventory.GetItemName(newItem) +
                      ".");
        }

        Debug.Log(player.gameObject.name +
                  " has " + remainingMoves +
                  " moves remaining.");
    }

    ItemType GetGrantedItem()
    {
        if (!randomItem)
        {
            return grantedItem;
        }

        // Randomly select one of the three items.
        int roll = Random.Range(1, 4);

        switch (roll)
        {
            case 1:
                return ItemType.Coin;

            case 2:
                return ItemType.FalseArtifact;

            default:
                return ItemType.Lasso;
        }
    }
}
