using UnityEngine;
using UnityEngine.InputSystem;

public class WaterFinder : MonoBehaviour
{
    [SerializeField] string emptyBucketId;
    [SerializeField] GameObject waterBucket;
    [SerializeField] InputActionReference _interactionButton;
    DropData waterBucketDropData;

    bool isNearWater = false;
    public bool IsNearWater => isNearWater;

    private void Awake()
    {
        Drop drop = waterBucket.GetComponent<Drop>();
        waterBucketDropData = drop.GetDropData();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Water"))
            isNearWater = true;
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Water"))
            isNearWater = false;
    }

    private void Update()
    {
        if(_interactionButton.action.WasPressedThisFrame() && isNearWater)
        {
            Inventory quickBarInventory = InventoryManager.Instance.QuickBarInventory;
            DropData storedDrop = quickBarInventory.SelectedSlot.StoredDrop;

            if (storedDrop != null && storedDrop.ItemId == emptyBucketId)
            {
                InventoryManager.Instance.ConsumeItem(emptyBucketId, 1, out _);
                InventoryManager.Instance.AddItem(waterBucketDropData, out bool _);
            }
        }
    }
}
