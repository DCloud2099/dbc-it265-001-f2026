
using UnityEngine;
using System.Collections;

public class GameManager : MonoBehaviour
{
    public PlayerMovement[] players;
    public ArtifactManager artifactManager;
    public CoinUseUI coinUseUI;

    private int currentPlayer = 0;
    private int currentRound = 1;

    private bool turnInProgress = false;
    private bool initialRollComplete = false;

    public int CurrentPlayer => currentPlayer;
    public bool CanUseItems =>
        initialRollComplete &&
        !turnInProgress &&
        !players[currentPlayer].SkipNextTurn;
    public bool InitialRollComplete => initialRollComplete;

    void Start()
    {
        Debug.Log("Roll the dice to determine the artifact's location!");
    }

    public void RollDice()
    {
        if (turnInProgress ||
            (coinUseUI != null && coinUseUI.IsOpen))
        {
            return;
        }

        // First roll determines the artifact's location.
        if (!initialRollComplete)
        {
            int artifactRoll = Random.Range(1, 13);

            Debug.Log("Initial artifact roll: " + artifactRoll);

            artifactManager.PlaceArtifact(artifactRoll);

            initialRollComplete = true;

            Debug.Log("Round " + currentRound + " has started!");
            Debug.Log("Player 1's turn!");

            return;
        }

        // All subsequent rolls are normal player turns.
        StartCoroutine(PlayTurn());
    }
    
    IEnumerator PlayTurn()
    {
        turnInProgress = true;

        int diceRoll = Random.Range(1, 7);

        Debug.Log("Player " + (currentPlayer + 1) +
                " rolled a " + diceRoll);

        PlayerMovement activePlayer =
            players[currentPlayer];

        // Connect artifact checking.
        activePlayer.SpaceReached +=
            artifactManager.CheckArtifact;

        // Move the active player.
        activePlayer.MovePlayer(diceRoll);

        // Wait for movement and special-space
        // interactions to finish.
        yield return new WaitUntil(
            () => !activePlayer.IsMoving
        );

        // Disconnect artifact checking.
        activePlayer.SpaceReached -=
            artifactManager.CheckArtifact;

        // Advance to the next player.
        AdvanceTurn();

        // Automatically skip any penalized players.
        ProcessSkippedTurns();

        Debug.Log("Player " + (currentPlayer + 1) +
                "'s turn!");

        turnInProgress = false;
    }

    void AdvanceTurn()
    {
        // Advance to the next player.
        currentPlayer =
            (currentPlayer + 1) % players.Length;

        // Check whether a complete round has ended.
        if (currentPlayer == 0)
        {
            Debug.Log("Round " + currentRound +
                    " has ended!");

            artifactManager.AwardRoundPoint();

            currentRound++;

            Debug.Log("Round " + currentRound +
                    " has started!");
        }
    }

    void ProcessSkippedTurns()
    {
        // Continue until a player who can take
        // their turn is reached.
        while (players[currentPlayer].SkipNextTurn)
        {
            PlayerMovement skippedPlayer =
                players[currentPlayer];

            Debug.Log(skippedPlayer.gameObject.name +
                    " cannot move or use items this turn!");

            // Remove the penalty.
            skippedPlayer.ConsumeSkipTurn();

            // Pass the turn to the next player.
            AdvanceTurn();
        }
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
