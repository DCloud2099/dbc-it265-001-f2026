
using UnityEngine;
using System.Collections;

public class TeleportSpace : SpecialSpace
{
    [Header("Teleport Settings")]
    [Min(0)]
    public int destinationSpace = 16;

    public TeleportUI teleportUI;

    public override IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves)
    {
        // Validate the destination.
        if (destinationSpace < 0 ||
            destinationSpace >= player.spaces.Length ||
            destinationSpace == player.CurrentSpace)
        {
            Debug.LogWarning("Invalid teleport destination.");
            yield break;
        }

        if (teleportUI == null)
        {
            Debug.LogWarning("Teleport UI has not been assigned.");
            yield break;
        }

        Debug.Log(player.gameObject.name +
                  " encountered a teleportation space!");

        // Display the teleportation prompt.
        teleportUI.ShowPrompt(
            player,
            destinationSpace,
            remainingMoves
        );

        // Wait for the player's decision.
        yield return new WaitUntil(
            () => teleportUI.DecisionMade
        );

        if (teleportUI.TeleportAccepted)
        {
            player.TeleportTo(
                destinationSpace,
                remainingMoves
            );
        }
        else
        {
            Debug.Log(player.gameObject.name +
                      " declined teleportation.");
        }

        Debug.Log(player.gameObject.name +
                  " has " + remainingMoves +
                  " moves remaining.");
    }
}
