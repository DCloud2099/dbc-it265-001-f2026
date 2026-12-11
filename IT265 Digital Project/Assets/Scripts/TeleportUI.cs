
using UnityEngine;
using TMPro;

public class TeleportUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject teleportPanel;
    public TMP_Text promptText;

    public bool DecisionMade { get; private set; }
    public bool TeleportAccepted { get; private set; }

    void Start()
    {
        teleportPanel.SetActive(false);
    }

    public void ShowPrompt(PlayerMovement player,
                           int destination,
                           int remainingMoves)
    {
        // Reset the previous decision.
        DecisionMade = false;
        TeleportAccepted = false;

        promptText.text =
            player.gameObject.name +
            ", would you like to teleport to space " +
            destination + "?\n\n" +
            "Moves remaining: " + remainingMoves;

        teleportPanel.SetActive(true);
    }

    public void AcceptTeleport()
    {
        TeleportAccepted = true;
        DecisionMade = true;

        teleportPanel.SetActive(false);
    }

    public void DeclineTeleport()
    {
        TeleportAccepted = false;
        DecisionMade = true;

        teleportPanel.SetActive(false);
    }
}
