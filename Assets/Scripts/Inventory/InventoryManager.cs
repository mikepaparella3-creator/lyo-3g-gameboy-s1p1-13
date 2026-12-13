using System.Collections;
using Unity.VisualScripting.Antlr3.Runtime.Misc;
using UnityEngine;
using static UnityEngine.Rendering.DebugUI;

public class InventoryManager : MonoBehaviour
{
    [SerializeField] Inventory quickBarInventory, mainInventory;
    [SerializeField] CraftingInventory craftingInventory;
    [SerializeField] GameObject dropZone;

    static InventoryManager instance;
    public static InventoryManager Instance => instance;

    public Inventory QuickBarInventory => quickBarInventory;
    public Inventory MainInventory => mainInventory;

    public CraftingInventory CraftingInventory => craftingInventory;

    public bool mainInventoryOpened => mainInventory.IsOpened;

    private void Awake()
    {
        instance = this;
    }

    private void Start()
    {
        mainInventory.EnableInventory(false);
    }

    public void OpenMainInventory(bool value)
    {
        if (craftingInventory.IsOpened)
            return;

        Debug.Log("Main inventory enabled: " + value);
        mainInventory.EnableInventory(value);
        UIElementsManager.Instance.EnableCrossHair(!value);
        
    }

    public void OpenCraftingInventory(bool value)
    {
        if (mainInventory.IsOpened)
            return;

        craftingInventory.gameObject.SetActive(value);
        UIElementsManager.Instance.EnableCrossHair(!value);
    }


    public void CloseAllInventories()
    {
        mainInventory.EnableInventory(false);
        craftingInventory.gameObject.SetActive(false);
        UIElementsManager.Instance.EnableCrossHair(true);
    }
    public void ConsumeItem(string itemId, int count, out bool sucess)
    {
        quickBarInventory.ConsumeItem(itemId, count, out sucess);

        if (sucess)
            return;

        mainInventory.ConsumeItem(itemId, count, out sucess);
    }

    public void EnableDropZone(bool value)
    {
        dropZone.SetActive(value);
    }

    public void SetThrowItemPos(Transform throwPosition)
    {
        quickBarInventory.SetItemThrowPosition(throwPosition);
        mainInventory.SetItemThrowPosition(throwPosition);
    }

    public void AddItem(DropData dropData, out bool sucess)
    {
        sucess = false;

        Inventory inventory = null;

        if (!quickBarInventory.IsFull())
            inventory = quickBarInventory;

        else if (!mainInventory.IsFull())
            inventory = mainInventory;

        if(!inventory)
        {
            return;
        }

        inventory.AddItem(dropData, out sucess);
    }

    public bool IsInInventory(string itemId, int count)
    {
        if(quickBarInventory.IsInInventory(itemId, count))
            return true;

        if(mainInventory.IsInInventory(itemId, count))
            return true;

        return false;
    }

    public bool IsInventoryAlreadyOpened()
    {
        return mainInventory.IsOpened || craftingInventory.IsOpened;
    }
}
