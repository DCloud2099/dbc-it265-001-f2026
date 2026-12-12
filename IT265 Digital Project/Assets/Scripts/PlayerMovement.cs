
using UnityEngine;
using System.Collections;
using System;

public class PlayerMovement : MonoBehaviour
{
    public Transform[] spaces;

    public float moveSpeed = 3f;

    public Vector3 positionOffset =
        new Vector3(0f, 0.5f, 0f);

    private int currentSpace = 0;
    private bool isMoving = false;

    public bool IsMoving => isMoving;
    public int CurrentSpace => currentSpace;

    private int movementDirection = 1; // 1 for forward, -1 for backward
    private bool reverseNextTurn = false;

    public int Score { get; private set; } = 0;

    public event Action<PlayerMovement, bool> SpaceReached;

    void Start()
    {
        transform.position = GetSpacePosition(currentSpace);
    }

    public void MovePlayer(int steps)
    {
        if (!isMoving && steps > 0)
        {
            StartCoroutine(MoveSteps(steps));
        }
    }

    IEnumerator MoveSteps(int steps)
    {
        isMoving = true;

        // Determine the starting movement direction.
        movementDirection = reverseNextTurn ? -1 : 1;

        if (reverseNextTurn)
        {
            Debug.Log(gameObject.name +
                    " is moving backwards this turn!");
        }

        // Consume the saved reversal effect.
        reverseNextTurn = false;

        for (int i = 0; i < steps; i++)
        {
            int nextSpace =
                (currentSpace + movementDirection + spaces.Length)
                % spaces.Length;

            Vector3 targetPosition =
                GetSpacePosition(nextSpace);

            // Move smoothly to the next space.
            while (Vector3.Distance(transform.position,
                                    targetPosition) > 0.001f)
            {
                transform.position = Vector3.MoveTowards(
                    transform.position,
                    targetPosition,
                    moveSpeed * Time.deltaTime
                );

                yield return null;
            }

            transform.position = targetPosition;

            currentSpace = nextSpace;

            bool isFinalStep = (i == steps - 1);

            // Check artifact interactions.
            SpaceReached?.Invoke(this, isFinalStep);
            
            int remainingMoves = steps - i - 1;
            int encounteredSpace = currentSpace;

            // Retrieve all special effects on this space.
            SpecialSpace[] specialSpaces =
                spaces[currentSpace].GetComponents<SpecialSpace>();

            // Higher priority effects activate first.
            Array.Sort(specialSpaces, (a, b) =>
                b.ActivationPriority.CompareTo(a.ActivationPriority)
            );

            foreach (SpecialSpace specialSpace in specialSpaces)
            {
                if (specialSpace != null &&
                    specialSpace.isActiveAndEnabled &&
                    specialSpace.CanActivate(remainingMoves))
                {
                    yield return specialSpace.Activate(
                        this,
                        remainingMoves
                    );
                }

                // Stop processing effects from the original space
                // if the player has teleported somewhere else.
                if (currentSpace != encounteredSpace)
                {
                    break;
                }
            }

        }

        isMoving = false;
    }

    public void ReverseMovement(int remainingMoves)
    {
        if (remainingMoves > 0)
        {
            // Reverse the current movement direction.
            movementDirection *= -1;

            Debug.Log(gameObject.name +
                    " reversed their movement direction!");

            Debug.Log(gameObject.name + " has " +
                    remainingMoves + " moves remaining.");
        }
        else
        {
            // No moves left, so reverse the next turn instead.
            reverseNextTurn = true;

            Debug.Log(gameObject.name +
                    " will move backwards on their next turn!");
        }
    }

    public void TeleportTo(int destination,
                           int remainingMoves)
    {
        if (destination < 0 ||
            destination >= spaces.Length)
        {
            Debug.LogWarning("Invalid teleport destination.");
            return;
        }

        currentSpace = destination;

        transform.position =
            GetSpacePosition(currentSpace);

        Debug.Log(gameObject.name +
                  " teleported to space " + currentSpace);

        // Check artifact interactions at destination.
        SpaceReached?.Invoke(this, remainingMoves == 0);
    }

    Vector3 GetSpacePosition(int index)
    {
        return spaces[index].position + positionOffset;
    }

    public void AddPoint()
    {
        Score++;

        Debug.Log(gameObject.name + " now has "
                  + Score + " point(s).");
    }

    public void RemovePoint()
    {
        if (Score > 0)
        {
            Score--;

            Debug.Log(gameObject.name + " lost 1 point!");

            Debug.Log(gameObject.name + " now has "
                    + Score + " point(s).");
        }
        else
        {
            Debug.Log(gameObject.name +
                    " has no points to lose!");
        }
    }

    [ContextMenu("Move One Space")]
    public void TestMovement()
    {
        if (Application.isPlaying)
        {
            MovePlayer(1);
        }
    }
}
