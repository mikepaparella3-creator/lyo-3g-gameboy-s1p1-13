using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "CraftingOption", menuName = "Scriptable Objects/CraftingOption")]
public class CraftingOption : ScriptableObject
{
    [SerializeField] GameObject item;
    [SerializeField] int count = 1;
    [SerializeField] List<CraftingResource> requiredResources;

    public List<CraftingResource> RequiredResources => requiredResources;

    void Reset()
    {
        count = 1;
    }

    public DropData GetDropData()
    {
        if (item.TryGetComponent(out Drop drop))
        {
            DropData dropData = drop.GetDropData();
            dropData.SetQuantity(count, out int _);
            return dropData;
        }

        else
            return null;
    }
}

[System.Serializable]
public class CraftingResource
{
    [SerializeField] GameObject item;
    [SerializeField] int quantity;

    public GameObject Item => item;
    public int Quantity => quantity;

    public DropData GetDropData()
    {
        if (item.TryGetComponent(out Drop drop))
        {
            DropData dropData = drop.GetDropData();
            dropData.SetQuantity(quantity, out int _);
            return dropData;
        }

        else
            return null;
    }
}
