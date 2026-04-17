using UnityEngine;
using UnityEngine.Serialization;
using System.Collections.Generic;

public class Tile : MonoBehaviour
{
    [Header("Тип тайла")]
    public TileType Type;

    public UnitController CurrentUnitСontroller { get; private set; }

    [SerializeField] private GameObject _highlightObject;
    [SerializeField] private SpriteRenderer _trapSprite;

    private Color _originalColor = Color.white;
    private GameController _gameController;

    public Vector2Int Position { get; private set; }
    [SerializeField] private ParticleSystem _attackEffect;

    // Список сусідніх тайлів (горизонталь + вертикаль)
    public List<Tile> Neighbors { get; private set; } = new List<Tile>();

    public void Init(GameController gameController)
    {
        _gameController = gameController;

        Vector3 worldPos = transform.position;
        int x = Mathf.RoundToInt(worldPos.x) - (-3);   // offset X = -3
        int y = Mathf.RoundToInt(worldPos.y) - (-4);   // offset Y = -4

        Position = new Vector2Int(x, y);

        // Sorting для тайлів
        var sr = GetComponent<SpriteRenderer>();
        if (sr != null)
        {
            sr.sortingLayerName = "Tiles";
            sr.sortingOrder = 0;
            _originalColor = sr.color;
        }

        //Debug.Log($"Tile {name} → Logical position: {Position}");
    }

    public void SetUnit(UnitController unit)
    {
        CurrentUnitСontroller = unit;

        if (unit != null)
        {
            unit.SetTile(this); // 🔥 тільки через метод!
            UpdateVisualForTrap();
        }
        else
        {
            ResetVisual();
        }
    }

    private void UpdateVisualForTrap()
    {
        if (_trapSprite == null) return;

        bool isTrap = Type == TileType.Trap_Player1 || Type == TileType.Trap_Player2;
        if (!isTrap) return;

        bool isEnemy = (Type == TileType.Trap_Player1 && CurrentUnitСontroller.Owner == PlayerType.Player2) ||
                       (Type == TileType.Trap_Player2 && CurrentUnitСontroller.Owner == PlayerType.Player1);

        _trapSprite.color = isEnemy ? Color.red : _originalColor;
    }

    private void ResetVisual()
    {
        if (_trapSprite != null)
            _trapSprite.color = _originalColor;
    }

    public bool IsWalkable(UnitController unit)
    {
        // Не можна заходити на свою базу
        if ((Type == TileType.Base_Player1 && unit.Owner == PlayerType.Player1) ||
            (Type == TileType.Base_Player2 && unit.Owner == PlayerType.Player2))
            return false;

        // Вода — тільки мишка
        if (Type == TileType.Water && unit.Type != UnitType.Mouse)
            return false;

        // Якщо на тайлі вже стоїть юніт
        if (CurrentUnitСontroller != null)
        {
            // Своїх юнітів (включаючи тих, що в ловушках) не можна переміщувати/заходити
            if (CurrentUnitСontroller.Owner == unit.Owner)
                return false;
        }

        return true;
    }

    public void Highlight(bool state)
    {
        if (_highlightObject != null)
            _highlightObject.SetActive(state);
        
    }

    public void PlayAttackEffect()
    {
        _attackEffect.Play();
    }
    
    private void OnMouseDown()
    {
        _gameController?.OnTileClicked(this);
    }
}