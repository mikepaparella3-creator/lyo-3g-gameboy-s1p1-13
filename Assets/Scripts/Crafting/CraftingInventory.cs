using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingInventory : MonoBehaviour
{
    [SerializeField] CraftingDictionary craftingDictionary;
    [SerializeField] RectTransform optionSlotParent, resourcesSlotParent;
    [SerializeField] GameObject slotPrefab, visualSlotPrefab;
    [SerializeField] CraftingSlot[] slots, resourcesSlots;
    [SerializeField] Button craftButton;
    [SerializeField] int slotCount;

    CraftingOption selectedCraftingOption;

    bool slotsReady = false;

    bool isReady = false;
    public bool IsReady => isReady;

    bool isOpened = false;
    public bool IsOpened => isOpened;

    public static CraftingInventory Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        slotCount = craftingDictionary.optionCount;
    }

    private IEnumerator Init()
    {
        ClearAllSlots();
        InitOptionSlots();

        yield return new WaitUntil(() => slotsReady);
        isReady = true;

        LoadSlotsFromDictionary();
    }

    private void OnEnable()
    {
        MainPlayer.Instance.PlayerController.SetCameraLocked(true);
        StartCoroutine(Init());
        isOpened = true;
    }

    private void OnDisable()
    {
        MainPlayer.Instance.PlayerController.SetCameraLocked(false);
        StopAllCoroutines();
        isOpened = false;
    }

    void LoadSlotsFromDictionary()
    {
        CraftingOption[] craftingOptions = craftingDictionary.GetCraftingOptions;

        for(int i = 0; i < craftingDictionary.optionCount; i++)
        {
            CraftingSlot craftingSlot = slots[i];
            CraftingOption craftingOption = craftingOptions[i];

            craftingSlot.SetCraftingOption(craftingOption);
        }
    }

    void ClearAllSlots()
    {
        ClearSlots(optionSlotParent);
        ClearSlots(resourcesSlotParent);
    }

    void ClearSlots(RectTransform parent)
    {
        foreach (RectTransform slot in parent)
        {
            Destroy(slot.gameObject);
        }
    }

    void InitOptionSlots()
    {
        slots = new CraftingSlot[slotCount];

        for (int i = 0; i < slotCount; i++)
        {
            SpawnSlot(i);
        }

        slotsReady = true;
    }

    public void DisplayResourcesSlots(CraftingOption craftingOption)
    {
        ClearSlots(resourcesSlotParent);

        if (craftingOption == null)
            return;

        List<CraftingResource> craftingResources = craftingOption.RequiredResources;
        selectedCraftingOption = craftingOption;
        bool canCraft = true;

        for (int i = 0; i < craftingResources.Count; i++)
        {
            
            CraftingResource craftingResource = craftingResources[i];
            DropData dropData = craftingResource.GetDropData();
            bool enoughtResources = InventoryManager.Instance.IsInInventory(dropData.ItemId, dropData.Quantity);
            SpawnVisualSlot(i, dropData, !enoughtResources);

            if (!enoughtResources)
                canCraft = false;
        }

        craftButton.interactable = canCraft;
    }

    void SpawnSlot(int slotIndex)
    {
        GameObject slotClone = Instantiate(slotPrefab, optionSlotParent);
        CraftingSlot craftingSlot = slotClone.GetComponent<CraftingSlot>();
        craftingSlot.SlotIndex = slotIndex;
        slots[slotIndex] = craftingSlot;
    }

    void SpawnVisualSlot(int slotIndex, DropData dropData, bool blur = false)
    {
        GameObject slotClone = Instantiate(visualSlotPrefab, resourcesSlotParent);
        VisualSlot resourceSlot = slotClone.GetComponent<VisualSlot>();
        resourceSlot.SlotIndex = slotIndex;
        resourceSlot.SetItem(dropData);
        resourceSlot.Blur(blur);
    }

    public void Craft()
    {
        DropData dropData = selectedCraftingOption.GetDropData();
        List<CraftingResource> requiredResources = selectedCraftingOption.RequiredResources;

        InventoryManager inventoryManager = InventoryManager.Instance;

        foreach(CraftingResource craftingResource in requiredResources)
        {
            DropData resDropData = craftingResource.GetDropData();
            inventoryManager.ConsumeItem(resDropData.ItemId, resDropData.Quantity, out bool sucess);
        }

        inventoryManager.AddItem(dropData, out bool _);

        DisplayResourcesSlots(selectedCraftingOption);
    }

    


}
