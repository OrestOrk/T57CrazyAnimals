using UnityEngine;

public class Tile : MonoBehaviour
{
    public Vector2Int Position;
    public Unit CurrentUnit;

    [SerializeField] private GameObject highlight;

    private GameController _gameController;

    public void Init(GameController gameController, Vector2Int pos)
    {
        _gameController = gameController;
        Position = pos;
    }

    public void SetUnit(Unit unit)
    {
        CurrentUnit = unit;

        if (unit != null)
        {
            unit.Position = Position;
        }
    }

    public void Highlight(bool state)
    {
        if (highlight != null)
            highlight.SetActive(state);
    }

    private void OnMouseDown()
    {
        _gameController?.OnTileClicked(this);
    }
}