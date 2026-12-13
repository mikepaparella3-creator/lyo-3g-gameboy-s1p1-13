using UnityEngine;

public class MeleeWeaponDrop : WeaponDrop
{
    [SerializeField] ToolType toolType;

    public MeleeWeaponDropData GetMeleeWeaponDropData()
    {
        return new MeleeWeaponDropData(icon, gameObject.name, itemId, quantity, maxStackQuantity, folderPath, itemCategory, damage, attackRate, animatorController, toolType);
    }

    public override DropData GetDropData()
    {
        return GetMeleeWeaponDropData();
    }
}
