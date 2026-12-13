using System.Collections;
using UnityEngine;

public class AgressiveAnimalBrain : AnimalBrain
{
    [SerializeField] Collider mainCollider;
    [SerializeField] AnimalAttackTrigger animalAttackTrigger;
    [SerializeField] Transform forwardPoint;
    [SerializeField] Transform nearbyPlayer;
    [SerializeField] float attackRange;
    [SerializeField] AgressiveAnimalState currentState;

    private void Start()
    {
        animalAttackTrigger.IgnoreHolderCollider(mainCollider);
        SetState(AgressiveAnimalState.Roaming);
    }
    public void SetNearbyPlayer(Transform nearbyPlayer) => this.nearbyPlayer = nearbyPlayer;

    public void SetState(AgressiveAnimalState agressiveAnimalState)
    {
        animalAttackTrigger.gameObject.SetActive(false);
        currentState = agressiveAnimalState;

        switch (agressiveAnimalState)
        {
            case AgressiveAnimalState.Roaming:
                StopAllCoroutines();
                StartCoroutine(Roaming());
                return;

            case AgressiveAnimalState.Following:
                StopAllCoroutines();
                StartCoroutine(Following());
                return;

            case AgressiveAnimalState.Attacking:
                StopAllCoroutines();
                StartCoroutine(Attacking());
                return;
        }
    }
    IEnumerator Roaming()
    {
        Debug.Log("Is Roaming");
        while (!nearbyPlayer)
        {
            float idleTime = GetIdleTime();
            yield return new WaitForSeconds(idleTime);
            float distance = GetRandomDistance();
            Vector3 direction = GetRandomDirection();
            animalController.AutoMove(direction, AnimalMoovingState.Walking, distance);

            yield return new WaitUntil(() => !animalController.IsAutoMooving);
        }

        animalController.Stop();
        SetState(AgressiveAnimalState.Following);
    }

    IEnumerator Following()
    {
        Debug.Log("Is Following");
        while (nearbyPlayer)
        {
            Vector3 direction = nearbyPlayer.position - transform.position;
            direction.Normalize();

            if(IsInAttackRange())
            {
                SetState(AgressiveAnimalState.Attacking);
                yield break;
            }

            animalController.Move(direction, AnimalMoovingState.Running);          
            yield return null;
        }

        SetState(AgressiveAnimalState.Roaming);
    }

    IEnumerator Attacking()
    {
        Debug.Log("Is Attacking");
        animalAttackTrigger.gameObject.SetActive(true);

        while(IsInAttackRange())
        {
            animalController.Jump();
            yield return new WaitForSeconds(0.2f);
            yield return new WaitUntil(()=> animalController.IsGrounded());
            yield return new WaitForSeconds(0.5f);
        }

        SetState(AgressiveAnimalState.Following);
    }
    bool IsInAttackRange()
    {
        if(!nearbyPlayer)
            return false;

        float distance = Vector3.Distance(transform.position, nearbyPlayer.position);
        return distance < attackRange;
    }

    public override void SetDead()
    {
        base.SetDead();
        animalAttackTrigger.gameObject.SetActive(false);
    }
}

public enum AgressiveAnimalState
{
    Roaming,
    Following,
    Attacking
}
