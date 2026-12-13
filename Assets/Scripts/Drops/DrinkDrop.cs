using UnityEngine;

public class DrinkDrop : Drop
{
    [SerializeField] int drinkPoints;

    public override void AddToInventory()
    {
        Debug.Log("Food Drop picked");
        InventoryManager.Instance.AddItem(GetDrinkDropData(), out bool sucess);

        if (sucess)
            Destroy(gameObject);
    }

    public DrinkDropData GetDrinkDropData()
    {
        return new DrinkDropData(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory, drinkPoints);
    }

    public override DropData GetDropData()
    {
        return GetDrinkDropData();
    }
}
