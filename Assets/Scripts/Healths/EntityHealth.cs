using UnityEngine;

public class EntityHealth : MonoBehaviour
{
    [SerializeField] protected int maxHealth;
    protected int health;

    protected bool isDead;
    public bool IsDead => isDead;

    private void Awake()
    {
        health = maxHealth;
    }

    public virtual void Damage(int hp)
    {
        if (isDead)
            return;

        health -= hp;
        Debug.Log("Damaged: " + hp + " remaining health: " + health);

        OnHit();

        if(health <= 0)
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
