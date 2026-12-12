
using UnityEngine;
using TMPro;

public class CoinUseUI : MonoBehaviour
{
    [Header("Game References")]
    public GameManager gameManager;

    [Header("UI References")]
    public GameObject coinUsePanel;
    public TMP_Text promptText;
    public TMP_Text placeCoinButtonText;

    [Header("Coin Settings")]
    public GameObject coinPrefab;

    public Vector3 coinOffset =
        new Vector3(0f, 0.2f, 0f);

    private PlayerInventory selectedInventory;
    private PlayerMovement selectedPlayer;

    private int selectedSlot = -1;

    public bool IsOpen => coinUsePanel.activeSelf;

    void Start()
    {
        coinUsePanel.SetActive(false);
    }

    public void OpenCoin(PlayerInventory inventory, int slot)
    {
        // Do not allow multiple prompts.
        if (IsOpen || inventory == null)
        {
            return;
        }

        // Only coins can open this panel.
        if (inventory.GetItem(slot) != ItemType.Coin)
        {
            return;
        }

        PlayerMovement player =
            inventory.GetComponent<PlayerMovement>();

        // Check that this player is allowed to use items.
        if (!gameManager.CanUseItems ||
            player == null ||
            gameManager.players[gameManager.CurrentPlayer]
                != player)
        {
            return;
        }

        // Remember the player and selected inventory slot.
        selectedInventory = inventory;
        selectedPlayer = player;
        selectedSlot = slot;

        promptText.text =
            player.gameObject.name +
            ", how would you like to use your coin?";

        placeCoinButtonText.text =
            "Place Coin on Space " + player.CurrentSpace;

        coinUsePanel.SetActive(true);
    }

    bool CanCompleteAction()
    {
        return IsOpen &&
               selectedPlayer != null &&
               selectedInventory != null &&
               selectedSlot >= 0 &&
               gameManager.CanUseItems &&
               gameManager.players[gameManager.CurrentPlayer]
                   == selectedPlayer &&
               selectedInventory.GetItem(selectedSlot)
                   == ItemType.Coin;
    }

    public void GainPoint()
    {
        if (!CanCompleteAction())
        {
            return;
        }

        Debug.Log(selectedPlayer.gameObject.name +
                  " exchanged a coin for 1 point!");

        selectedPlayer.AddPoint();

        selectedInventory.RemoveItem(selectedSlot);

        ClosePanel();
    }

    public void PlaceCoin()
    {
        if (!CanCompleteAction())
        {
            return;
        }

        // Retrieve the player's current board space.
        Transform targetSpace =
            selectedPlayer.spaces[
                selectedPlayer.CurrentSpace
            ];

        // Check whether this space has a CoinTrap component.
        CoinTrap trap =
            targetSpace.GetComponent<CoinTrap>();

        // Add the component if it does not exist yet.
        if (trap == null)
        {
            trap = targetSpace.gameObject
                              .AddComponent<CoinTrap>();
        }

        // Attempt to place the coin.
        bool placed = trap.PlaceCoin(
            coinPrefab,
            coinOffset
        );

        if (!placed)
        {
            Debug.Log("This space already contains a coin!");

            promptText.text =
                "This space already contains a coin.\n" +
                "Choose another option or cancel.";

            return;
        }

        Debug.Log(selectedPlayer.gameObject.name +
                  " placed a coin on space " +
                  selectedPlayer.CurrentSpace + "!");

        // Consume the inventory item.
        selectedInventory.RemoveItem(selectedSlot);

        ClosePanel();
    }

    public void Cancel()
    {
        ClosePanel();
    }

    void ClosePanel()
    {
        coinUsePanel.SetActive(false);

        selectedPlayer = null;
        selectedInventory = null;
        selectedSlot = -1;
    }
}
