using UnityEngine;

public class PlayerDetector : MonoBehaviour
{
    [SerializeField] AgressiveAnimalBrain agressiveAnimalBrain;

    SphereCollider selfCollider;
    private void Awake()
    {
        selfCollider = GetComponent<SphereCollider>();
    }
    public void SetRadius(float radius)
    {
        selfCollider.radius = radius;
    }

    private void OnTriggerEnter(Collider other)
    {
        agressiveAnimalBrain.SetNearbyPlayer(other.transform);
    }
}
