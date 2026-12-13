using System.Collections;
using UnityEngine;

public class AnimalController : MonoBehaviour
{
    [SerializeField] GameObject attackTrigger;
    [SerializeField] Animator animator;
    [SerializeField] Rigidbody rb;
    [SerializeField] Transform forwardCheckPos, checkGroundPos;
    [SerializeField] float runSpeed, walkSpeed;
    [SerializeField] float jumpForce;
    [SerializeField] float checkForwardObstacleDist = 0.25f;
    [SerializeField] float groundRayDist = 0.25f;

    float currentSpeed = 0;
    float maxSpeed;
    Vector3 direction;
    Coroutine mooveCoroutine;

    bool isMooving = false;
    bool isAutoMooving = false;
    public bool IsMooving => isMooving;
    public bool IsAutoMooving => isAutoMooving;

    private void Awake()
    {
        maxSpeed = runSpeed;
    }

    private void Update()
    {
        UpdateAnimatorValues();

        if (isMooving && AreObstaclesForward())
            Stop();
    }
    private void FixedUpdate()
    {
        Vector3 velocity = direction * currentSpeed;
        velocity.y = rb.linearVelocity.y;

        rb.linearVelocity = velocity;
        transform.LookAt(transform.position + direction);
    }
    public void Move(Vector3 direction, AnimalMoovingState animalMoovingState)
    {
        isMooving = true;

        if (animalMoovingState == AnimalMoovingState.Walking)
            currentSpeed = walkSpeed;

        else
            currentSpeed = runSpeed;

        this.direction = direction.normalized;

    }

    public void AutoMove(Vector3 direction, AnimalMoovingState animalMoovingState, float distance)
    {
        isMooving = true;
        isAutoMooving = true;

        if (animalMoovingState == AnimalMoovingState.Walking)
            currentSpeed = walkSpeed;

        else
            currentSpeed = runSpeed;

        if (mooveCoroutine != null) 
            StopCoroutine(mooveCoroutine);

        mooveCoroutine = StartCoroutine(AutoMoveCo(direction, distance));
    }

    IEnumerator AutoMoveCo(Vector3 direction, float distance)
    {
        while (distance > 0)
        {
            this.direction = direction.normalized;
            distance -= currentSpeed * Time.deltaTime;
            yield return null;
        }

        Stop();
    }

    public void Jump()
    {
        if(IsGrounded())
            rb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);
    }

    public void Stop()
    {
        direction = Vector3.zero;
        currentSpeed = 0;
        isMooving = false;
        isAutoMooving = false;
    }

    void UpdateAnimatorValues()
    {
        float speedRatio = currentSpeed / maxSpeed;

        animator.SetFloat("SpeedRatio", speedRatio);
        
    }
    bool AreObstaclesForward()
    {
        return Physics.Raycast(forwardCheckPos.position, direction, checkForwardObstacleDist);
    }

    public bool IsGrounded()
    {
        return Physics.Raycast(checkGroundPos.position, Vector3.down, groundRayDist);
    }

    public void EnableAttackTrigger(bool value) => attackTrigger.SetActive(value);
}

public enum AnimalMoovingState
{
    Walking,
    Running
}
