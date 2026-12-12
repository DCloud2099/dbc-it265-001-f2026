
using UnityEngine;
using System.Collections;

public class PenaltySpace : SpecialSpace
{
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
                  " landed on a penalty space!");

        player.RemovePoint();

        yield break;
    }
}
