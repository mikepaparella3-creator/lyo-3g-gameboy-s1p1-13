using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventorySlot : MonoBehaviour
{
    [SerializeField] int slotIndex;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text count;
    [SerializeField] DropData storedDrop;
    public DropData StoredDrop => storedDrop;
    public bool IsFree => storedDrop == null;
    bool isSelected;
    public bool IsSelected => isSelected;

    RectTransform rectTransform;
    public RectTransform GetRectTransform => rectTransform;

    public int SlotIndex
    {
        get { return slotIndex; }
        set { slotIndex = value; }
    }

    private void Awake()
    {
        rectTransform = GetComponent<RectTransform>();
    }

    public bool IsStackCompatible(DropData item)
    {
        bool value = !IsFree && !storedDrop.IsStackFull() && storedDrop.IsStackCompatible(item);
        return value;
    }

    public void AddItemFromDragAndDrop(DropData item, InventorySlot previousSlot, out bool sucess)
    {
        sucess = false;

        if(IsFree)
        {
            SetItem(item);
            previousSlot.SetEmpty();
            sucess = true;
        }

        else if (IsStackCompatible(item))
        {
            int newQuantity = storedDrop.Quantity + item.Quantity;
            storedDrop.SetQuantity(newQuantity, out int remainingQuantity);
            SetItem(storedDrop);

            if(remainingQuantity > 0)
            {
                DropData remainingItem = new DropData(item);
                remainingItem.SetQuantity(remainingQuantity, out int _);
                previousSlot.SetItem(remainingItem);
            }

            else
            {
                previousSlot.SetEmpty();
                sucess = true;
            }
                
        }

        else
        {
            previousSlot.SetItem(item);
        }
            
    }

    public void AddItem(DropData item, out bool sucess)
    {
        sucess = false;

        if (IsFree)
        {
            SetItem(item);
            Debug.Log("Stack free");
            sucess = true;
        }

        else if (IsStackCompatible(item))
        {
            Debug.Log("Stack compatible");
            int newQuantity = storedDrop.Quantity + item.Quantity;
            storedDrop.SetQuantity(newQuantity, out int _);
            SetItem(storedDrop);
            sucess = true;
        }
    }

    public void SetItem(DropData dropData)
    {
        if(dropData == null)
        {
            SetEmpty();
            return;
        }

        icon.gameObject.SetActive(false);
        count.gameObject.SetActive(false);

        int itemCount = dropData.Quantity;

        if (itemCount == 0)
        {
            storedDrop = null;
            return;
        }

        icon.gameObject.SetActive(true);
        icon.sprite = dropData.Icon;

        if (itemCount > 1)
        {
            count.gameObject.SetActive(true);
            count.text = itemCount.ToString();
        }

        storedDrop = dropData;

    }

    public void DropItem(int count)
    {
        if (storedDrop == null)
        {
            Debug.Log("Stored drop si null");
            return;
        }

        if (storedDrop.Quantity > count)
            count = storedDrop.Quantity;

        DropData itemToDrop = new DropData(storedDrop);
        storedDrop.DecreaseQuantity(count);
        SetItem(StoredDrop);

        for (int i = 0; i < count; i++)
        {
            Inventory.Instance.ThrowItem(itemToDrop);
        }

        InventoryManager.Instance.QuickBarInventory.InvokeOnSelectedSlotChanged(storedDrop);

    }

    public void DropAllItems()
    {
        DropItem(storedDrop.Quantity);
    }

    public void SetEmpty()
    {
        storedDrop = null;
        icon.gameObject.SetActive(false);
        count.gameObject.SetActive(false);
    }

    public void SetSelected(bool value)
    {
        isSelected = value;
    }

    public void DecreaseCurrentItem(int count)
    {
        if (storedDrop == null)
            return;

        storedDrop.DecreaseQuantity(count);

        if (storedDrop.Quantity <= 0)
            storedDrop = null;

        SetItem(storedDrop);
    }

    public void IncreaseCurrentItem(int count)
    {
        if (storedDrop == null)
            return;

        storedDrop.IncreaseQuantity(count, out int _);

        SetItem(storedDrop);
    }

}
