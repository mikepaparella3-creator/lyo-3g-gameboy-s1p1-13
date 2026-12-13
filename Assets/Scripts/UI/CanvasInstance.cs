using UnityEngine;

public class CanvasInstance : MonoBehaviour
{
    public static CanvasInstance Instance;
    [SerializeField] Canvas canvas;

    public Canvas GetCanvas => canvas;

    private void Awake()
    {
        Instance = this;
    }
}
