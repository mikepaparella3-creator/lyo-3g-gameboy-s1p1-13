using ithappy.Animals_FREE;
using System.Collections;
using UnityEngine;

public class PacificAnimalBrain : AnimalBrain
{
    void Start()
    {
        SetState(PacificAnimalState.Roaming);
        StartCoroutine(Roaming());
    }

    public void SetState(PacificAnimalState pacificAnimalState)
    {
        switch(pacificAnimalState)
        {
            case PacificAnimalState.Roaming:
                StopAllCoroutines();
                StartCoroutine(Roaming());
                return;

            case PacificAnimalState.Running:
                StopAllCoroutines();
                StartCoroutine(Running());
                return;
        }
    }

    IEnumerator Roaming()
    {
        while (true)
        {
            float idleTime = GetIdleTime();
            yield return new WaitForSeconds(idleTime);
            float distance = GetRandomDistance();
            Vector3 direction = GetRandomDirection();
            animalController.AutoMove(direction, AnimalMoovingState.Walking, distance);

            yield return new WaitUntil(() => !animalController.IsAutoMooving);
        }
    }

    IEnumerator Running()
    {
        while (true)
        {
            float distance = GetRandomDistance();
            Vector3 direction = GetRandomDirection();
            animalController.AutoMove(direction, AnimalMoovingState.Running, distance);

            yield return new WaitUntil(() => !animalController.IsAutoMooving);
        }
    }
}

public enum PacificAnimalState
{
    Roaming,
    Running
}
