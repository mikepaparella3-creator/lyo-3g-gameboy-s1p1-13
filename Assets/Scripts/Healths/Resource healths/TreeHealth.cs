using UnityEngine;

public class TreeHealth : ResourceHealth
{
    [SerializeField] Animator animator;
    [SerializeField] TreeFall treeFall;
    [SerializeField] EntityInventory entityInventory;
    [SerializeField] GameObjectVanish gameObjectVanish;

    protected override void OnHit()
    {
        animator.SetTrigger("Hit");
    }

    protected override void OnDeath()
    {
        treeFall.Fall();
        entityInventory.DropAllItems();
        gameObjectVanish.StartVanish();
        gameObject.layer = 8;
    }
}
