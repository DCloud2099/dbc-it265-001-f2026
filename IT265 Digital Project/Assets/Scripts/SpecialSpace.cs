using UnityEngine;
using System.Collections;

public abstract class SpecialSpace : MonoBehaviour
{
    [Header("Activation Settings")]
    public bool onlyOnLanding = false;

    public virtual int ActivationPriority => 0;

    public bool CanActivate(int remainingMoves)
    {
        if (onlyOnLanding && remainingMoves > 0)
        {
            return false;
        }

        return true;
    }

    public abstract IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves
    );
}
