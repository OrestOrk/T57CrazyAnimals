using UnityEngine;
using System.Collections.Generic;

public class MovementSystem
{
    private Board _board;
    private CombatSystem _combat;

    private readonly Vector2Int[] _directions =
    {
        Vector2Int.up, Vector2Int.down,
        Vector2Int.left, Vector2Int.right
    };

    public MovementSystem(Board board, CombatSystem combat)
    {
        _board = board;
        _combat = combat;
    }

    // =========================
    // 🔥 PUBLIC MOVE
    // =========================
    public bool Move(UnitController unit, Tile targetTile, System.Action onMoveComplete)
    {
        var fromTile = _board.GetTile(unit.Position);

        // === БІЙ ===
        if (targetTile.CurrentUnitСontroller != null)
        {
            AudioController.Instance.PlayAttackClip();
            
            var enemy = targetTile.CurrentUnitСontroller;

            var result = _combat.Resolve(unit, enemy);
            
            if (result == CombatResult.DefenderWins)
            {
                fromTile.SetUnit(null);
                targetTile.PlayAttackEffect();
                onMoveComplete?.Invoke();
                return false;
            }

            targetTile.SetUnit(null);
        }

        fromTile.SetUnit(null);
        targetTile.SetUnit(unit);

        unit.MoveTo(targetTile.transform.position, 0.3f, () =>
        {
            onMoveComplete?.Invoke();
        });

        return true;
    }

    // =========================
// 🔥 MOVEMENT RULES API
// =========================
    public List<Tile> GetPossibleMoves(UnitController unit)
    {
        var result = new List<Tile>();

        // Якщо юніт в пастці або захоплений — не може рухатись
        if (unit.State == UnitState.InTrap || unit.State == UnitState.Captured)
            return result;

        // Захист від null
        if (unit.CurrentTile == null)
            return result;

        // Звичайні кроки на 1 клітинку
        if (unit.State == UnitState.Board)
        {
            foreach (var neighbor in unit.CurrentTile.Neighbors)
            {
                if (CanStep(unit, neighbor))
                {
                    result.Add(neighbor);
                }
            }
        }

        // Спеціальна здатність Лева — стрибок через воду
        if (unit.Type == UnitType.Lion)
        {
            AddLionJumps(unit, result);
        }

        return result;
    }

    private bool CanStep(UnitController unit, Tile tile)
    {
        if (tile == null) 
            return false;

        // 1. Не можна ставати на своїх юнітів
        if (tile.CurrentUnitСontroller != null && 
            tile.CurrentUnitСontroller.Owner == unit.Owner)
            return false;

        // 2. НЕ МОЖНА ставати на свою базу!
        if (IsOwnBase(unit.Owner, tile.Type))
            return false;

        // 3. Вода — тільки мишка може ступати
        if (tile.Type == TileType.Water)
        {
            return unit.Type == UnitType.Mouse;
        }

        // 4. Всі інші тайли дозволені (включаючи чужу базу — це і є перемога)
        return true;
    }

    /// <summary>
    /// Перевіряє, чи це база поточного гравця
    /// </summary>
    private bool IsOwnBase(PlayerType owner, TileType tileType)
    {
        return (owner == PlayerType.Player1 && tileType == TileType.Base_Player1) ||
               (owner == PlayerType.Player2 && tileType == TileType.Base_Player2);
    }
    // =========================
    // 🦁 LION JUMP LOGIC
    // =========================
    // =========================
    private void AddLionJumps(UnitController unit, List<Tile> result)
    {
        foreach (var dir in _directions)
        {
            Vector2Int pos = unit.Position + dir;
            bool crossedWater = false;

            while (_board.IsInside(pos))
            {
                Tile tile = _board.GetTile(pos);

                if (tile.Type == TileType.Water)
                {
                    crossedWater = true;
                    pos += dir;
                    continue;
                }

                // Досягли суші після води
                if (crossedWater && CanStep(unit, tile))
                {
                    if (!result.Contains(tile))
                        result.Add(tile);
                }

                // Завжди зупиняємося після першої суші (не можна стрибати через кілька ділянок води + суші)
                break;
            }
        }
    }
}