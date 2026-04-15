using UnityEngine;
using System.Collections.Generic;

public class Board : MonoBehaviour
{
    [Header("Розміри логічного поля")]
    [SerializeField] private int _width = 7;
    [SerializeField] private int _height = 9;

    [Header("Зміщення сітки")]
    [SerializeField] private Vector2Int _boardOffset = new Vector2Int(-3, -4);

     public Tile[] Titles => _tilesList;
    [SerializeField] private Tile[] _tilesList;

    private Tile[,] _tiles;

    public int Width => _width;
    public int Height => _height;

    private void Awake()
    {
        BuildGrid();
    }

    public void Initialize(GameController gameController)
    {
        if (gameController == null)
        {
            Debug.LogError("GameController не передано!");
            return;
        }

        // Ініціалізація тайлів
        foreach (var tile in _tilesList)
        {
            if (tile == null) continue;
            tile.Init(gameController);

            Vector2Int pos = tile.Position;
            if (pos.x >= 0 && pos.x < _width && pos.y >= 0 && pos.y < _height)
            {
                _tiles[pos.x, pos.y] = tile;
            }
            else
            {
                Debug.LogError($"Tile {tile.name} поза межами поля: {pos}");
            }
        }

        // Precompute сусідів для кожного тайла
        ComputeNeighbors();

        Debug.Log($"Board initialized. Size: {_width}x{_height}, Offset: {_boardOffset}");
    }

    private void BuildGrid()
    {
        _tiles = new Tile[_width, _height];
    }

    /// <summary>
    /// Заповнює для кожного тайла список сусідніх клітинок (вгору, вниз, вліво, вправо)
    /// </summary>
    private void ComputeNeighbors()
    {
        var dirs = new Vector2Int[]
        {
            Vector2Int.up, Vector2Int.down, Vector2Int.left, Vector2Int.right
        };

        for (int x = 0; x < _width; x++)
        {
            for (int y = 0; y < _height; y++)
            {
                var tile = _tiles[x, y];
                if (tile == null) continue;

                tile.Neighbors.Clear();

                foreach (var dir in dirs)
                {
                    Vector2Int neighborPos = new Vector2Int(x, y) + dir;
                    if (neighborPos.x >= 0 && neighborPos.x < _width &&
                        neighborPos.y >= 0 && neighborPos.y < _height)
                    {
                        var neighborTile = _tiles[neighborPos.x, neighborPos.y];
                        if (neighborTile != null)
                            tile.Neighbors.Add(neighborTile);
                    }
                }
            }
        }
    }

    public Tile GetTile(Vector2Int pos)
    {
        if (!IsInside(pos)) return null;
        return _tiles[pos.x, pos.y];
    }

    public bool IsInside(Vector2Int pos)
    {
        return pos.x >= 0 && pos.x < _width && pos.y >= 0 && pos.y < _height;
    }

    public void ClearHighlights()
    {
        for (int x = 0; x < _width; x++)
            for (int y = 0; y < _height; y++)
                _tiles[x, y]?.Highlight(false);
    }
}