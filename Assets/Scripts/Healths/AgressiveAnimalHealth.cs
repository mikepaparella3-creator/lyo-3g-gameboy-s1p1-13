using UnityEngine;

public class AgressiveAnimalHealth : EntityHealth
{
    [SerializeField] AgressiveAnimalBrain animalBrain;
    [SerializeField] EntityInventory inventory;

    protected override void OnHit()
    {

    }
    protected override void OnDeath()
    {
        animalBrain.SetDead();
        inventory.DropAllItems();
    }
}
