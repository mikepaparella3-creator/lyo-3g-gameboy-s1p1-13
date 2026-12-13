using System;
using System.Collections;
using Unity.VisualScripting;
using UnityEngine;
using NaughtyAttributes;

public class Inventory : MonoBehaviour
{
    [SerializeField] GameObject uI;
    [SerializeField] RectTransform slotParent;
    [SerializeField] GameObject slotPrefab;
    [SerializeField] InventorySlot[] slots;
    [SerializeField] int slotCount;
    [SerializeField] Transform throwItemPos;
    [SerializeField] bool allowCursorSelection = false;
    [ShowIf("allowCursorSelection")][SerializeField] RectTransform selectionCursor;

    int selectedSlotIndex = 0;
    InventorySlot selectedSlot = null;

    public InventorySlot SelectedSlot
    {
        get => selectedSlot;
        set
        {
            if (selectedSlot == value)
                return;

            selectedSlot = value;
            OnSelectedSlotChanged?.Invoke(selectedSlot.StoredDrop);
        }
    }

    public event Action<DropData> OnSelectedSlotChanged;

    public static Inventory Instance { get; private set; }

    bool isOpened = false;
    public bool IsOpened => isOpened;

    bool slotsReady = false;

    bool isReady = false;
    public bool IsReady => isReady;

    public void SetItemThrowPosition(Transform pos) => throwItemPos = pos;

    private void Awake()
    {
        Instance = this;
    }

    private IEnumerator Start()
    {
        ClearSlots();
        InitSlots();

        yield return new WaitUntil(() => slotsReady);

        if(allowCursorSelection && selectionCursor)
            SelectSlot(selectedSlotIndex);

        isReady = true;
    }

    void SelectSlot(int index)
    {
        if (index < 0 || index >= slotCount)
            return;

        if(selectedSlot)
        {
            selectedSlot.SetSelected(false);
        }    

        SelectedSlot = slots[index];
        selectedSlot.SetSelected(true);
        selectionCursor.position = selectedSlot.GetRectTransform.position;
        selectedSlotIndex = index;
    }

    public void GoNext()
    {
        selectedSlotIndex++;

        if (selectedSlotIndex >= slotCount)
            selectedSlotIndex = 0;

        SelectSlot(selectedSlotIndex);
    }

    public void GoBack()
    {
        selectedSlotIndex--;

        if (selectedSlotIndex < 0)
            selectedSlotIndex = slotCount - 1;

        SelectSlot(selectedSlotIndex);
    }

    public void EnableInventory(bool value)
    {
        isOpened = value;
        uI.SetActive(value);
    }

    void InitSlots()
    {
        slots = new InventorySlot[slotCount];

        for(int i = 0; i < slotCount; i++)
        {
            SpawnSlot(i);
        }

        slotsReady = true;
    }

    void ClearSlots()
    {
        foreach(RectTransform slot in slotParent)
        {
            Destroy(slot.gameObject);
        }
    }

    void SpawnSlot(int slotIndex)
    {
        GameObject slotClone = Instantiate(slotPrefab, slotParent);
        InventorySlot inventorySlot = slotClone.GetComponent<InventorySlot>();
        inventorySlot.SlotIndex = slotIndex;
        slots[slotIndex] = inventorySlot;
    }
    public void AddItem(DropData dropData, out bool sucess)
    {
        sucess = false;
        InventorySlot freeSlot = GetAvailableSlot(dropData);

        if(freeSlot == null)
        {
            Debug.Log("No free slot avalaible");
            return;
        }

        Debug.Log("Added to inventory: " + dropData.ItemName);
        freeSlot.AddItem(dropData, out sucess);

        if (selectedSlot)
        {
            OnSelectedSlotChanged.Invoke(selectedSlot.StoredDrop);
        }
    }

    public void ThrowItem(DropData dropData)
    {
        Debug.Log("Drop data exist: " + (dropData != null));
        GameObject dropClone = Instantiate(dropData.PrefabReference, throwItemPos.position, Quaternion.identity);

        if(!dropClone)
        {
            Debug.LogError("GAME OBJECT IS NULL");
            return;
        }

        Drop dropComponent = dropClone.GetComponent<Drop>();

        if(!dropComponent)
        {
            Debug.LogError("Drop clone don't have drop component");
            return;
        }

        dropComponent.Throw(Vector3.forward);
    }

    InventorySlot GetAvailableSlot(DropData dropData)
    {
        InventorySlot freeSlot = null;

        foreach (InventorySlot slot in slots)
        {
            if (!slot)
                continue;

            if (slot.IsFree)
            {
                freeSlot ??= slot;
                continue;
            }

            if (slot.IsStackCompatible(dropData))
                return slot;
        }

        return freeSlot;
    }

    public bool IsFull()
    {
        foreach (InventorySlot slot in slots)
        {
            if (slot && slot.IsFree)
                return false;
        }

        return true;
    }

    public bool IsInInventory(string itemId)
    {
        foreach(InventorySlot inventorySlot in slots)
        {
            if (inventorySlot.StoredDrop != null && inventorySlot.StoredDrop.ItemId == itemId)
                return true;
        }

        return false;
    }

    public bool IsInInventory(string itemId, int count)
    {
        foreach (InventorySlot inventorySlot in slots)
        {
            if (inventorySlot.StoredDrop != null && inventorySlot.StoredDrop.ItemId == itemId && inventorySlot.StoredDrop.Quantity >= count)
                return true;
        }

        return false;
    }

    public void ConsumeItem(string itemId, int count, out bool sucess)
    {
        foreach (InventorySlot inventorySlot in slots)
        {
            if (inventorySlot.StoredDrop != null && inventorySlot.StoredDrop.ItemId == itemId)
            {
                inventorySlot.DecreaseCurrentItem(count);
                sucess = true;
                return;
            }
        }

        sucess = false;
    }

    public void InvokeOnSelectedSlotChanged(DropData dropData)
    {
        OnSelectedSlotChanged.Invoke(dropData);
    }
}
