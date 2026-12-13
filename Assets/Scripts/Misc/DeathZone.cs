using UnityEngine;

public class DeathZone : MonoBehaviour
{
    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.TryGetComponent(out EntityHealth entityHealth))
            entityHealth.Damage(999999);

        else
            Destroy(gameObject);
    }
}
