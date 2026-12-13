using UnityEngine;

public class AnimalBrain : MonoBehaviour
{
    [SerializeField] protected AnimalController animalController;
    [SerializeField] protected Animator animator;
    [SerializeField] protected float minRoamDist, maxRoamDist;
    [SerializeField] protected float minIdleTime, maxIdleTime;

    protected bool isDead = false;

    public virtual void SetDead()
    {
        isDead = true;
        animalController.Stop();
        animator.SetBool("IsDead", true);
        StopAllCoroutines();
    }

    protected Vector3 GetRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        return new Vector3(
            Mathf.Cos(angle),
            0f,
            Mathf.Sin(angle)
        );
    }

    protected float GetIdleTime() => Random.Range(minIdleTime, maxIdleTime);
    protected float GetRandomDistance()
    {
        return Random.Range(minRoamDist, maxRoamDist);
    }
}
