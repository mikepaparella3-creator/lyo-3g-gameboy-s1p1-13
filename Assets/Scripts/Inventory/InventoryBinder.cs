using UnityEngine;

public class InventoryBinder : MonoBehaviour
{
    [SerializeField] Transform itemThrowPos;

    private void Start()
    {
        InventoryManager.Instance.SetThrowItemPos(itemThrowPos);
    }
}
