using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Tilemaps;

public class EnemyBehavior : MonoBehaviour
{
    private Transform player;
    private Rigidbody2D rb;
    private float stopDistance = 0.1f;
    private float moveSpeed = 7.5f;

    // new
    private Tilemap walls;
    private List<Vector3Int> currentPath = new List<Vector3Int>();
    
    public int maxHealth = 4;
    public int health;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        rb = GetComponent<Rigidbody2D>();
        rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        GameObject p = GameObject.FindWithTag("Player");
        if (p != null)
        {
            player = p.transform;
        }
        health = maxHealth;

        GameObject w = GameObject.FindWithTag("Walls");
        if (w != null)
        {
            walls = w.GetComponent<Tilemap>();
        }
    }

    void Update()
    {
        if (player == null || rb == null)
            return;

        if (walls == null)
        {
            Debug.LogWarning("Why is walls null?");
            // fallback: do nothing
            return;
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
            // be overcome by despair
            Debug.LogWarning("Enemy is overcome by despair");
        }
    }

    private void MoveTowards(Vector3 targetWorld)
    {
        Vector2 cur = rb.position;
        Vector2 toTarget = (Vector2)targetWorld - cur;
        float d = toTarget.magnitude;
        if (d < stopDistance) return;

        float step = moveSpeed * Time.deltaTime;
        if (step > d) step = d;  // don’t overshoot past the cell center

        Vector2 dir = toTarget / d;
        Vector2 next = cur + dir * step;
        rb.MovePosition(next);
    }

    // 4-direction BFS on the walls tilemap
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
}
