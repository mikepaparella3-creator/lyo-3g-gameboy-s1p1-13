using UnityEngine;

public class UIElementsManager : MonoBehaviour
{
    [SerializeField] GameObject crossHair;
    static UIElementsManager instance;
    public static UIElementsManager Instance => instance;

    private void Awake()
    {
        instance = this;
    }

    public void EnableCrossHair(bool value) => crossHair.SetActive(value);
}
