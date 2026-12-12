
using UnityEngine;
using System.Collections;

public class CoinTrap : SpecialSpace
{
    public override int ActivationPriority => 100;

    public bool IsArmed { get; private set; }

    private GameObject coinVisual;

    // Place a coin on this board space.
    public bool PlaceCoin(GameObject coinPrefab,
                          Vector3 positionOffset)
    {
        // Prevent multiple coins on the same space.
        if (IsArmed)
        {
            return false;
        }

        onlyOnLanding = false;
        IsArmed = true;

        // Create the visible coin on the board.
        if (coinPrefab != null)
        {
            coinVisual = Instantiate(
                coinPrefab,
                transform.position + positionOffset,
                Quaternion.identity,
                transform
            );
        }

        return true;
    }

    public override IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves)
    {
        // Ignore spaces without an active coin.
        if (!IsArmed)
        {
            yield break;
        }

        // Consume the trap.
        IsArmed = false;

        if (coinVisual != null)
        {
            Destroy(coinVisual);
            coinVisual = null;
        }

        Debug.Log(player.gameObject.name +
                  " encountered a coin trap!");

        // Apply the reversal effect.
        player.ReverseMovement(remainingMoves);

        yield break;
    }
}
