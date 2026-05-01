using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;
using Random = UnityEngine.Random;

public class BotMove
{
    public UnitController Unit;
    public Tile Tile;

    public BotMove(UnitController unit, Tile tile)
    {
        Unit = unit;
        Tile = tile;
    }
}

public static class BattleUtility
{
    public static bool CanCapture(UnitController attacker, UnitController defender)
    {
        if (attacker == null || defender == null)
            return false;

        // =========================================
        // SPECIAL RULES
        // =========================================

        // Mouse може з'їсти Elephant
        if (attacker.Type == UnitType.Mouse &&
            defender.Type == UnitType.Elephant)
        {
            return true;
        }

        // Elephant НЕ може з'їсти Mouse
        if (attacker.Type == UnitType.Elephant &&
            defender.Type == UnitType.Mouse)
        {
            return false;
        }

        // =========================================
        // NORMAL RULES
        // =========================================

        return GetStrength(attacker) >= GetStrength(defender);
    }

    public static int GetStrength(UnitController unit)
    {
        return unit.Type switch
        {
            UnitType.Mouse => 1,
            UnitType.Cat => 2,
            UnitType.Dog => 3,
            UnitType.Wolf => 4,
            UnitType.Leopard => 5,
            UnitType.Tiger => 6,
            UnitType.Lion => 7,
            UnitType.Elephant => 8,
            _ => 0
        };
    }
}

public class BotAI : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] private BotDifficulty _difficulty;

    private GameController _gameController;
    private MovementSystem _movementSystem;
    private Board _board;

    private bool _isThinking;

    private Tile _lastPlayerTile;
    private UnitController _lastPlayerUnit;
    private UnitController _lastMovedUnit;
    private Tile _lastMovedFromTile;
    
    public void Initialize(
        GameController gameController,
        MovementSystem movementSystem,
        Board board)
    {
        _gameController = gameController;
        _movementSystem = movementSystem;
        _board = board;

        _gameController.OnGameOver += StopBot;
    }

    public void SetDifficulty(BotDifficulty difficulty)
    {
        _difficulty = difficulty;

        Debug.Log($"Bot difficulty set to: {difficulty}");
    }
    
    public void RegisterPlayerMove(UnitController unit, Tile tile)
    {
        _lastPlayerUnit = unit;
        _lastPlayerTile = tile;
    }

    public void StartBotTurn()
    {
        if (_isThinking)
            return;

        StartCoroutine(BotTurnCoroutine());
    }

    private IEnumerator BotTurnCoroutine()
    {
        _isThinking = true;

        yield return new WaitForSeconds(Random.Range(0.5f, 1.5f));

        switch (_difficulty)
        {
            case BotDifficulty.Easy:
                MakeRandomMove();
                break;

            case BotDifficulty.Medium:
                MakeSmartMove(false);
                break;

            case BotDifficulty.Hard:
                MakeSmartMove(true);
                break;
        }

        _isThinking = false;

        _gameController.SwitchTurn();
    }

    // =====================================================
    // EASY
    // =====================================================

    private void MakeRandomMove()
    {
        var allMoves = GetAllPossibleMoves();

        if (allMoves.Count == 0)
            return;

        var move = allMoves[Random.Range(0, allMoves.Count)];

        ExecuteMove(move.Unit, move.Tile);
    }

    // =====================================================
    // SMART
    // =====================================================

    private void MakeSmartMove(bool hardMode)
    {
        var allMoves = GetAllPossibleMoves();

        if (allMoves.Count == 0)
        {
            MakeRandomMove();
            return;
        }

        List<BotMove> bestMoves = new();

        float bestScore = float.MinValue;

        foreach (var move in allMoves)
        {
            float score = EvaluateMove(move, hardMode);

            if (score > bestScore)
            {
                bestScore = score;

                bestMoves.Clear();
                bestMoves.Add(move);
            }
            // додаємо всі майже рівноцінні ходи
            else if (Mathf.Abs(score - bestScore) <= 15f)
            {
                bestMoves.Add(move);
            }
        }

        if (bestMoves.Count > 0)
        {
            BotMove chosenMove =
                bestMoves[Random.Range(0, bestMoves.Count)];

            ExecuteMove(chosenMove.Unit, chosenMove.Tile);
        }
        else
        {
            MakeRandomMove();
        }
    }

    private float EvaluateMove(BotMove move, bool hardMode)
    {
        float score = 0f;

        // =========================
        // ATTACK
        // =========================

        score += EvaluateAttack(move);

        // =========================
        // PUSH TO ENEMY BASE
        // =========================

        score += EvaluateBasePressure(move);

        // =========================
        // DEFENSE
        // =========================

        score += EvaluateDefense(move);

        // =========================
        // REACTION TO PLAYER
        // =========================

        score += EvaluateReaction(move);

        // =========================
        // HARD MODE DANGER CHECK
        // =========================

        if (hardMode)
        {
            score += EvaluateDanger(move);
        }

        // =========================
        // AGGRESSION BONUS
        // сильні юніти більше пушать
        // =========================

        score += BattleUtility.GetStrength(move.Unit) * 3f;

        // =========================
        // ANTI-SPAM
        // =========================

        // не любимо рухати одного й того ж юніта
        if (move.Unit == _lastMovedUnit)
        {
            score -= 40f;
        }

        // сильний штраф за повернення назад
        if (move.Tile == _lastMovedFromTile)
        {
            score -= 200f;
        }

        return score;
    }

    // =====================================================
    // ATTACK
    // =====================================================

    private float EvaluateAttack(BotMove move)
    {
        if (move.Tile.CurrentUnitСontroller == null)
            return 0f;

        var enemy = move.Tile.CurrentUnitСontroller;

        if (enemy.Owner == move.Unit.Owner)
            return -999f;

        if (!BattleUtility.CanCapture(move.Unit, enemy))
            return -500f;

        int diff =
            BattleUtility.GetStrength(move.Unit) -
            BattleUtility.GetStrength(enemy);

        return 150f + diff * 25f;
    }

    // =====================================================
    // PUSH TO BASE
    // =====================================================

    private float EvaluateBasePressure(BotMove move)
    {
        Tile enemyBase = GetEnemyBase();

        int distance =
            Mathf.Abs(move.Tile.Position.x - enemyBase.Position.x) +
            Mathf.Abs(move.Tile.Position.y - enemyBase.Position.y);

        float score = (20 - distance) * 10f;

        // бонус якщо дуже близько
        if (distance <= 2)
        {
            score += 150f;
        }

        // прям переможний хід
        if (move.Tile == enemyBase)
        {
            score += 10000f;
        }

        return score;
    }

    // =====================================================
    // DEFENSE
    // =====================================================

    private float EvaluateDefense(BotMove move)
    {
        float score = 0f;

        if (IsNearBotBase(move.Tile))
        {
            score += 25f;

            score += BattleUtility.GetStrength(move.Unit) * 4f;
        }

        if (move.Tile.Type == TileType.Trap_Player2)
        {
            score += 35f;
        }

        return score;
    }
    // =====================================================
    // PLAYER REACTION
    // =====================================================

    private float EvaluateReaction(BotMove move)
    {
        if (_lastPlayerTile == null)
            return 0f;

        int dist =
            Mathf.Abs(move.Tile.Position.x - _lastPlayerTile.Position.x) +
            Mathf.Abs(move.Tile.Position.y - _lastPlayerTile.Position.y);

        return (10 - dist) * 5f;
    }

    // =====================================================
    // DANGER
    // =====================================================

    private float EvaluateDanger(BotMove move)
    {
        if (CanBeKilled(move.Tile, move.Unit))
        {
            return -250f;
        }

        return 0f;
    }

    private bool CanBeKilled(Tile tile, UnitController myUnit)
    {
        var enemies = _gameController.GetAllUnits()
            .Where(x => x.Owner == PlayerType.Player1)
            .ToList();

        foreach (var enemy in enemies)
        {
            var enemyMoves = _movementSystem.GetPossibleMoves(enemy);

            foreach (var move in enemyMoves)
            {
                if (move != tile)
                    continue;

                if (BattleUtility.CanCapture(enemy, myUnit))
                {
                    return true;
                }
            }
        }

        return false;
    }

    // =====================================================
    // HELPERS
    // =====================================================

    private List<BotMove> GetAllPossibleMoves()
    {
        List<BotMove> moves = new();

        var units = GetBotUnits();

        foreach (var unit in units)
        {
            var possibleMoves =
                _movementSystem.GetPossibleMoves(unit);

            foreach (var tile in possibleMoves)
            {
                moves.Add(new BotMove(unit, tile));
            }
        }

        return moves;
    }

    private List<UnitController> GetBotUnits()
    {
        return _gameController.GetAllUnits()
            .Where(x =>
                x != null &&
                x.Owner == PlayerType.Player2 &&
                x.State != UnitState.Captured)
            .ToList();
    }

    private Tile GetEnemyBase()
    {
        return _board.Titles
            .FirstOrDefault(x =>
                x.Type == TileType.Base_Player1);
    }

    private Tile GetBotBase()
    {
        return _board.Titles
            .FirstOrDefault(x =>
                x.Type == TileType.Base_Player2);
    }

    private bool IsNearBotBase(Tile tile)
    {
        Tile botBase = GetBotBase();

        int dist =
            Mathf.Abs(tile.Position.x - botBase.Position.x) +
            Mathf.Abs(tile.Position.y - botBase.Position.y);

        return dist <= 2;
    }

    private void ExecuteMove(UnitController unit, Tile tile)
    {
        _lastMovedUnit = unit;

        _movementSystem.Move(unit, tile, () =>
        {
            _gameController.CheckForWin(unit, tile);
        });
    }

    private void StopBot(string winner)
    {
        StopAllCoroutines();
    }
}