using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LookAtObject : MonoBehaviour
{
    [SerializeField] private Transform player;
    [SerializeField] private bool onlyYAxis = true;

    private void LateUpdate()
    {
        if (player == null)
            return;

        Vector3 direction = player.position - transform.position;

        if (onlyYAxis)
            direction.y = 0f;

        if (direction.sqrMagnitude > 0.0001f)
            transform.rotation = Quaternion.LookRotation(direction);
    }
}
