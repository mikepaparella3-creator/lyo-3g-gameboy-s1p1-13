using UnityEngine;

public class BarsManager : MonoBehaviour
{
    [SerializeField] Bar healthBar, hungerBar, thirstBar;
    public Bar HealthBar => healthBar;
    public Bar HungerBar => hungerBar;
    public Bar ThirstBar => thirstBar;

    static BarsManager instance;
    public static BarsManager Instance => instance;

    private void Awake()
    {
        instance = this;
    }
}
