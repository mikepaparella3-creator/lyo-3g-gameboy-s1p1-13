using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class EntityInventory : InventoryBase
{
    [SerializeField] List<DropData> items = new List<DropData>();
    public override void DropAllItems()
    {
        foreach(DropData item in items)
        {
            if(item != null)
            {
                ThrowSeparedItems(item);
            }
        }

        items.Clear();
    }

    public override void AddItem(DropData dropData, out bool sucess)
    {
        items.Add(dropData);
        sucess = true;
    }
}
