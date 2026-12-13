using UnityEngine;

public class MainPlayer : MonoBehaviour
{
    GameObject player;
    Player playerController;
    public GameObject Player => player;
    public Player PlayerController => playerController;

    static MainPlayer instance;
    public static MainPlayer Instance => instance;

    private void Awake()
    {
        instance = this;
    }
    public void SetMainPlayer(GameObject player)
    {
        this.player = player;
        playerController = player.GetComponent<Player>();
    }
}
