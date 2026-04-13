using UnityEngine;
using DG.Tweening;
using System;


public class Unit : MonoBehaviour
{
    public UnitType Type;
    public PlayerType Owner;

    public Vector2Int Position;
    public bool IsWeakened;

    public int Level => (int)Type;

    private GameController _gameController;

    public void Init(GameController gameController, Vector2Int startPos)
    {
        _gameController = gameController;
        Position = startPos;
    }

    public void MoveTo(Vector3 worldPos, float duration, Action onComplete)
    {
        transform.DOMove(worldPos, duration)
            .SetEase(Ease.InOutQuad)
            .OnComplete(() => onComplete?.Invoke());
    }

    public bool CanCapture(Unit target)
    {
        if (target.IsWeakened)
            return true;

        // спец правило: мишка > слон
        if (Type == UnitType.Mouse && target.Type == UnitType.Elephant)
            return true;

        return Level >= target.Level;
    }

    private void OnMouseDown()
    {
        _gameController?.OnUnitClicked(this);
    }
}