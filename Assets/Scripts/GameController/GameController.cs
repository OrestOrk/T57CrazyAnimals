using UnityEngine;
using System.Collections.Generic;

public class GameController : MonoBehaviour
{
    [Header("Board")]
    [SerializeField] private Board _board;

    [Header("Captured Zones")]
    [SerializeField] private CapturedZone _capturedZonePlayer1;
    [SerializeField] private CapturedZone _capturedZonePlayer2;

    private readonly List<UnitСontroller> _allUnits = new();

    private PlayerType _currentPlayer = PlayerType.Player1;
    private UnitСontroller _selectedUnit;

    private CombatSystem _combatSystem;
    private MovementSystem _movementSystem;

    private void Awake()
    {
        _allUnits.AddRange(FindObjectsOfType<UnitСontroller>());
    }

    private void Start()
    {
        _board.Initialize(this);

        _combatSystem = new CombatSystem(_capturedZonePlayer1, _capturedZonePlayer2);
        _movementSystem = new MovementSystem(_board, _combatSystem);

        InitializeAllUnits();
        ResetGame();
    }

    private void InitializeAllUnits()
    {
        foreach (var unit in _allUnits)
        {
            if (unit == null || unit.CurrentTile == null) continue;
            unit.Init(this, unit.CurrentTile.Position, unit.CurrentTile);
        }
    }

    public void ResetGame()
    {
        foreach (var unit in _allUnits)
            unit?.Reset();

        _capturedZonePlayer1.Clear();
        _capturedZonePlayer2.Clear();

        _currentPlayer = PlayerType.Player1;
        _selectedUnit = null;

        _board.ClearHighlights();

        Debug.Log("Game reset done");
    }

    // ================= INPUT =================

    public void OnUnitClicked(UnitСontroller unit)
    {
        if (unit.Owner != _currentPlayer) return;

        _selectedUnit = unit;
        ShowMoves(unit);
    }

    public void OnTileClicked(Tile tile)
    {
        if (_selectedUnit == null) return;

        // Знову ж таки, беремо правила з MovementSystem
        var moves = _movementSystem.GetPossibleMoves(_selectedUnit);

        if (!moves.Contains(tile)) return;

        _movementSystem.Move(_selectedUnit, tile, () =>
        {
            ApplyTrapEffect(_selectedUnit, tile);
            CheckForWin(_selectedUnit, tile);

            _board.ClearHighlights(); // 🔥 тепер 100% завжди
            SwitchTurn();
        });
    }

    // ================= MOVES =================

    private void ShowMoves(UnitСontroller unit)
    {
        _board.ClearHighlights();

        // Викликаємо метод з СИСТЕМИ, а не локальний
        foreach (var tile in _movementSystem.GetPossibleMoves(unit)) 
            tile.Highlight(true);
    }

    private List<Tile> GetPossibleMoves(UnitСontroller unit)
    {
        var result = new List<Tile>();

        foreach (var n in unit.CurrentTile.Neighbors)
        {
            if (n.CurrentUnitСontroller == null || n.CurrentUnitСontroller.Owner != unit.Owner)
                result.Add(n);
        }

        return result;
    }

    // ================= GAME FLOW =================

    private void SwitchTurn()
    {
        _selectedUnit = null;

        _currentPlayer = _currentPlayer == PlayerType.Player1
            ? PlayerType.Player2
            : PlayerType.Player1;
    }

    private void ApplyTrapEffect(UnitСontroller unit, Tile tile)
    {
        bool weakened =
            (tile.Type == TileType.Trap_Player1 && unit.Owner == PlayerType.Player2) ||
            (tile.Type == TileType.Trap_Player2 && unit.Owner == PlayerType.Player1);

        unit.SetWeakened(weakened);
    }

    private void CheckForWin(UnitСontroller unit, Tile tile)
    {
        if ((tile.Type == TileType.Base_Player1 && unit.Owner == PlayerType.Player2) ||
            (tile.Type == TileType.Base_Player2 && unit.Owner == PlayerType.Player1))
        {
            Debug.Log($"WIN: {unit.Owner}");
        }
    }
}