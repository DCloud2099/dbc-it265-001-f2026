
using UnityEngine;
using System.Collections;

public class FalseArtifactTrap : SpecialSpace
{
    public override int ActivationPriority => 90;

    public bool IsArmed { get; private set; }

    private GameObject artifactVisual;

    public bool PlaceFalseArtifact(
        GameObject artifactPrefab,
        Vector3 positionOffset)
    {
        // Prevent multiple False Artifacts
        // from occupying the same space.
        if (IsArmed || artifactPrefab == null)
        {
            return false;
        }

        onlyOnLanding = false;
        IsArmed = true;

        // Create the visible False Artifact.
        artifactVisual = Instantiate(
            artifactPrefab,
            transform.position + positionOffset,
            Quaternion.identity,
            transform
        );

        return true;
    }

    public override IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves)
    {
        // Ignore spaces without an active trap.
        if (!IsArmed)
        {
            yield break;
        }

        // Consume the trap.
        IsArmed = false;

        if (artifactVisual != null)
        {
            Destroy(artifactVisual);
            artifactVisual = null;
        }

        Debug.Log(player.gameObject.name +
                  " picked up a False Artifact!");

        // Apply the skipped-turn penalty.
        player.SetSkipNextTurn();

        // Continue the current movement normally.
        yield break;
    }
}
