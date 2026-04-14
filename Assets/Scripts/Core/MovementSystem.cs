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
    public bool Move(UnitСontroller unit, Tile targetTile, System.Action onMoveComplete)
    {
        var fromTile = _board.GetTile(unit.Position);

        // === БІЙ ===
        if (targetTile.CurrentUnitСontroller != null)
        {
            var enemy = targetTile.CurrentUnitСontroller;

            var result = _combat.Resolve(unit, enemy);

            if (result == CombatResult.DefenderWins)
            {
                fromTile.SetUnit(null);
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
    public List<Tile> GetPossibleMoves(UnitСontroller unit)
    {
        var result = new List<Tile>();

        foreach (var n in unit.CurrentTile.Neighbors)
        {
            if (CanStep(unit, n))
                result.Add(n);
        }

        // 🦁 Lion jump
        if (unit.Type == UnitType.Lion)
        {
            AddLionJumps(unit, result);
        }

        return result;
    }

    // =========================
    // 🔥 CORE RULES
    // =========================
    private bool CanStep(UnitСontroller unit, Tile tile)
    {
        if (tile == null) return false;

        // ❌ не можна на своїх
        if (tile.CurrentUnitСontroller != null &&
            tile.CurrentUnitСontroller.Owner == unit.Owner)
            return false;

        // 🌊 ВОДА — СПЕЦПРАВИЛА
        if (tile.Type == TileType.Water)
        {
            // 🐭 тільки миша може ходити по воді
            if (unit.Type == UnitType.Mouse)
                return true;

            return false; // всі інші заборонені
        }

        return true;
    }
    // =========================
    // 🦁 LION JUMP LOGIC
    // =========================
    private void AddLionJumps(UnitСontroller unit, List<Tile> result)
    {
        foreach (var dir in _directions)
        {
            Vector2Int pos = unit.Position + dir;
            bool crossedWater = false;

            while (_board.IsInside(pos))
            {
                var tile = _board.GetTile(pos);

                if (tile.Type == TileType.Water)
                {
                    crossedWater = true;
                    pos += dir;
                    continue;
                }

                if (crossedWater && CanStep(unit, tile))
                {
                    if (!result.Contains(tile))
                        result.Add(tile);
                }

                break;
            }
        }
    }
}