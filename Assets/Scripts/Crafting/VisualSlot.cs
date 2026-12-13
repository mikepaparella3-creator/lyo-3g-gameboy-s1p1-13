using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class VisualSlot : MonoBehaviour
{
    [SerializeField] int slotIndex;
    [SerializeField] Image icon;
    [SerializeField] TMP_Text count;
    [SerializeField] DropData storedDrop;
    [SerializeField] GameObject blur;
    [SerializeField] List<CraftingResource> craftingResources;
    public List<CraftingResource> GetCraftingResources => craftingResources;

    public int SlotIndex
    {
        get { return slotIndex; }
        set { slotIndex = value; }
    }

    public void SetItem(DropData dropData)
    {
        if (dropData == null)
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

    public void SetEmpty()
    {
        storedDrop = null;
        icon.gameObject.SetActive(false);
        count.gameObject.SetActive(false);
    }

    public void Blur(bool value)
    {
        blur.SetActive(value);
    }
}
