
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class PlayerUI : MonoBehaviour
{
    [Header("Player References")]
    public PlayerMovement player;
    public GameManager gameManager;

    public int playerIndex = 0;

    [Header("UI References")]
    public TMP_Text playerNameText;
    public TMP_Text scoreText;
    public TMP_Text turnText;
    public Image panelBackground;

    [Header("Panel Colors")]
    public Color activeColor = Color.green;
    public Color inactiveColor = Color.gray;

    void Start()
    {
        playerNameText.text = "Player " + (playerIndex + 1);

        UpdateUI();
    }

    void Update()
    {
        UpdateUI();
    }

    void UpdateUI()
    {
        // Display the player's current score.
        scoreText.text = "Points: " + player.Score;

        // Determine whether it is this player's turn.
        bool isCurrentTurn =
            gameManager.InitialRollComplete && gameManager.CurrentPlayer == playerIndex;

        // Update the turn indicator.
        if (isCurrentTurn)
        {
            turnText.text = "YOUR TURN";
            panelBackground.color = activeColor;
        }
        else
        {
            turnText.text = "WAITING";
            panelBackground.color = inactiveColor;
        }
    }
}
