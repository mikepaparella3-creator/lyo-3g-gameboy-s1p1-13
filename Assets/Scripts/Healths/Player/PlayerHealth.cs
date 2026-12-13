using UnityEngine;

public class PlayerHealth : EntityHealth
{
    [SerializeField] Animator animator;
    public override void Damage(int hp)
    {
        base.Damage(hp);
        BarsManager.Instance.HealthBar.UpdateBar((float)health / maxHealth);
    }

    protected override void OnDeath()
    {
        animator.Play("Dead", 0);
        animator.Play("Dead", 1);
    }
}
