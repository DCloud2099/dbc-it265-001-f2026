using UnityEngine;
using System.Collections;
using System;
public class PlayerMovement : MonoBehaviour
{
    public Transform[] spaces;

    public float moveSpeed = 3f;
    public Vector3 positionOffset = new Vector3(0f, 0.5f, 0f);

    private int currentSpace = 0;
    private bool isMoving = false;

    public bool IsMoving => isMoving;

    public int CurrentSpace => currentSpace;

    public int Score { get; private set; } = 0;

    public event Action<PlayerMovement, bool> SpaceReached;

    void Start()
    {
        // Place the player on the starting space.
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

        for (int i = 0; i < steps; i++)
        {
            // Determine the next space.
            int nextSpace = (currentSpace + 1) % spaces.Length;

            Vector3 targetPosition = GetSpacePosition(nextSpace);

            // Move toward the next space.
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

            SpaceReached?.Invoke(this, isFinalStep);
        }

        isMoving = false;
    }

    public void AddPoint()
    {
        Score++;

        Debug.Log(gameObject.name + " now has " + Score + " point(s).");
    }

    Vector3 GetSpacePosition(int index)
    {
        return spaces[index].position + positionOffset;
    }

    // Temporary function for testing movement.
    [ContextMenu("Move One Space")]
    public void TestMovement()
    {
        if (Application.isPlaying)
        {
            MovePlayer(1);
        }
    }
}
