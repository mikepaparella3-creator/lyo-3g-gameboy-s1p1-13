using UnityEngine;

public class InventorySlotRelay : MonoBehaviour
{
    [SerializeField] InventorySlot inventorySlot;
    public InventorySlot GetInventorySlot => inventorySlot;
}
