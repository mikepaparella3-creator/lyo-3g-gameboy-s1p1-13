using UnityEngine;

public class MeleeHitbox : MonoBehaviour
{
    [SerializeField] int damage;
    [SerializeField] Collider selfCollider;
    [SerializeField] ToolType toolType;

    public void SetDamage(int damage)
    {
        this.damage = damage;
    }

    public void SetToolType(ToolType toolType)
    {
        this.toolType = toolType;
    }

    public void IgnoreCollision(Collider collider)
    {
        Physics.IgnoreCollision(selfCollider, collider);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out EntityHealth entityHealth))
        {
            entityHealth.Damage(damage);
        }

        if (other.TryGetComponent(out ResourceHealth resourceHealth))
        {
            resourceHealth.Damage(damage, toolType);
        }

    }
}

public enum ToolType
{
    None,
    Axe
}
