using UnityEngine;

public class DropTrigger : MonoBehaviour
{
    [SerializeField] Drop drop;

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.CompareTag("Player"))
        {
            drop.AddToInventory();
        }
    }
}
