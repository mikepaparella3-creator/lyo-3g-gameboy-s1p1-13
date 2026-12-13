using UnityEngine;

public class ItemDropsPool : MonoBehaviour
{
    [SerializeField] DropPoolData[] poolDatas;
    [SerializeField] EntityInventory entityInventory;

    private void Start()
    {
        foreach(DropPoolData poolData in poolDatas)
        {
            DropData dropData = poolData.GetDropData();
            entityInventory.AddItem(dropData, out bool _);
        }
    }
}

[System.Serializable]
public class DropPoolData
{
    public GameObject item;
    public int minQuantity, maxQuantity;

    public DropData GetDropData()
    {
        Drop drop = item.GetComponent<Drop>();
        DropData dropData = drop.GetDropData();
        int quantity = GetRandomQuantity();
        dropData.SetQuantity(quantity, out int _);
        return dropData;
    }

    int GetRandomQuantity() => Random.Range(minQuantity, maxQuantity + 1);
}
