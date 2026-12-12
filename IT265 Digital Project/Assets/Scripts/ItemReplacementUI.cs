
using UnityEngine;
using TMPro;

public class ItemReplacementUI : MonoBehaviour
{
    [Header("UI References")]
    public GameObject replacementPanel;

    public TMP_Text promptText;
    public TMP_Text slot1ButtonText;
    public TMP_Text slot2ButtonText;

    public bool DecisionMade { get; private set; }

    // -1 means the player declined the item.
    public int SelectedSlot { get; private set; } = -1;

    void Start()
    {
        replacementPanel.SetActive(false);
    }

    public void ShowPrompt(PlayerInventory inventory,
                           ItemType newItem,
                           int remainingMoves)
    {
        DecisionMade = false;
        SelectedSlot = -1;

        promptText.text =
            inventory.gameObject.name +
            " received a " +
            PlayerInventory.GetItemName(newItem) +
            "!\n\n" +
            "Your inventory is full. Replace an item?\n" +
            "Moves remaining: " + remainingMoves;

        slot1ButtonText.text =
            "Replace " +
            PlayerInventory.GetItemName(
                inventory.GetItem(0)
            );

        slot2ButtonText.text =
            "Replace " +
            PlayerInventory.GetItemName(
                inventory.GetItem(1)
            );

        replacementPanel.SetActive(true);
    }

    public void ReplaceSlot1()
    {
        MakeDecision(0);
    }

    public void ReplaceSlot2()
    {
        MakeDecision(1);
    }

    public void DeclineItem()
    {
        MakeDecision(-1);
    }

    void MakeDecision(int slot)
    {
        if (!replacementPanel.activeSelf || DecisionMade)
        {
            return;
        }

        SelectedSlot = slot;
        DecisionMade = true;

        replacementPanel.SetActive(false);
    }
}
