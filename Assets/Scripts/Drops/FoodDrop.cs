using Unity.VisualScripting;
using UnityEngine;

public class FoodDrop : Drop
{
    [SerializeField] int foodPoints;

    public override void AddToInventory()
    {
        Debug.Log("Food Drop picked");
        InventoryManager.Instance.AddItem(GetFoodDropData(), out bool sucess);

        if (sucess)
            Destroy(gameObject);
    }
    public FoodDropData GetFoodDropData()
    {
        return new FoodDropData(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory, foodPoints);
    }

    public override DropData GetDropData()
    {
        return GetFoodDropData();
    }
}
