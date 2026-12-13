using UnityEngine;

public class MeleeAttackRelay : MonoBehaviour
{
    [SerializeField] MeleeAttack meleeAttack;
    public void SetIsAttacking(int value)
    {
        meleeAttack.SetIsAttacking(value == 1);
    }
}
