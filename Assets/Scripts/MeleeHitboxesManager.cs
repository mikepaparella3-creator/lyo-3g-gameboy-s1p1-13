using UnityEngine;

public class MeleeHitboxesManager : MonoBehaviour
{
    [SerializeField] Transform boneParent;
    [SerializeField] MeleeHitbox[] meleeHitboxes;
    [SerializeField] Collider holderCollider;

    private void Start()
    {
        IgnoreCollisionsWith(holderCollider);
    }

    void RetrieveMeleeHitBoxes()
    {
        meleeHitboxes = boneParent.GetComponentsInChildren<MeleeHitbox>(true);
    }

    public void SetDamage(int damage)
    {
        foreach(MeleeHitbox meleeHitbox in meleeHitboxes)
        {
            if (meleeHitbox)
                meleeHitbox.SetDamage(damage);
        }
    }

    public void Init(int damage, ToolType toolType)
    {
        foreach (MeleeHitbox meleeHitbox in meleeHitboxes)
        {
            if (meleeHitbox)
            {
                meleeHitbox.SetDamage(damage);
                meleeHitbox.SetToolType(toolType);
            }
        }
    }

    public void IgnoreCollisionsWith(Collider collider)
    {
        foreach (MeleeHitbox meleeHitbox in meleeHitboxes)
        {
            if (meleeHitbox)
                meleeHitbox.IgnoreCollision(collider);
        }
    }
}
