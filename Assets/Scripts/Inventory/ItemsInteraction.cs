using UnityEngine;

public class ItemsInteraction : MonoBehaviour
{
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] HungerManager hungerManager;
    [SerializeField] ThirstManager thirstManager;


    public void ProcessItemFromInventorySlot(InventorySlot inventorySlot)
    {
        if(inventorySlot == null)
        {
            Debug.LogError("Inventory slot is null");
            return;
        }

        ProcessItem(inventorySlot.StoredDrop, out bool processed);

        if(processed)
            inventorySlot.DecreaseCurrentItem(1);
    }
    public void ProcessItem(DropData dropData,out bool processed)
    {
        processed = false;

        if (dropData == null)
        {
            return;
        }

        switch(dropData)
        {
            case FoodDropData foodDropData:
                hungerManager.AddPoints(foodDropData.FoodPoints);
                processed = true;
                break;

            case DrinkDropData drinkDropData:
                thirstManager.AddPoints(drinkDropData.DrinkPoints);
                processed = true;
                break;
        }
    }
}
