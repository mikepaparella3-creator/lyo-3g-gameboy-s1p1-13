using UnityEngine;
using UnityEngine.EventSystems;

public class DropZone : MonoBehaviour, IDropHandler
{
    public void OnDrop(PointerEventData eventData)
    {
        InventorySlot otherInventorySlot = eventData.pointerDrag?.GetComponent<InventorySlotRelay>().GetInventorySlot;
        UiDrag otherUiDrag = eventData.pointerDrag?.GetComponent<UiDrag>();

        otherInventorySlot.DropAllItems();
        otherUiDrag.ResetIconPosition();

        Debug.Log("On drop played");
    }
}
