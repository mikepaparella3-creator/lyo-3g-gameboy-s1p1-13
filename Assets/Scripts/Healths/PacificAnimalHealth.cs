using UnityEngine;

public class PacificAnimalHealth : EntityHealth
{
    [SerializeField] PacificAnimalBrain animalBrain;
    [SerializeField] EntityInventory inventory;
    [SerializeField] ParticleSystem featherBurst;

    protected override void OnHit()
    {
        featherBurst.Play();
        animalBrain.SetState(PacificAnimalState.Running);
    }
    protected override void OnDeath()
    {
        animalBrain.SetDead();
        inventory.DropAllItems();
    }
}