using UnityEngine;
using UnityEngine.EventSystems;

public class InventorySlotReceiver : MonoBehaviour, IDropHandler
{
    [SerializeField] InventorySlot selfInventorySlot;

    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot otherInventorySlot = eventData.pointerDrag?.GetComponent<InventorySlotRelay>().GetInventorySlot;
        UiDrag otherUiDrag = eventData.pointerDrag?.GetComponent<UiDrag>();

        selfInventorySlot.AddItemFromDragAndDrop(otherInventorySlot.StoredDrop, otherInventorySlot, out bool _);
        //otherInventorySlot.SetEmpty();
        otherUiDrag.ResetIconPosition();

    }
}
