using UnityEngine;
using System.Collections;

public abstract class SpecialSpace : MonoBehaviour
{
    public abstract IEnumerator Activate(
        PlayerMovement player,
        int remainingMoves
    );
}
