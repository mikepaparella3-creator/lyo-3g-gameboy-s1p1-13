using UnityEngine;

public class WeaponDrop : Drop
{
    [SerializeField] protected int damage;
    [SerializeField] protected float attackRate;
    [SerializeField] protected RuntimeAnimatorController animatorController;
}
