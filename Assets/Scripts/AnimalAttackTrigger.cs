using System.Collections;
using UnityEngine;

public class AnimalAttackTrigger : MonoBehaviour
{
    [SerializeField] Collider selfCollider;
    [SerializeField] int damage;
    [SerializeField] float attackRate;

    public void IgnoreHolderCollider(Collider collider)
    {
        Physics.IgnoreCollision(selfCollider, collider);
    }
    private void OnTriggerStay(Collider other)
    {
        if(other.gameObject.TryGetComponent(out EntityHealth entityHealth))
        {
            entityHealth.Damage(damage);

            if(gameObject.activeSelf)
                StartCoroutine(TemporarlyIgnoreCollisions(other, attackRate));
        }
    }

    IEnumerator TemporarlyIgnoreCollisions(Collider other, float delay)
    {
        Physics.IgnoreCollision(selfCollider, other);
        yield return new WaitForSeconds(delay);
        Physics.IgnoreCollision(selfCollider, other, false);

    }
}
