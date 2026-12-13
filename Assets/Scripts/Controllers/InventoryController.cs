using UnityEngine;
using UnityEngine.InputSystem;

public class InventoryController : MonoBehaviour
{
    [SerializeField] InputActionReference _moveCursorLeft, _moveCursorRight, _rightMouseClick;
    [SerializeField] ItemsInteraction itemsInteraction;

    private void Update()
    {
        if (_moveCursorLeft.action.WasPressedThisFrame())
        {
            InventoryManager.Instance.QuickBarInventory.GoBack();
        }

        if (_moveCursorRight.action.WasPressedThisFrame())
        {
            InventoryManager.Instance.QuickBarInventory.GoNext();
        }

        if (_rightMouseClick.action.WasPressedThisFrame())
        {
            InventorySlot selectedSlot = InventoryManager.Instance.QuickBarInventory.SelectedSlot;
            itemsInteraction.ProcessItemFromInventorySlot(selectedSlot);
        }


    }
}
