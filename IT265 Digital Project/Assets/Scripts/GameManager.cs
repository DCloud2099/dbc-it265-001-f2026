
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

    private bool gameSetupComplete = false;
    private int winningScore = 10;

    public bool GameSetupComplete => gameSetupComplete;
    public int WinningScore => winningScore;

    public int CurrentPlayer => currentPlayer;
    public bool CanUseItems =>
        !gameOver &&
        gameSetupComplete &&
        initialRollComplete &&
        !turnInProgress &&
        !players[currentPlayer].SkipNextTurn;

    public bool InitialRollComplete => initialRollComplete;

    private bool gameOver = false;

    public bool GameOver => gameOver;

    void Start()
    {
        Debug.Log("Select the number of points required to win!");
    }

    public void StartGame(int selectedScore)
    {
        // Prevent the settings from changing
        // after the game has started.
        if (gameSetupComplete)
        {
            return;
        }

        // Ensure the winning score is between 10 and 15.
        winningScore = Mathf.Clamp(selectedScore, 10, 15);

        gameSetupComplete = true;

        Debug.Log("Game setup complete!");

        Debug.Log(winningScore +
                " points are required to win!");

        Debug.Log(
            "Roll the dice to determine the artifact's location!"
        );
    }

    public void RollDice()
    {
        if (gameOver ||
            !gameSetupComplete ||
            turnInProgress ||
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

    void CheckWinner()
    {
        if (!gameSetupComplete || gameOver)
        {
            return;
        }

        foreach (PlayerMovement player in players)
        {
            if (player.Score >= winningScore)
            {
                gameOver = true;

                Debug.Log("GAME OVER!");

                Debug.Log(player.gameObject.name +
                        " wins with " +
                        player.Score + " points!");

                return;
            }
        }
    }

    void Update()
    {
        CheckWinner();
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
