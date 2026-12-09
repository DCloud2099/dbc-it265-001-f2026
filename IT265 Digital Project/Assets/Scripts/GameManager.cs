
using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public PlayerMovement[] players;
    public ArtifactManager artifactManager;

    private int currentPlayer = 0;
    private int currentRound = 1;

    private bool turnInProgress = false;

    public int CurrentPlayer => currentPlayer;

    void Start()
    {
        Debug.Log("Round " + currentRound + " has started!");
        Debug.Log("Player 1's turn!");
    }

    public void RollDice()
    {
        if (turnInProgress)
        {
            return;
        }

        StartCoroutine(PlayTurn());
    }

    IEnumerator PlayTurn()
    {
        turnInProgress = true;

        int diceRoll = Random.Range(1, 7);

        Debug.Log("Player " + (currentPlayer + 1)
                  + " rolled a " + diceRoll);

        PlayerMovement activePlayer = players[currentPlayer];

        // Connect the artifact checking event.
        activePlayer.SpaceReached += artifactManager.CheckArtifact;

        // Move the active player.
        activePlayer.MovePlayer(diceRoll);

        // Wait for movement to finish.
        yield return new WaitUntil(
            () => !activePlayer.IsMoving
        );

        // Disconnect the artifact checking event.
        activePlayer.SpaceReached -= artifactManager.CheckArtifact;

        // Advance to the next player.
        currentPlayer = (currentPlayer + 1) % players.Length;

        // Check whether the round has ended.
        if (currentPlayer == 0)
        {
            Debug.Log("Round " + currentRound + " has ended!");

            artifactManager.AwardRoundPoint();

            currentRound++;

            Debug.Log("Round " + currentRound + " has started!");
        }

        Debug.Log("Player " + (currentPlayer + 1)
                  + "'s turn!");

        turnInProgress = false;
    }

    [ContextMenu("Roll Dice")]
    public void TestDiceRoll()
    {
        if (Application.isPlaying)
        {
            RollDice();
        }
    }
}
