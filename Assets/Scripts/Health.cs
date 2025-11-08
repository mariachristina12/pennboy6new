using UnityEngine;

public class Health : MonoBehaviour
{

    public GameObject Health1;
    public GameObject Health2;
    public GameObject Health3;
    public GameObject Health4;

    public PlayerController player;

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }

        player.healthUI = this;
    }

    public void UpdateHearts(int health)
    {
        Debug.Log("health: " + health);
        Health1.SetActive(health >= 1);
        Health2.SetActive(health >= 2);
        Health3.SetActive(health >= 3);
        Health4.SetActive(health >= 4);
    }


}