
using UnityEngine;
using System.Collections;

public class AdvanceSpace : SpecialSpace
{
    [Header("Advance Settings")]
    [Min(1)]
    public int additionalMoves = 2;

    public override IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves)
    {
        // Only activate when the player lands on the space.
        if (remainingMoves > 0)
        {
            yield break;
        }

        Debug.Log(player.gameObject.name +
                  " landed on an Advance Space!");

        // Grant additional clockwise movement.
        player.AddMoves(additionalMoves, true);

        yield break;
    }
}
