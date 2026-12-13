
using UnityEngine;

public class ArtifactManager : MonoBehaviour
{
    public Transform artifact;
    public Transform[] spaces;

    public Vector3 groundOffset =
        new Vector3(0f, 0.3f, 0f);

    public Vector3 carriedOffset =
        new Vector3(0f, 0.5f, 0f);

    public int roundsBeforeDrop = 3;

    private int artifactSpace = -1;
    private bool artifactPlaced = false;

    private PlayerMovement currentOwner = null;

    private PlayerMovement lastRoundOwner = null;
    private int consecutiveRounds = 0;

    public PlayerMovement CurrentOwner => currentOwner;

    public int ConsecutiveRounds => consecutiveRounds;

    void Start()
    {
        // Hide the artifact until the initial dice roll.
        artifact.gameObject.SetActive(false);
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

    public void PlaceArtifact(int spaceIndex)
    {
        artifactSpace = spaceIndex;

        currentOwner = null;

        artifact.position =
            spaces[artifactSpace].position + groundOffset;

        artifact.gameObject.SetActive(true);

        artifactPlaced = true;

        Debug.Log("Artifact placed on space " + artifactSpace);
    }

    public void CheckArtifact(PlayerMovement player,
                              bool isFinalStep)
    {
        if (!artifactPlaced)
        {
            return;
        }

        // Pick up an unclaimed artifact.
        if (currentOwner == null)
        {
            if (player.CurrentSpace == artifactSpace)
            {
                TransferArtifact(player);
            }
        }

        // Steal the artifact from another player.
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
            Debug.Log(newOwner.gameObject.name +
                      " picked up the artifact!");
        }
        else
        {
            Debug.Log(newOwner.gameObject.name +
                      " stole the artifact from " +
                      currentOwner.gameObject.name + "!");
        }

        currentOwner = newOwner;

        artifact.position =
            currentOwner.transform.position + carriedOffset;
    }

    public bool CanStealArtifact(PlayerMovement player)
    {
        return artifactPlaced &&
            player != null &&
            currentOwner != null &&
            currentOwner != player;
    }

    public bool TryStealArtifact(PlayerMovement player)
    {
        if (!CanStealArtifact(player))
        {
            return false;
        }

        TransferArtifact(player);

        return true;
    }

    public void AwardRoundPoint()
    {
        if (currentOwner == null)
        {
            consecutiveRounds = 0;
            lastRoundOwner = null;

            Debug.Log("Nobody owns the artifact. No point awarded.");

            return;
        }

        // Award the current owner one point.
        currentOwner.AddPoint();

        // Track consecutive rounds.
        if (currentOwner == lastRoundOwner)
        {
            consecutiveRounds++;
        }
        else
        {
            consecutiveRounds = 1;
            lastRoundOwner = currentOwner;
        }

        Debug.Log(currentOwner.gameObject.name +
                  " has scored for " + consecutiveRounds +
                  " consecutive round(s).");

        // Force the player to drop the artifact.
        if (consecutiveRounds >= roundsBeforeDrop)
        {
            DropArtifact();
        }
    }

    void DropArtifact()
    {
        if (currentOwner == null)
        {
            return;
        }

        int dropSpace = currentOwner.CurrentSpace;

        Debug.Log(currentOwner.gameObject.name +
                  " dropped the artifact on space " +
                  dropSpace);

        PlaceArtifact(dropSpace);

        consecutiveRounds = 0;
        lastRoundOwner = null;
    }
}
