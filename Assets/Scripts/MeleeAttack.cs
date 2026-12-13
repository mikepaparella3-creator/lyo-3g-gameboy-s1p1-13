using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;

public class MeleeAttack : MonoBehaviour
{
    [SerializeField] Animator animator;
    [SerializeField] InputActionReference _attackInput;
    [SerializeField] MeleeHitboxesManager meleeHitboxesManager;
    [SerializeField] PlayerHealth playerHealth;
    [SerializeField] float attackRate;

    bool canAttack = true;
    bool isAttacking = false;

    private void Update()
    {
        if (playerHealth.IsDead)
        {
            enabled = false;
            return;
        }

        if (_attackInput.action.WasPressedThisFrame() && !InventoryManager.Instance.IsInventoryAlreadyOpened() && canAttack)
        {
            StartCoroutine(Attack());
        }
    }

    public void Init(int damage, float attackRate, ToolType toolType)
    {
        meleeHitboxesManager.Init(damage, toolType);
        this.attackRate = attackRate;
    }

    IEnumerator WaitForCooldown()
    {
        canAttack = false;
        yield return new WaitForSeconds(attackRate);
        canAttack = true;
    }

    IEnumerator Attack()
    {
        canAttack = false;
        animator.SetTrigger("Attack");

        yield return new WaitForSeconds(attackRate);

        canAttack = true;
    }

    public void SetIsAttacking(bool value)
    {
        isAttacking = value;
    }
}
