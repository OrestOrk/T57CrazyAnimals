using System;
using UnityEngine;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Random = UnityEngine.Random;

public class BotAI : MonoBehaviour
{
    [Header("Bot Settings")]
    [SerializeField] private BotDifficulty _difficulty = BotDifficulty.Easy;

    private GameController _gameController;
    private MovementSystem _movementSystem;
    private bool _isThinking;

    private Coroutine _botTurn;

    public void Initialize(GameController gameController, MovementSystem movementSystem)
    {
        _gameController = gameController;
        _movementSystem = movementSystem;
        _gameController.OnGameOver += StopBot;
    }

    public void StartBotTurn()
    {
        if (_isThinking || _gameController == null) return;
       _botTurn =  StartCoroutine(BotTurnCoroutine());
    }

    private IEnumerator BotTurnCoroutine()
    {
        _isThinking = true;
        float _thinkDelay = Random.Range(0.5f, 3f);
        yield return new WaitForSeconds(_thinkDelay);

        if (_difficulty == BotDifficulty.Easy)
            MakeRandomMove();
        else
            MakeSmartMove();   // Medium або Hard

        _isThinking = false;
        _gameController.SwitchTurn();
    }

    // ====================== EASY BOT ======================
    private void MakeRandomMove()
    {
        var botUnits = GetBotUnits();
        if (botUnits.Count == 0) return;

        var unit = botUnits[Random.Range(0, botUnits.Count)];
        var moves = _movementSystem.GetPossibleMoves(unit);

        if (moves.Count == 0) return;

        var chosenTile = moves[Random.Range(0, moves.Count)];

        ExecuteMove(unit, chosenTile);
    }

    // ====================== SMART BOT (Medium / Hard) ======================
    private void MakeSmartMove()
    {
        var botUnits = GetBotUnits();
        if (botUnits.Count == 0) return;

        // Шукаємо найкращий хід серед усіх можливих
        float bestScore = -999f;
        UnitController bestUnit = null;
        Tile bestTile = null;

        foreach (var unit in botUnits)
        {
            var possibleMoves = _movementSystem.GetPossibleMoves(unit);

            foreach (var tile in possibleMoves)
            {
                float score = EvaluateMove(unit, tile);

                if (score > bestScore)
                {
                    bestScore = score;
                    bestUnit = unit;
                    bestTile = tile;
                }
            }
        }

        if (bestUnit != null && bestTile != null)
        {
            ExecuteMove(bestUnit, bestTile);
        }
        else
        {
            // Якщо не знайшли хороших ходів — робимо випадковий
            MakeRandomMove();
        }
    }

    /// <summary>
    /// Оцінка ходу: чим вище — тим краще для бота
    /// </summary>
    private float EvaluateMove(UnitController unit, Tile targetTile)
    {
        float score = 10f; // базова вартість ходу

        // Бонус за рух ближче до чужої бази (проста евристика)
        if (targetTile.Type == TileType.Base_Player1) // для бота Player2
            score += 100f;

        // Якщо на тайлі є ворожий юніт
        if (targetTile.CurrentUnitСontroller != null)
        {
            var enemy = targetTile.CurrentUnitСontroller;

            if (enemy.Owner != unit.Owner) // це ворог
            {
                int strengthDiff = GetUnitStrength(unit) - GetUnitStrength(enemy);

                if (strengthDiff > 0)
                    score += 50f + strengthDiff * 10f;   // вигідно атакувати слабшого
                else if (strengthDiff < 0)
                    return -100f;                        // ← ЗАБОРОНЯЄМО атакувати сильнішого!
                else
                    score += 5f;                         // рівна сила — невеликий бонус
            }
        }

        return score;
    }

    /// <summary>
    /// Повертає силу юніта (чим більше число — тим сильніший)
    /// Зміни під свої UnitType
    /// </summary>
    private int GetUnitStrength(UnitController unit)
    {
        return unit.Type switch
        {
            UnitType.Mouse     => 1,
            UnitType.Cat       => 2,
            UnitType.Dog       => 3,
            UnitType.Wolf      => 4,
            UnitType.Leopard   => 5,
            UnitType.Tiger     => 6,
            UnitType.Lion      => 7,
            UnitType.Elephant  => 8,
            _ => 0
        };
    }

    private List<UnitController> GetBotUnits()
    {
        return _gameController.GetAllUnits()
            .Where(u => u != null &&
                        u.Owner == PlayerType.Player2 &&
                        u.State != UnitState.Captured &&
                        u.State != UnitState.InTrap)
            .ToList();
    }

    private void ExecuteMove(UnitController unit, Tile tile)
    {
        _movementSystem.Move(unit, tile, () =>
        {
            _gameController.CheckForWin(unit, tile);
        });
    }

    // ====================== Публічні методи ======================
    public void SetDifficulty(BotDifficulty difficulty)
    {
        _difficulty = difficulty;
        Debug.Log($"Bot difficulty set to: {difficulty}");
    }

    private void StopBot(string winner)
    {
        if (_botTurn != null)
        {
            StopCoroutine(_botTurn);
            _botTurn = null;
        }
    }
    public BotDifficulty Difficulty => _difficulty;
}