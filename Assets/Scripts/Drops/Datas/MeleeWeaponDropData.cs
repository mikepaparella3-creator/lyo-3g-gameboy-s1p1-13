using UnityEngine;

public class MeleeWeaponDropData : WeaponDropData
{
    [SerializeField] ToolType toolType;
    public ToolType GetToolType => toolType;

    public MeleeWeaponDropData(Sprite icon, string name, string itemId,
        int quantity, int maxStackQuantity, string folderPath,
        ItemCategory itemCategory, int damage, float attackRate,
        RuntimeAnimatorController animatorController, ToolType toolType = ToolType.None) : base(icon, name, itemId, quantity, maxStackQuantity, folderPath, itemCategory, damage, attackRate, animatorController)
    {
        this.toolType = toolType;
    }

    public MeleeWeaponDropData(MeleeWeaponDropData other) : base(other)
    {
        toolType = other.toolType;
    }


}
