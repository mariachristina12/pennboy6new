using UnityEngine;

public class EnemyBehavior : MonoBehaviour
{
    private Transform player;
    private Rigidbody2D rb;
    private float stopDistance = 0.1f;
    private float moveSpeed = 2.5f;

    // health mechanics
    [SerializeField] private int maxHealth = 10;  // set in Inspector per prefab
    private int currentHealth;


    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null) {
            player = p.transform;
        }
        currentHealth = maxHealth;
    }

    // Call this when the enemy takes damage
    public void TakeDamage(int amount)
    {
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Die();
        }
    }

    private void Die()
    {
        // Destroy the enemy object
        Destroy(gameObject);
    }

    void FixedUpdate()
    {
        if (player == null) return;

        Vector2 enemyPos = rb.position;
        Vector2 toPlayer = (Vector2)player.position - enemyPos;
        float dist = toPlayer.magnitude;

        if (dist <= stopDistance || dist <= Mathf.Epsilon) return;

        Vector2 dir = toPlayer / dist;
        Vector2 next = enemyPos + dir * moveSpeed * Time.fixedDeltaTime;
        rb.MovePosition(next);
    }
}
