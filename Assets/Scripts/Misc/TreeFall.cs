using UnityEngine;

public class TreeFall : MonoBehaviour
{
    [SerializeField] Rigidbody rb;
    [SerializeField] float torqueForce;
    
    public void Fall()
    {
        rb.isKinematic = false;
        Vector3 pushDirection = Utility.GetRandomDirection();
        pushDirection.y = 0.5f;

        rb.AddForce(pushDirection * torqueForce);
    }
}
