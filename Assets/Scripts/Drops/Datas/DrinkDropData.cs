using UnityEngine;

public class DrinkDropData : DropData
{
    [SerializeField] int drinkPoints;
    public int DrinkPoints => drinkPoints;

    public DrinkDropData(Sprite icon, string name, string itemId, int quantity, int maxStackQuantity, string folderPath, ItemCategory itemCategory, int drinkPoints)
        : base(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory)
    {
        this.drinkPoints = drinkPoints;
    }

    public DrinkDropData(DrinkDropData other) : base(other)
    {
        drinkPoints = other.drinkPoints;
    }
}
