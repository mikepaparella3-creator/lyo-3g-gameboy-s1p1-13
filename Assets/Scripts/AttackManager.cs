using UnityEngine;

public class AttackManager : MonoBehaviour
{
    [SerializeField] MeleeAttack meleeAttack;
    [SerializeField] Gun gun;
    [SerializeField] DisarmedStats disarmedStats;

    public void SetDisarmed()
    {
        EnableMelee();
        meleeAttack.Init(disarmedStats.Damage, disarmedStats.AttackRate, ToolType.None);
        Debug.Log("Setted disarmed, damage: " + disarmedStats.Damage + " attackrate: " + disarmedStats.AttackRate);
    }
    public void EnableMelee()
    {
        meleeAttack.gameObject.SetActive(true);
        gun.gameObject.SetActive(false);
    }

    public void EnableFireArm()
    {
        meleeAttack.gameObject.SetActive(false);
        gun.gameObject.SetActive(true);
    }

    public void InitMelee(MeleeWeaponDropData meleeWeaponDropData)
    {
        meleeAttack.Init(meleeWeaponDropData.Damage, meleeWeaponDropData.AttackRate, meleeWeaponDropData.GetToolType);
    }

    public void InitFireArm(FireArmDropData fireArmDropData)
    {
        gun.Init(fireArmDropData.Damage, fireArmDropData.AttackRate);
    }
}
