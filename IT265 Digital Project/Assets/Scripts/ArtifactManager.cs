
using UnityEngine;

public class ArtifactManager : MonoBehaviour
{
    public Transform artifact;
    public Transform[] spaces;

    public int startingSpace = 14;

    public Vector3 groundOffset =
        new Vector3(0f, 0.3f, 0f);

    public Vector3 carriedOffset =
        new Vector3(0f, 0.5f, 0f);

    private PlayerMovement currentOwner = null;

    public PlayerMovement CurrentOwner => currentOwner;

    void Start()
    {
        // Place the unclaimed artifact on the board.
        artifact.position =
            spaces[startingSpace].position + groundOffset;
    }

    void LateUpdate()
    {
        // Follow the player holding the artifact.
        if (currentOwner != null)
        {
            artifact.position =
                currentOwner.transform.position + carriedOffset;
        }
    }

    public void CheckArtifact(PlayerMovement player,
                              bool isFinalStep)
    {
        // The artifact has not been picked up yet.
        if (currentOwner == null)
        {
            if (isFinalStep &&
                player.CurrentSpace == startingSpace)
            {
                TransferArtifact(player);
            }
        }

        // The artifact belongs to another player.
        else if (currentOwner != player)
        {
            if (player.CurrentSpace == currentOwner.CurrentSpace)
            {
                TransferArtifact(player);
            }
        }
    }

    void TransferArtifact(PlayerMovement newOwner)
    {
        if (currentOwner == null)
        {
            Debug.Log(newOwner.gameObject.name
                      + " picked up the artifact!");
        }
        else
        {
            Debug.Log(newOwner.gameObject.name
                      + " stole the artifact from "
                      + currentOwner.gameObject.name + "!");
        }

        currentOwner = newOwner;

        artifact.position =
            currentOwner.transform.position + carriedOffset;
    }

    public void AwardRoundPoint()
    {
        if (currentOwner != null)
        {
            currentOwner.AddPoint();
        }
        else
        {
            Debug.Log("Nobody owns the artifact. No point awarded.");
        }
    }
}
