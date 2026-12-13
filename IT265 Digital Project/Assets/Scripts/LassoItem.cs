
using UnityEngine;

public static class LassoItem
{
    public static bool CanUse(
        PlayerInventory inventory,
        int slot,
        GameManager gameManager)
    {
        if (inventory == null ||
            gameManager == null ||
            gameManager.artifactManager == null)
        {
            return false;
        }

        // Ensure the selected item is a Lasso.
        if (inventory.GetItem(slot) != ItemType.Lasso)
        {
            return false;
        }

        PlayerMovement player =
            inventory.GetComponent<PlayerMovement>();

        // Only allow use at the beginning of the
        // correct player's turn.
        if (player == null ||
            !gameManager.CanUseItems ||
            gameManager.players[gameManager.CurrentPlayer]
                != player)
        {
            return false;
        }

        // Do not allow use while the Coin UI is open.
        if (gameManager.coinUseUI != null &&
            gameManager.coinUseUI.IsOpen)
        {
            return false;
        }

        // Check whether another player owns the artifact.
        return gameManager.artifactManager
                          .CanStealArtifact(player);
    }

    public static bool Use(
        PlayerInventory inventory,
        int slot,
        GameManager gameManager)
    {
        if (!CanUse(inventory, slot, gameManager))
        {
            return false;
        }

        PlayerMovement player =
            inventory.GetComponent<PlayerMovement>();

        // Attempt to steal the artifact.
        bool success = gameManager.artifactManager
                                  .TryStealArtifact(player);

        if (!success)
        {
            return false;
        }

        // Consume the Lasso.
        inventory.RemoveItem(slot);

        Debug.Log(player.gameObject.name +
                  " used a Lasso!");

        return true;
    }
}
