using UnityEngine;
using UnityEngine.Tilemaps;
using System.Collections.Generic;

public class SpawnSimple : MonoBehaviour
{
    [Header("Assign in Inspector (drag from Hierarchy)")]
    public Tilemap walls;   // the Tilemap that has wall tiles (with collider)
    public Tilemap floor;   // optional: a Tilemap that has floor/ground tiles

    [Header("Bounds to search (leave blank to auto-use walls.bounds)")]
    public bool useWallsBounds = true;
    public BoundsInt manualCellBounds;

    void Start()
    {
        if (walls == null)
        {
            Debug.LogError("SpawnSimple: 'walls' Tilemap not assigned.");
            return;
        }

        if (floor == null)
        {
            Debug.LogError("SpawnSimple: 'floor' Tilemap not assigned.");
            return;
        }

        GameObject player = GameObject.FindGameObjectWithTag("Player");
        if (player == null)
        {
            Debug.LogError("SpawnSimple: No GameObject tagged 'Player' found!");
            return;
        }

        GameObject enemy = GameObject.FindGameObjectWithTag("Enemy");
        if (enemy == null)
        {
            Debug.LogError("SpawnSimple: No GameObject tagged 'Enemy' found!");
            return;
        }

        // Pick a search region in cell space
        BoundsInt area = useWallsBounds
            ? ToCellBounds(walls)
            : manualCellBounds;
        
        Debug.Log("X bounds: " + area.xMin + "-" + area.xMax);
        Debug.Log("Y bounds: " + area.yMin + "-" + area.yMax);

        // Collect all empty cells (no wall tile; optionally require floor tile)
        var empties = new List<Vector3Int>();
        for (int y = area.yMax - 1; y >= area.yMin; y--)
        {
            for (int x = area.xMin; x < area.xMax; x++)
            {
                var c = new Vector3Int(x, y, 0);
                bool blocked = walls.HasTile(c);
                bool goodFloor = (floor == null) || floor.HasTile(c);
                if (!blocked && goodFloor)
                    empties.Add(c);
            }
        }


        if (empties.Count == 0)
        {
            Debug.LogWarning("SpawnSimple: No empty cells found in search area.");
            return;
        }

        // Choose bottom-right empty cell for player
        int playerCellIndex = empties.Count - 1;
        Vector3 playerTarget = delAndGetPosition(empties, null, playerCellIndex);
        Vector3 enemyTarget = delAndGetPosition(empties, playerCellIndex, 0);

        Debug.Log("Player target vector position:" + playerTarget);
        Debug.Log("Enemy target vector position:" + enemyTarget);

        // Move player and enemy
        player.transform.position = playerTarget;
        enemy.transform.position = enemyTarget;
    }

    static BoundsInt ToCellBounds(Tilemap map)
    {
        // Use the map's local bounds, converted to cell-coords
        var b = map.cellBounds; // already in cell space for the tilemap
        return b;
    }

    /**
    * If indexToRemove is not null, deletes element at indexToRemove in cells
    * Then returns the element at targetIndex in cells
    */
    Vector3 delAndGetPosition(List<Vector3Int> cells, int? indexToRemove, int targetIndex)
    {
        if (indexToRemove != null)
        {
            cells.RemoveAt(indexToRemove.Value);
        }

        if (targetIndex > cells.Count - 1) {
            targetIndex = cells.Count - 1;
        }

        var cell = cells[targetIndex];
        return floor.GetCellCenterWorld(cell);
    }
}
