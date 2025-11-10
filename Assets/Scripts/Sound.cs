using UnityEngine;

public class Sound : MonoBehaviour
{
    public AudioSource audioSource;
    public PlayerController player;

    private void Awake()
    {
        if (player == null)
        {
            player = GameObject.FindWithTag("Player").GetComponent<PlayerController>();
        }

        player.sound = this;
    }

    public void playSound()
    {
        audioSource.Play();
    }
}