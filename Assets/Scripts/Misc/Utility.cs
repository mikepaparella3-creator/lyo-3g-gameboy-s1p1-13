using UnityEngine;

public class Utility
{
    public static Vector3 GetRandomDirection()
    {
        float angle = Random.Range(0f, 360f) * Mathf.Deg2Rad;

        return new Vector3(
            Mathf.Cos(angle),
            0f,
            Mathf.Sin(angle)
        );
    }
}
