using UnityEngine;
using System.Collections.Generic;
using System;
public class GameController : MonoBehaviour
{
    public event Action<string> OnGameOver;
    public static event Action<PlayerType> OnTurnChanged;
    [Header("Board")]
    [SerializeField] private Board _board;

    [Header("Captured Zones")]
    [SerializeField] private CapturedZone _capturedZonePlayer1;
    [SerializeField] private CapturedZone _capturedZonePlayer2;

    [Header("Game Mode & Bot")]
    [SerializeField] private GameMode _gameMode = GameMode.PvP;
    [SerializeField] private BotAI _botAI;               

    public GameState GameState => _gameState;
    
    private readonly List<UnitController> _allUnits = new();

    private PlayerType _currentPlayer = PlayerType.Player1;
    private GameState _gameState = GameState.Menu;
    
    private UnitController _selectedUnit;
    
    private CombatSystem _combatSystem;
    private MovementSystem _movementSystem;

    private bool _isBotThinking; 
    private void Awake()
    {
        _allUnits.AddRange(FindObjectsOfType<UnitController>());
    }

    private void Start()
    {
        _board.Initialize(this);

        _combatSystem = new CombatSystem(_capturedZonePlayer1, _capturedZonePlayer2);
        _movementSystem = new MovementSystem(_board, _combatSystem);

        InitializeAllUnits();

        if (_botAI != null)
            _botAI.Initialize(this, _movementSystem,_board);

        ResetGame();
    }

    public void StartGame()
    {
        _gameState = GameState.Battle;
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

    public void SetGameMode(GameMode mode)
    {
        _gameMode = mode;
        Debug.Log($"Game mode changed to: {_gameMode}");
        ResetGame();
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

    public void OnUnitClicked(UnitController unit)
    {
        if (unit == null || !unit.CanBeControlledBy(_currentPlayer))
            return;

        if (_gameMode == GameMode.PvE && _currentPlayer == PlayerType.Player2)
            return;

        _selectedUnit = unit;

        if (unit.State == UnitState.Captured)
        {
            ShowTrapPlacement(unit);
            AudioController.Instance.PlaySelectedUnitClip();
        }
        else
        {
            ShowMoves(unit);
            AudioController.Instance.PlaySelectedUnitClip();
        }

        unit.UnitSelected();
    }
    
    //NEW CAPTURE SYSTEM
    private void ShowTrapPlacement(UnitController unit)
    {
        _board.ClearHighlights();

        foreach (var tile in _board.Titles)
        {
            bool isMyTrap =
                (_currentPlayer == PlayerType.Player1 && tile.Type == TileType.Trap_Player1) ||
                (_currentPlayer == PlayerType.Player2 && tile.Type == TileType.Trap_Player2);

            if (isMyTrap && tile.CurrentUnitСontroller == null)
            {
                tile.Highlight(true);
            }
        }
    }

    public void OnTileClicked(Tile tile)
    {
        if (_gameMode == GameMode.PvE && _currentPlayer == PlayerType.Player2)//new bot system
            return;
        
        if (_selectedUnit == null) return;

        // 🔥 якщо юніт був захоплений
        if (_selectedUnit.State == UnitState.Captured)
        {
            TryPlaceCapturedUnit(tile);
            return;
        }

        var moves = _movementSystem.GetPossibleMoves(_selectedUnit);

        if (!moves.Contains(tile)) return;

        _movementSystem.Move(_selectedUnit, tile, () =>
        {
            CheckForWin(_selectedUnit, tile);

            if (_gameState != GameState.Battle)
                return;

            CheckUnitsWinCondition();

            if (_gameState != GameState.Battle)
                return;

            if (_gameMode == GameMode.PvE &&
                _currentPlayer == PlayerType.Player1 &&
                _botAI != null)
            {
                _botAI.RegisterPlayerMove(_selectedUnit, tile);
            }

            _board.ClearHighlights();

            AudioController.Instance.PlayMovementClip();

            SwitchTurn();
        });
    }
    
    private void TryPlaceCapturedUnit(Tile tile)
    {
        bool isValidTrap =
            (_currentPlayer == PlayerType.Player1 && tile.Type == TileType.Trap_Player1) ||
            (_currentPlayer == PlayerType.Player2 && tile.Type == TileType.Trap_Player2);

        if (!isValidTrap) return;
        if (tile.CurrentUnitСontroller != null) return;

        CapturedZone zone = _currentPlayer == PlayerType.Player1
            ? _capturedZonePlayer1
            : _capturedZonePlayer2;

        zone.RemoveCapturedUnit(_selectedUnit);

        //_selectedUnit.ReleaseFromCapture(tile, _currentPlayer);
        _selectedUnit.PlaceInTrap(_currentPlayer,tile);

        tile.SetUnit(_selectedUnit);
        _selectedUnit.transform.position = tile.transform.position;

        _board.ClearHighlights();
        SwitchTurn();
    }
    // ================= MOVES =================

    private void ShowMoves(UnitController unit)
    {
        _board.ClearHighlights();

        // Викликаємо метод з СИСТЕМИ, а не локальний
        foreach (var tile in _movementSystem.GetPossibleMoves(unit)) 
            tile.Highlight(true);
    }
    
    // ================= GAME FLOW =================

    public void SwitchTurn()
    {
        _selectedUnit = null;
        _board.ClearHighlights();

        _currentPlayer = _currentPlayer == PlayerType.Player1 
            ? PlayerType.Player2 
            : PlayerType.Player1;

        if (_gameMode == GameMode.PvE && _currentPlayer == PlayerType.Player2 && _botAI != null)
        {
            _botAI.StartBotTurn();
        }
        //_turnController.EndTurn();
        OnTurnChanged?.Invoke(_currentPlayer);
    }
    

    public List<UnitController> GetAllUnits() => _allUnits;

    public void CheckForWin(UnitController unit, Tile tile)
    {
        if ((tile.Type == TileType.Base_Player1 && unit.Owner == PlayerType.Player2) ||
            (tile.Type == TileType.Base_Player2 && unit.Owner == PlayerType.Player1))
        {
            Debug.Log($"WIN: {unit.Owner}");
            OnGameOver?.Invoke($"{unit.Owner}");
            GameOver();
            
            AudioController.Instance.PlayGameOverClip();
        }
    }
    
    private void CheckUnitsWinCondition()
    {
        bool player1Alive = HasAliveUnits(PlayerType.Player1);
        bool player2Alive = HasAliveUnits(PlayerType.Player2);

        if (!player1Alive)
        {
            Debug.Log("WIN: Player2");

            OnGameOver?.Invoke($"{PlayerType.Player2}");
            GameOver();

            AudioController.Instance.PlayGameOverClip();
        }
        else if (!player2Alive)
        {
            Debug.Log("WIN: Player1");

            OnGameOver?.Invoke($"{PlayerType.Player1}");
            GameOver();

            AudioController.Instance.PlayGameOverClip();
        }
    }
    
    private bool HasAliveUnits(PlayerType player)
    {
        foreach (var unit in _allUnits)
        {
            if (unit == null)
                continue;

            if (unit.Owner != player)
                continue;

            if (unit.State != UnitState.Captured)
                return true;
        }

        return false;
    }

    public void GameOver()
    {
        _gameState = GameState.Menu;
    }
}