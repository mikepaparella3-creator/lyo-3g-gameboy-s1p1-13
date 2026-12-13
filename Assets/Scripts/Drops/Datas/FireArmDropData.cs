using UnityEngine;

public class FireArmDropData : WeaponDropData
{
    protected string ammoItemId;
    public string AmmoItemId => ammoItemId;

    public FireArmDropData(Sprite icon, string name, string itemId, 
        int quantity, int maxStackQuantity, string folderPath, 
        ItemCategory itemCategory, int damage, float attackRate, 
        RuntimeAnimatorController animatorController, string ammoItemId) :base(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory, damage, attackRate, animatorController)
    {
        this.ammoItemId = ammoItemId;
    }

    public FireArmDropData(FireArmDropData other):base(other)
    {
        other.ammoItemId = ammoItemId;
    }

}
