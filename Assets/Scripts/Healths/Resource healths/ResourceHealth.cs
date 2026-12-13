using UnityEngine;

public class ResourceHealth : MonoBehaviour
{
    [SerializeField] protected int maxHealth;
    protected int health;
    [SerializeField] protected ToolType rightTool;
    public ToolType RightTool => rightTool;

    protected bool isDead;
    public bool IsDead => isDead;

    private void Awake()
    {
        health = maxHealth;
    }

    public virtual void Damage(int hp, ToolType usedTool)
    {
        if (isDead || usedTool != rightTool)
            return;

        health -= hp;
        Debug.Log("Damaged: " + hp + " remaining health: " + health);

        OnHit();

        if (health <= 0)
        {
            isDead = true;
            OnDeath();
        }

    }

    protected virtual void OnHit()
    {

    }

    protected virtual void OnDeath()
    {

    }
}
