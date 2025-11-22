using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;
using TMPro;

public class EnemyBehavior : MonoBehaviour
{
    // for general movement
    private Rigidbody2D rb;
    private float stopDistance = 0.1f;
    [SerializeField] private float moveSpeed = 4.5f;

    // for movement towards player
    private Transform player;
    private Tilemap walls;
    private List<Vector3Int> currentPath = new List<Vector3Int>();

    // health mechanics
    [SerializeField] private int maxHealth = 4;  // set in Inspector per prefab
    private int currentHealth;

    private bool isKnockedBack = false;
    private float knockbackTimer = 0f;
    private float knockbackDuration = 0.3f; // tweak as needed


    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }

        GameObject w = GameObject.FindWithTag("Walls");
        if (w != null)
        {
            walls = w.GetComponent<Tilemap>();
        }
        currentHealth = maxHealth;

    }

    // Call this when taking damage
    public void TakeDamage(int amount, Vector2 knockback)
    {
        Debug.Log("enemy hurt: " + currentHealth);
        currentHealth -= amount;
        if (currentHealth <= 0)
        {
            Debug.Log("enemy dead");
            Die();
        }

        // Apply knockback
        Rigidbody2D rb = GetComponent<Rigidbody2D>();
        if (rb != null)
        {
            rb.linearVelocity = knockback;
            isKnockedBack = true;
            knockbackTimer = knockbackDuration;
        }

    }

    public int getHealth()
    {
        return currentHealth;
    }

    private void Die()
    {
        // Destroy the enemy object
        Destroy(gameObject);

    }

    void Update()
    {
        if (player == null || rb == null)
            return;

        if (walls == null)
        {
            // fallback
            return;
        }

        if (isKnockedBack)
        {
            knockbackTimer -= Time.deltaTime;
            if (knockbackTimer <= 0f)
            {
                isKnockedBack = false;
            }
            else
            {
                return; // skip normal movement while in knockback
            }
        }


        // convert to grid
        Vector3Int enemyCell = walls.WorldToCell(rb.position);
        Vector3Int playerCell = walls.WorldToCell(player.position);

        // no need to move if super close
        float distToPlayer = Vector2.Distance(rb.position, player.position);
        if (distToPlayer <= stopDistance)
            return;

        // (re)compute path every frame — fine for tiny grids
        currentPath = BFS(enemyCell, playerCell);

        if (currentPath.Count > 1)
        {
            // path[0] is our cell, path[1] is next step
            Vector3Int nextCell = currentPath[1];
            Vector3 targetWorld = walls.GetCellCenterWorld(nextCell);
            MoveTowards(targetWorld);
        }
        else
        {
            // no path found -> just don't move
        }
    }

    private void MoveTowards(Vector3 targetWorld)
    {
        Vector2 cur = rb.position;
        Vector2 toTarget = (Vector2)targetWorld - cur;
        float d = toTarget.magnitude;
        //if (d < 0.01f) return;

        Vector2 dir = toTarget / d;
        Vector2 next = cur + dir * moveSpeed * Time.deltaTime;
        rb.MovePosition(next);
    }

    // 4-direction BFS on the walls tilemap; walkable = !walls.HasTile
    private List<Vector3Int> BFS(Vector3Int start, Vector3Int goal)
    {
        var path = new List<Vector3Int>();

        if (start == goal)
        {
            path.Add(start);
            return path;
        }

        BoundsInt bounds = walls.cellBounds;
        var q = new Queue<Vector3Int>();
        var visited = new HashSet<Vector3Int>();
        var cameFrom = new Dictionary<Vector3Int, Vector3Int>();

        q.Enqueue(start);
        visited.Add(start);

        Vector3Int[] dirs = new Vector3Int[]
        {
            new Vector3Int(1, 0, 0),
            new Vector3Int(-1, 0, 0),
            new Vector3Int(0, 1, 0),
            new Vector3Int(0, -1, 0),
        };

        while (q.Count > 0)
        {
            var cur = q.Dequeue();
            if (cur == goal)
                break;

            foreach (var d in dirs)
            {
                var nxt = cur + d;

                // stay inside tilemap bounds
                if (!bounds.Contains(nxt))
                    continue;

                // blocked if there's a wall tile
                if (walls.HasTile(nxt))
                    continue;

                if (visited.Contains(nxt))
                    continue;

                visited.Add(nxt);
                q.Enqueue(nxt);
                cameFrom[nxt] = cur;
            }
        }

        // goal unreachable
        if (!visited.Contains(goal))
            return path;

        // reconstruct
        var curCell = goal;
        path.Add(curCell);
        while (curCell != start)
        {
            curCell = cameFrom[curCell];
            path.Add(curCell);
        }
        path.Reverse();
        return path;
    }


    void projectTowards(float timeInterval)
    {
        if (player == null) return;

        Vector2 enemyPos = rb.position;
        Vector2 toPlayer = (Vector2)player.position - enemyPos;
        float dist = toPlayer.magnitude;

        if (dist <= stopDistance || dist <= Mathf.Epsilon) return;

        Vector2 dir = toPlayer / dist;
        Vector2 next = enemyPos + dir * moveSpeed * timeInterval;
        rb.MovePosition(next);
    }
}
