using UnityEngine;

public class GameController : MonoBehaviour
{
    [Header("Board")]
    [SerializeField] private Board board;

    private PlayerType _currentPlayer;
    private Unit _selectedUnit;

    private readonly Vector2Int[] _dirs =
    {
        Vector2Int.up,
        Vector2Int.down,
        Vector2Int.left,
        Vector2Int.right
    };

    private void Start()
    {
        _currentPlayer = PlayerType.Player1;
    }

    public void OnUnitClicked(Unit unit)
    {
        if (unit.Owner != _currentPlayer)
            return;

        _selectedUnit = unit;
        ShowMoves(unit);
    }

    public void OnTileClicked(Tile tile)
    {
        if (_selectedUnit == null)
            return;

        if (!IsValidMove(_selectedUnit, tile))
            return;

        Move(_selectedUnit, tile);
    }

    private bool IsValidMove(Unit unit, Tile tile)
    {
        Vector2Int diff = tile.Position - unit.Position;

        // тільки 1 клітинка по горизонталі/вертикалі
        if (Mathf.Abs(diff.x) + Mathf.Abs(diff.y) != 1)
            return false;

        if (tile.CurrentUnit == null)
            return true;

        return unit.CanCapture(tile.CurrentUnit);
    }

    private void Move(Unit unit, Tile targetTile)
    {
        var fromTile = board.GetTile(unit.Position);

        // якщо є ворог — захоплюємо
        if (targetTile.CurrentUnit != null)
        {
            var enemy = targetTile.CurrentUnit;

            if (!unit.CanCapture(enemy))
                return;

            Destroy(enemy.gameObject);
        }

        fromTile.SetUnit(null);
        targetTile.SetUnit(unit);

        board.ClearHighlights();

        unit.MoveTo(targetTile.transform.position, 0.3f, () =>
        {
            SwitchTurn();
        });
    }

    private void ShowMoves(Unit unit)
    {
        board.ClearHighlights();

        foreach (var dir in _dirs)
        {
            var pos = unit.Position + dir;

            if (!board.IsInside(pos))
                continue;

            var tile = board.GetTile(pos);

            if (tile.CurrentUnit == null ||
                unit.CanCapture(tile.CurrentUnit))
            {
                tile.Highlight(true);
            }
        }
    }

    private void SwitchTurn()
    {
        _selectedUnit = null;

        _currentPlayer = _currentPlayer == PlayerType.Player1
            ? PlayerType.Player2
            : PlayerType.Player1;
    }
}