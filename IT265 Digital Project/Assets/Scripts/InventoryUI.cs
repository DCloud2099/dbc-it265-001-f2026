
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

    [Header("False Artifact Settings")]
    public GameObject falseArtifactPrefab;

    public Vector3 falseArtifactOffset =
        new Vector3(0f, 0.3f, 0f);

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

        // Display inventory contents.
        slot1Text.text =
            PlayerInventory.GetItemName(item1);

        slot2Text.text =
            PlayerInventory.GetItemName(item2);

        // Check whether the player can use items.
        bool canUse =
            gameManager.CanUseItems &&
            gameManager.players[gameManager.CurrentPlayer]
                == player &&
            !coinUseUI.IsOpen;

        // Enable usable items.
        slot1Button.interactable =
            canUse && CanUseItem(0);

        slot2Button.interactable =
            canUse && CanUseItem(1);
    }

    bool CanUseItem(int slot)
    {
        ItemType item = inventory.GetItem(slot);

        switch (item)
        {
            case ItemType.Coin:
                return true;

            case ItemType.Lasso:
                return LassoItem.CanUse(
                    inventory,
                    slot,
                    gameManager
                );

            case ItemType.FalseArtifact:
                return FalseArtifactItem.CanUse(
                    inventory,
                    slot,
                    gameManager
                );
            default:
                return false;
        }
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
                FalseArtifactItem.Use(
                    inventory,
                    slot,
                    gameManager,
                    falseArtifactPrefab,
                    falseArtifactOffset
                );
                break;

            case ItemType.Lasso:
                LassoItem.Use(
                    inventory,
                    slot,
                    gameManager
                );
                break;
        }
    }
}
