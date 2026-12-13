using System.Xml.Serialization;
using UnityEngine;
using UnityEngine.InputSystem;

public class CraftingTable : MonoBehaviour
{
    [SerializeField] InputActionReference _openAndCloseInput;
    [SerializeField] GameObject dialogueBox;
    bool canOpen = false;

    private void Update()
    {
        if (!canOpen)
            return;

        if(_openAndCloseInput.action.WasPressedThisFrame())
        {
            InventoryManager.Instance.OpenCraftingInventory(true);
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if(other.transform.CompareTag("Player"))
        {
            dialogueBox.SetActive(true);
            canOpen = true;
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.transform.CompareTag("Player"))
        {
            dialogueBox.SetActive(false);
            canOpen = false;
        }
    }
}
