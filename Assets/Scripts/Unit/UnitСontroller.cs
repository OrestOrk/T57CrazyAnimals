using UnityEngine;
using DG.Tweening;
using System;

public class UnitController : MonoBehaviour
{
    [Header("Unit")]
    public UnitType Type;

    [Header("Owner")]
    public PlayerType Owner;
    private PlayerType _initialOwner;

    public Tile CurrentTile;
    private Tile _startTile;
    public Vector2Int Position { get; private set; }

    private Vector2Int _initialPosition;
    private Tile _initialTile;

    public UnitState State { get; private set; }
    public PlayerType CapturedBy { get; private set; }

    public int Level => (int)Type;

    private GameController _gameController;
    private UnitView _view;

    #region INIT

    private void Start()
    {
        _view = GetComponent<UnitView>();
        _view?.DisplaySprite((int)Type);
    }

    public void Init(GameController gameController, Vector2Int startPos, Tile startTile)
    {
        _gameController = gameController;

        Position = startPos;
        CurrentTile = startTile;

        _initialPosition = startPos;
        _initialTile = startTile;

        _initialOwner = Owner;

        State = UnitState.Board;
        _startTile =  startTile;
    }

    #endregion

    #region INPUT

    private void OnMouseDown()
    {
        _gameController?.OnUnitClicked(this);
    }

    #endregion

    #region MOVEMENT

    public void MoveTo(Vector3 worldPos, float duration, Action onComplete)
    {
        transform.DOMove(worldPos, duration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => onComplete?.Invoke());
    }

    public void SetTile(Tile tile)
    {
        CurrentTile = tile;
        Position = tile.Position;
    }

    public void UnitSelected()
    {
        _view.AnimateScalePulse();
    }

    #endregion

    #region STATE

    public void SetCaptured(PlayerType captor)
    {
        State = UnitState.Captured;
        CapturedBy = captor;

        CurrentTile = null;
    }

    public void PlaceInTrap(PlayerType newOwner, Tile trapTile)
    {
        Owner = newOwner;
        CapturedBy = newOwner;

        State = UnitState.InTrap;

        SetTile(trapTile);

        transform.position = trapTile.transform.position;
        transform.localScale = new Vector3(0.9f, 0.9f, 1f);

        Debug.Log($"{Type} placed in trap by {newOwner}");
    }

    #endregion

    #region RESET

    public void Reset()
    {
        if (_initialTile == null)
        {
            Debug.LogWarning($"Unit {name} has no initial tile!");
            return;
        }

        if (CurrentTile != null && CurrentTile != _initialTile)
            CurrentTile.SetUnit(null);

        Owner = _initialOwner;
        CapturedBy = default;

        State = UnitState.Board;

        SetTile(_initialTile);
        _initialTile.SetUnit(this);

        transform.position = _initialTile.transform.position;
        transform.localScale = Vector3.one;

       // Debug.Log($"RESET {name} -> Owner: {Owner}");
    }
    
    // В класі UnitController додай:
    public bool CanBeControlledBy(PlayerType player)
    {
        if (State == UnitState.Captured)
            return CapturedBy == player;

        if (State == UnitState.InTrap)
            return false;

        return Owner == player;
    }
    #endregion
}