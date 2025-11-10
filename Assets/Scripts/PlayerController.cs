using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    public float moveSpeed = 5f; // movement speed in units per second
    private Rigidbody2D rb;

    public int maxHealth = 4;
    public int health;

    public Health healthUI;
    public Sound sound;

    public GameObject gameOverText;

    public Knife knife;
    private bool facingRight = true;

    public float knifeOffsetX = 0.03f; // distance from player center


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        health = maxHealth;
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        knife.gameObject.SetActive(false);
    }

    private void Update()
    {
        float moveX = Input.GetAxisRaw("Horizontal");
        rb.linearVelocity = new Vector2(moveX * moveSpeed, rb.linearVelocity.y);
        // flip facing direction
        if (moveX > 0) facingRight = true;
        else if (moveX < 0) facingRight = false;

        // flip player normally
        GetComponent<SpriteRenderer>().flipX = facingRight;

        // flip knife sprite based on facing
        knife.GetComponent<SpriteRenderer>().flipX = !facingRight;

        // adjust knife position offset
        Vector3 knifePos = knife.transform.localPosition;
        knifePos.x = facingRight ? Mathf.Abs(knifeOffsetX) : -Mathf.Abs(knifeOffsetX);
        knife.transform.localPosition = knifePos;

        // trigger attack
        if (Input.GetKeyDown(KeyCode.Space))
        {
            knife.gameObject.SetActive(true);
            knife.StartAttack(facingRight);
        }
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
            sound.playSound();
            changeHealth(-1);
            lastDamageTime = Time.time;

            if (health <= 0)
            {
                gameOverText.SetActive(true); // show the Game Over UI
                this.enabled = false;         // disable player
            }
        }
    }


}
