using Unity.VisualScripting;
using UnityEngine;

public class FoodDropData : DropData
{
    int foodPoints;
    public int FoodPoints => foodPoints;

    public FoodDropData(Sprite icon, string name, string itemId, int quantity, int maxStackQuantity, string folderPath, ItemCategory itemCategory, int foodPoints) 
        : base(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory)
    {
        this.foodPoints = foodPoints;
    }
}
