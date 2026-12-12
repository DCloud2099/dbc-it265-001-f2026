
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Player References")]
    public PlayerInventory inventory;
    public GameManager gameManager;

    [Header("Item UI Reference")]
    public CoinUseUI coinUseUI;

    [Header("UI References")]
    public TMP_Text slot1Text;
    public TMP_Text slot2Text;

    public Button slot1Button;
    public Button slot2Button;

    private PlayerMovement player;

    void Start()
    {
        player = inventory.GetComponent<PlayerMovement>();
    }

    void Update()
    {
        UpdateInventoryUI();
    }

    void UpdateInventoryUI()
    {
        ItemType item1 = inventory.GetItem(0);
        ItemType item2 = inventory.GetItem(1);

        // Display the inventory contents.
        slot1Text.text =
            PlayerInventory.GetItemName(item1);

        slot2Text.text =
            PlayerInventory.GetItemName(item2);

        // Check whether this player can currently use items.
        bool canUse =
            gameManager.CanUseItems &&
            gameManager.players[gameManager.CurrentPlayer]
                == player &&
            !coinUseUI.IsOpen;

        // Only coins are usable for now.
        slot1Button.interactable =
            canUse && item1 == ItemType.Coin;

        slot2Button.interactable =
            canUse && item2 == ItemType.Coin;
    }

    public void UseSlot1()
    {
        UseItem(0);
    }

    public void UseSlot2()
    {
        UseItem(1);
    }

    void UseItem(int slot)
    {
        ItemType item = inventory.GetItem(slot);

        switch (item)
        {
            case ItemType.Coin:
                coinUseUI.OpenCoin(inventory, slot);
                break;

            case ItemType.FalseArtifact:
                // Functionality will be added later.
                break;

            case ItemType.Lasso:
                // Functionality will be added later.
                break;
        }
    }
}
