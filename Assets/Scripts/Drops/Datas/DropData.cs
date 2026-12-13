using System.Text.RegularExpressions;
using UnityEngine;

public class DropData
{
    protected Sprite icon;
    protected string itemName;
    protected string itemId;
    protected int quantity;
    protected int maxStackQuantity;
    protected string folderPath;
    protected GameObject prefabReference;
    protected ItemCategory itemCategory;

    public DropData(Sprite icon, string name, string itemId, int quantity, int maxStackQuantity, string folderPath, ItemCategory itemCategory)
    {
        this.icon = icon;
        string cleanedName = Regex.Replace(name, @"\s*\([^)]*\)$", "");
        itemName = cleanedName;
        this.itemId = itemId;
        this.quantity = quantity;
        this.maxStackQuantity = maxStackQuantity;
        this.folderPath = folderPath;
        this.itemCategory = itemCategory;

        PrefabReference = Resources.Load(folderPath + cleanedName) as GameObject;
    }

    public DropData(DropData other)
    {
        icon = other.Icon;
        string cleanedName = other.ItemName;
        itemName = cleanedName;
        itemId = other.itemId;
        quantity = other.Quantity;
        maxStackQuantity = other.MaxStackQuantity;
        folderPath = other.folderPath;
        PrefabReference = other.prefabReference;
    }

    public Sprite Icon => icon;
    public string ItemName => itemName;
    public string ItemId => itemId;
    public int Quantity => quantity;
    public int MaxStackQuantity => maxStackQuantity;

    public string FolderPath => folderPath;

    public GameObject PrefabReference
    {
        get { return prefabReference; }
        protected set { prefabReference = value; }
    }

    public bool IsStackFull()
    {
        return quantity >= maxStackQuantity;
    }

    public void SetQuantity(int newQuantity, out int remainingQuantity)
    {
        remainingQuantity = 0;

        if (newQuantity > maxStackQuantity)
        {
            remainingQuantity = newQuantity - maxStackQuantity;
            newQuantity = maxStackQuantity;
        }

        quantity = newQuantity;

    }

    public void DecreaseQuantity(int amount)
    {
        quantity -= amount;

        if (quantity < 0)
            quantity = 0;
    }

    public void IncreaseQuantity(int amount, out int remainingQuantity)
    {
        remainingQuantity = 0;
        quantity += amount;

        if(quantity > maxStackQuantity)
        {
            remainingQuantity = quantity - maxStackQuantity;
        }
    }

    public bool IsStackCompatible(DropData other)
    {
        bool value = itemId == other.itemId;
        return value;
    }

}
