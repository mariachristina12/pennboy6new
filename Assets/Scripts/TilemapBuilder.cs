using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapBuilder : MonoBehaviour
{
    public Tilemap walls;
    public TileBase wallTile;
    public Tilemap floor;
    public TileBase floorTile;

    void Awake()
    {
        if (walls == null) {
            walls = GetComponent<Tilemap>();
        }

        // Auto-assign the wall tile from Resources if none provided
        if (wallTile == null) 
        {
            wallTile = Resources.Load<TileBase>("Art/Tiles/SecondTile");
        }

        if (floorTile == null) 
        {
            floorTile = Resources.Load<TileBase>("Art/Tiles/FirstTile");
        }
    }


    public void BuildFromArray(int[,] map, Vector3Int originCell)
    {
        Debug.Log($"Building tilemap at runtime with size {map.GetLength(0)}x{map.GetLength(1)}");
        int height = map.GetLength(0), width = map.GetLength(1);

        walls.ClearAllTiles();
        floor.ClearAllTiles();

        for (int row = 0; row < height; row++)
        for (int col = 0; col < width; col++)
        {
            //Unity's y-axis increases upwards but arrays increase downwards
            //This will make it match visually
            int y = originCell.y + (height - 1 - row);
            int x = originCell.x + col;
            var cell = new Vector3Int(x, y, 0);

            floor.SetTile(cell, floorTile);

            if (map[row, col] == 1)
            {
                walls.SetTile(cell, wallTile);
            }
        }
    }
}
