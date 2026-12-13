
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class GameSetupUI : MonoBehaviour
{
    [Header("Game Reference")]
    public GameManager gameManager;

    [Header("UI References")]
    public GameObject setupPanel;
    public Slider winningScoreSlider;
    public TMP_Text winningScoreText;
    public Button rollDiceButton;

    void Start()
    {
        // Configure the permitted score range.
        winningScoreSlider.minValue = 10;
        winningScoreSlider.maxValue = 15;
        winningScoreSlider.wholeNumbers = true;

        // Default winning score.
        winningScoreSlider.value = 10;

        // Display the initial value.
        UpdateWinningScoreText(
            winningScoreSlider.value
        );

        // Display the setup panel.
        setupPanel.SetActive(true);

        // Disable dice rolling until setup is complete.
        rollDiceButton.interactable = false;
    }

    public void UpdateWinningScoreText(float value)
    {
        int selectedScore = Mathf.RoundToInt(value);

        winningScoreText.text =
            selectedScore + " Points";
    }

    public void ConfirmSetup()
    {
        int selectedScore = Mathf.RoundToInt(
            winningScoreSlider.value
        );

        // Send the selected score to the Game Manager.
        gameManager.StartGame(selectedScore);

        // Hide the setup panel.
        setupPanel.SetActive(false);

        // Allow the initial artifact roll.
        rollDiceButton.interactable = true;
    }
}
