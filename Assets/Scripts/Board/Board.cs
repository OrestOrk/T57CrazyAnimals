using UnityEngine;

public class Board : MonoBehaviour
{
    public int Width = 7;
    public int Height = 9;

    public Tile[,] Tiles;

    public void Init(Tile[,] tiles)
    {
        Tiles = tiles;
    }

    public Tile GetTile(Vector2Int pos)
    {
        return Tiles[pos.x, pos.y];
    }

    public bool IsInside(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < Width &&
               pos.y >= 0 && pos.y < Height;
    }

    public void ClearHighlights()
    {
        foreach (var tile in Tiles)
        {
            tile.Highlight(false);
        }
    }
}