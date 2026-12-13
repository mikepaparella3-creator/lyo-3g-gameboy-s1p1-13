using UnityEngine;

public class WeaponDropData : DropData
{
    protected int damage;
    protected float attackRate;
    protected RuntimeAnimatorController animatorController;

    public int Damage => damage;
    public float AttackRate => attackRate;
    public RuntimeAnimatorController AnimatorController => animatorController;

    public WeaponDropData(Sprite icon, string name, string itemId, int quantity, int maxStackQuantity, string folderPath, ItemCategory itemCategory, int damage, float attackRate, RuntimeAnimatorController animatorController): base(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory)
    {
        this.damage = damage;
        this.attackRate = attackRate;
        this.animatorController = animatorController;
    }

    public WeaponDropData(WeaponDropData other): base(other)
    {
        damage = other.damage;
        attackRate = other.attackRate;
        animatorController = other.animatorController;
    }
}
