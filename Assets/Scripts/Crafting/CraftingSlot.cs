using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class CraftingSlot : MonoBehaviour
{

    [SerializeField] int slotIndex;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text count;
    [SerializeField] DropData storedDrop;
    [SerializeField] CraftingOption craftingOption;
    [SerializeField] List<CraftingResource> craftingResources;
    public List<CraftingResource> GetCraftingResources => craftingResources;

    public int SlotIndex
    {
        get { return slotIndex; }
        set { slotIndex = value; }
    }

    public void SetCraftingOption(CraftingOption craftingOption)
    {
        this.craftingOption = craftingOption;
        SetItem(craftingOption.GetDropData(), craftingOption.RequiredResources);
    }

    public void SetItem(DropData dropData, List<CraftingResource> craftingResources)
    {
        if (dropData == null || craftingResources == null)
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
        this.craftingResources = craftingResources;

    }

    public void SetEmpty()
    {
        storedDrop = null;
        icon.gameObject.SetActive(false);
        count.gameObject.SetActive(false);
    }

    public void DisplayRequiredResources()
    {
        if(craftingResources != null)
            CraftingInventory.Instance.DisplayResourcesSlots(craftingOption);
    }
}
