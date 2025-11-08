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

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            audioSource.Play();
        }
    }

    public void playSound()
    {
        audioSource.Play();
    }
}