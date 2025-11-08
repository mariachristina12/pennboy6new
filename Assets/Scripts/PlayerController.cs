using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // movement speed in units per second
    private Rigidbody2D rb;

    public int maxHealth = 4;
    public int health;

    public Health healthUI;
    public PlaySoundOnSpace sound;

    public GameObject gameOverText;

    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;

    }

    void FixedUpdate()
    {
        // Read movement input from arrow keys
        float horizontal = 0f;
        float vertical = 0f;

        if (Keyboard.current.leftArrowKey.isPressed)
            horizontal = -1f;
        else if (Keyboard.current.rightArrowKey.isPressed)
            horizontal = 1f;

        if (Keyboard.current.upArrowKey.isPressed)
            vertical = 1f;
        else if (Keyboard.current.downArrowKey.isPressed)
            vertical = -1f;

        Vector2 direction = new Vector2(horizontal, vertical).normalized;
        Vector2 newPosition = rb.position + direction * moveSpeed * Time.fixedDeltaTime;

        rb.MovePosition(newPosition);


        // temp testing health change
        if (Keyboard.current.aKey.wasPressedThisFrame)
        {
            changeHealth(-1);
        } else if (Keyboard.current.dKey.wasPressedThisFrame)
        {
            changeHealth(1);
        }


    }

    void changeHealth(int amount)
    {
        health = Mathf.Clamp(health + amount, 0, maxHealth);
        healthUI.UpdateHearts(health);

    }

    private float lastDamageTime;
    public float damageCooldown = 1f;

    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Enemy") && Time.time - lastDamageTime > damageCooldown)
        //if (collision.gameObject.CompareTag("Enemy"))
            {
                Debug.Log("hello");
            sound.playSound();
            changeHealth(-1);
            lastDamageTime = Time.time;

            if (health <= 0)
            {
                Debug.Log("Game Over!");
                gameOverText.SetActive(true); // show the Game Over UI
                this.enabled = false;
            }
        }
    }




}
