using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemsDatabase : MonoBehaviour
{
    [SerializeField] ItemLoadData[] _itemLoadDatas;
    static ItemLoadData[] itemLoadDatas;

    private void Awake()
    {
        itemLoadDatas = _itemLoadDatas;
        LoadItems();
        _itemLoadDatas = itemLoadDatas;

    }

    void LoadItems()
    {
        foreach(ItemLoadData itemLoadData in itemLoadDatas)
        {
            itemLoadData.LoadItems();
        }
    }

    public static DropData GetDropData(ItemCategory itemCategory, string itemId)
    {
        ItemLoadData itemLoadData = GetItemLoadData(itemCategory);
        return itemLoadData.GetItem(itemId);
    }

    public static GameObject GetDropPrefab(ItemCategory itemCategory, string itemId)
    {
        ItemLoadData itemLoadData = GetItemLoadData(itemCategory);
        return itemLoadData.GetItemPrefab(itemId);
    }

    static ItemLoadData GetItemLoadData(ItemCategory itemCategory)
    {
        foreach(ItemLoadData itemLoadData in itemLoadDatas)
        {
            if (itemLoadData != null && itemLoadData.GetItemCategory == itemCategory)
                return itemLoadData;
        }

        return null;
    }
}

[System.Serializable]
public class ItemLoadData
{
    [SerializeField] ItemCategory itemCategory;
    [SerializeField] string folderPath;
    [SerializeField] GameObject[] loadedItems;
    [SerializeField] List<DropData> dropDatas = new List<DropData>();

    public ItemCategory GetItemCategory => itemCategory;
    public string FolderPath => folderPath;

    public void LoadItems()
    {
        loadedItems = Resources.LoadAll<GameObject>(folderPath);

        foreach(GameObject item in loadedItems)
        {
            if(item && item.TryGetComponent(out Drop drop))
            {
                DropData dropData = drop.GetDropData();
                dropDatas.Add(dropData);
            }
        }
    }

    public DropData GetItem(string itemId)
    {
        foreach(DropData dd in dropDatas)
        {
            if ((dd != null) && (dd.ItemId == itemId))
                return dd;
        }

        return null;
    }

    public GameObject GetItemPrefab(string itemId)
    {
        foreach(GameObject prefab in loadedItems)
        {
            if (prefab && prefab.TryGetComponent(out Drop drop) && drop.GetDropData().ItemId == itemId)
                return prefab;
        }

        return null;
    }
}

public enum ItemCategory
{
    Weapon
}
