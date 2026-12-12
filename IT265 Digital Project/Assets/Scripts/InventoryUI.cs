
using UnityEngine;
using TMPro;

public class InventoryUI : MonoBehaviour
{
    [Header("Player Reference")]
    public PlayerInventory inventory;

    [Header("UI References")]
    public TMP_Text slot1Text;
    public TMP_Text slot2Text;

    void Update()
    {
        UpdateInventoryUI();
    }

    void UpdateInventoryUI()
    {
        slot1Text.text =
            PlayerInventory.GetItemName(
                inventory.GetItem(0)
            );

        slot2Text.text =
            PlayerInventory.GetItemName(
                inventory.GetItem(1)
            );
    }
}
