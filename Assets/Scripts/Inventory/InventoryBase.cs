using UnityEngine;

public class InventoryBase : MonoBehaviour
{
    [SerializeField] protected Transform throwItemPos;
    public virtual void DropAllItems()
    {

    }

    public virtual void AddItem(DropData dropData, out bool sucess)
    {
        sucess = false;
    }

    public void ThrowSingleItem(DropData dropData)
    {
        Debug.Log("Drop data exist: " + (dropData != null));
        GameObject dropClone = Instantiate(dropData.PrefabReference, throwItemPos.position, Quaternion.identity);

        if (!dropClone)
        {
            Debug.LogError("GAME OBJECT IS NULL");
            return;
        }

        Drop dropComponent = dropClone.GetComponent<Drop>();

        if (!dropComponent)
        {
            Debug.LogError("Drop clone don't have drop component");
            return;
        }

        dropComponent.Throw(Vector3.forward);
    }

    public void ThrowStackedItems(DropData dropData)
    {
        GameObject dropClone = Instantiate(dropData.PrefabReference, throwItemPos.position, Quaternion.identity);

        if (!dropClone)
        {
            Debug.LogError("GAME OBJECT IS NULL");
            return;
        }

        Drop dropComponent = dropClone.GetComponent<Drop>();
        if (!dropComponent)
        {
            Debug.LogError("Drop clone don't have drop component");
            return;
        }

        dropComponent.SetQuantity(dropData.Quantity);
        dropComponent.Throw(Vector3.forward);
    }

    public void ThrowSeparedItems(DropData dropData)
    {
        int count = dropData.Quantity;

        for(int i = 0; i < count; i++)
        {
            ThrowSingleItem(dropData);
        }
    }
}
