using UnityEngine;

public class Bullet : MonoBehaviour
{
    [SerializeField] LayerMask layerMask;
    [SerializeField] Rigidbody rb;
    [SerializeField] float speed;
    [SerializeField] float range;
    [SerializeField] int damage;
    Vector3 direction;

    bool hasHit = false;
    float traveledDistance = 0;

    public void Shoot(int damage, Vector3 direction)
    {
        Shoot(range, damage, direction);
    }

    public void Shoot(float range, int damage, Vector3 direction)
    {
        this.range = range;
        this.direction = direction;

        Collider pointBlankCol = GetNearestPointBlankCollider();

        if (pointBlankCol)
        {
            Debug.Log("Bullet collided with: " + pointBlankCol.name + " in start");
            speed = 0;
            Destroy(gameObject);
            return;
        }

        float distance = speed * Time.unscaledDeltaTime;

        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, distance, layerMask))
        {
            rb.position = hit.point;
            speed = 0;

            if (hit.collider.TryGetComponent(out EntityHealth entityHealth))
            {
                entityHealth.Damage(damage);

            }

            Debug.Log("Bullet collided with: " + hit.collider.name + " in start");
            Destroy(gameObject);
            return;
        }


    }

    private void Update()
    {
        if (hasHit)
            return;

        float deltaMoove = speed * Time.unscaledDeltaTime;

        transform.position += direction * deltaMoove;
        float distance = deltaMoove;

        traveledDistance += distance;

        if(traveledDistance >= range)
        {
            Destroy(gameObject);
            return;
        }

        Collider pointBlankCol = GetNearestPointBlankCollider();

        if (pointBlankCol)
        {
            speed = 0;

            Vector3 normal = (transform.position - pointBlankCol.transform.position).normalized;

            if (pointBlankCol.TryGetComponent(out EntityHealth entityHealth))
            {
                entityHealth.Damage(damage);
            }

            Debug.Log("Bullet collided with: " + pointBlankCol.name + " in update");
            Destroy(gameObject);
            return;
        }

        if (Physics.Raycast(transform.position, direction, out RaycastHit hit, distance, layerMask))
        {
            rb.position = hit.point;
            speed = 0;

            if (hit.collider.TryGetComponent(out EntityHealth entityHealth))
            {
                entityHealth.Damage(damage);

            }

            Debug.Log("Bullet collided with: " + hit.collider.name + " in update");
            Destroy(gameObject);
        }
    }

    protected Collider GetNearestPointBlankCollider()
    {
        Collider[] colliders = Physics.OverlapSphere(transform.position, 0.1f, layerMask);

        float minDistance = Mathf.Infinity;
        Collider nearestCollider = null;

        foreach (Collider col in colliders)
        {
            float distance = Vector3.Distance(transform.position, col.transform.position);

            if (distance < minDistance)
            {
                minDistance = distance;
                nearestCollider = col;
            }
        }

        return nearestCollider;
    }

    private void OnDestroy()
    {
        hasHit = true;
    }
}
