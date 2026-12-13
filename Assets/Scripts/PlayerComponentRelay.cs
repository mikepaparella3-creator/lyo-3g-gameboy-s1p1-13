using UnityEngine;

public class PlayerComponentRelay : MonoBehaviour
{
    [SerializeField] Inventory inventory;
    public Inventory GetInventory => inventory;

    public InventoryManager GetInventoryManager => InventoryManager.Instance;
}
