
using UnityEngine;

public static class FalseArtifactItem
{
    public static bool CanUse(
        PlayerInventory inventory,
        int slot,
        GameManager gameManager)
    {
        if (inventory == null || gameManager == null)
        {
            return false;
        }

        // Check the selected item.
        if (inventory.GetItem(slot) !=
            ItemType.FalseArtifact)
        {
            return false;
        }

        PlayerMovement player =
            inventory.GetComponent<PlayerMovement>();

        // Check whether the player can use items.
        if (player == null ||
            !gameManager.CanUseItems ||
            gameManager.players[gameManager.CurrentPlayer]
                != player)
        {
            return false;
        }

        // Prevent use while the Coin UI is open.
        if (gameManager.coinUseUI != null &&
            gameManager.coinUseUI.IsOpen)
        {
            return false;
        }

        Transform targetSpace =
            player.spaces[player.CurrentSpace];

        FalseArtifactTrap trap =
            targetSpace.GetComponent<FalseArtifactTrap>();

        // Check whether another False Artifact
        // already occupies the space.
        if (trap != null && trap.IsArmed)
        {
            return false;
        }

        return true;
    }

    public static bool Use(
        PlayerInventory inventory,
        int slot,
        GameManager gameManager,
        GameObject artifactPrefab,
        Vector3 artifactOffset)
    {
        if (!CanUse(inventory, slot, gameManager))
        {
            return false;
        }

        if (artifactPrefab == null)
        {
            Debug.LogWarning(
                "False Artifact prefab has not been assigned."
            );

            return false;
        }

        PlayerMovement player =
            inventory.GetComponent<PlayerMovement>();

        // Retrieve the player's current space.
        Transform targetSpace =
            player.spaces[player.CurrentSpace];

        FalseArtifactTrap trap =
            targetSpace.GetComponent<FalseArtifactTrap>();

        // Add the trap component if necessary.
        if (trap == null)
        {
            trap = targetSpace.gameObject
                .AddComponent<FalseArtifactTrap>();
        }

        // Attempt to place the False Artifact.
        bool placed = trap.PlaceFalseArtifact(
            artifactPrefab,
            artifactOffset
        );

        if (!placed)
        {
            return false;
        }

        // Consume the inventory item.
        inventory.RemoveItem(slot);

        Debug.Log(player.gameObject.name +
                  " placed a False Artifact on space " +
                  player.CurrentSpace + "!");

        return true;
    }
}
