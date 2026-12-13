using UnityEngine;

public class FireArmDrop : WeaponDrop
{
    [SerializeField] string ammoItemId;

    public override void AddToInventory()
    {
        Debug.Log("Drop picked");
        InventoryManager.Instance.AddItem(GetFireArmDropData(), out bool sucess);

        if (sucess)
            Destroy(gameObject);
    }

    public FireArmDropData GetFireArmDropData()
    {
        return new FireArmDropData(icon, gameObject.name, itemId, quantity, maxStackQuantity, folderPath, itemCategory, damage, attackRate, animatorController, ammoItemId);
    }

    public override DropData GetDropData()
    {
        return GetFireArmDropData();
    }
}
