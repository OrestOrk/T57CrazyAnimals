using UnityEngine;
using DG.Tweening;
using System;

public class UnitСontroller : MonoBehaviour
{
    [Header("Тип тваринки")]
    public UnitType Type;

    [Header("Власник")]
    public PlayerType Owner;

    public Tile CurrentTile;
    public Vector2Int Position { get; set; }

    // Початкові дані для ресету
    private Vector2Int _initialPosition;
    private Tile _initialTile;

    // Послаблення від ловушок
    public bool IsWeakened { get; private set; }

    public int Level => (int)Type;

    private GameController _gameController;
    private UnitView _view;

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

        // Зберігаємо початковий стан
        _initialPosition = startPos;
        _initialTile = startTile;

        IsWeakened = false;
    }
    
    public void SetTile(Tile tile)
    {
        CurrentTile = tile;
    }
    /// <summary>
    /// Ресет юніта на початкову позицію
    /// </summary>
    
    public void Reset()
    {
        if (_initialTile == null)
        {
            Debug.LogWarning($"Unit {name} не має початкового тайла для ресету!");
            return;
        }

        // Очищаємо поточний тайл
        if (CurrentTile != null && CurrentTile != _initialTile)
            CurrentTile.SetUnit(null);

        // Повертаємо на початковий тайл
        _initialTile.SetUnit(this);

        // Скидаємо стан
        IsWeakened = false;
        transform.position = _initialTile.transform.position;
        transform.localScale = Vector3.one;

        Debug.Log($"Unit {name} ({Owner}) reset to {_initialPosition}");
    }

    public void SetWeakened(bool weakened)
    {
        IsWeakened = weakened;
        
        if (weakened)
            transform.localScale = new Vector3(0.85f, 0.85f, 1f);
        else
            transform.localScale = Vector3.one;
    }

    public void MoveTo(Vector3 worldPos, float duration, Action onComplete)
    {
        transform.DOMove(worldPos, duration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => onComplete?.Invoke());
    }

    public bool CanCapture(UnitСontroller target)
    {
        if (target == null) return false;

        // Якщо ціль послаблена ловушкою — завжди можна захопити
        if (target.IsWeakened)
            return true;

        // Спеціальне правило: Мишка може захопити Слона
        if (Type == UnitType.Mouse && target.Type == UnitType.Elephant)
            return true;
        
        return Level >= target.Level;
    }

    // OnMouseDown залишаємо, якщо використовуєш його паралельно з InputHandler
    private void OnMouseDown()
    {
        _gameController?.OnUnitClicked(this);
    }
    
    /// <summary>
    /// Розміщує захопленого юніта в ловушку. 
    /// Юніт стає "нашим", але ми ним не керуємо (він статичний).
    /// </summary>
    public void PlaceInTrap(PlayerType newOwner, Tile trapTile)
    {
        Owner = newOwner;                    // тепер юніт належить новому гравцю
        IsWeakened = true;                   // ловушка послаблює юніта
        CurrentTile = trapTile;
        Position = trapTile.Position;

        // Візуально показуємо, що юніт "в пастці"
        if (_view != null) 
            //_view.ShowTrappedEffect();       // можеш реалізувати пізніше

        transform.position = trapTile.transform.position;
        transform.localScale = new Vector3(0.9f, 0.9f, 1f);   // трохи менший розмір

        Debug.Log($"{Type} був розміщений в ловушці гравця {newOwner} і послаблений.");
    }
}