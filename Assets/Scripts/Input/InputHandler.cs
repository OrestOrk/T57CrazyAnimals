using UnityEngine;

public class InputHandler : MonoBehaviour
{
    [Header("Налаштування")]
    [SerializeField] private Camera _mainCamera;
    [SerializeField] private LayerMask _unitLayer;      // шар для юнітів
    [SerializeField] private LayerMask _tileLayer;      // шар для тайлів

    [SerializeField] private GameController _gameController;


    private void Update()
    {
        if (_gameController.GameState != GameState.Battle)
        {
            return;
        }
        
        if (Input.GetMouseButtonDown(0)) // Ліва кнопка миші
        {
            HandleClick();
        }
    }

    private void HandleClick()
    {
        Vector2 mouseWorldPos = _mainCamera.ScreenToWorldPoint(Input.mousePosition);

        RaycastHit2D[] hits = Physics2D.RaycastAll(mouseWorldPos, Vector2.zero);

        UnitController clickedUnit = null;
        Tile clickedTile = null;

        foreach (var hit in hits)
        {
            if (((1 << hit.collider.gameObject.layer) & _unitLayer) != 0)
            {
                clickedUnit = hit.collider.GetComponent<UnitController>();
            }

            if (((1 << hit.collider.gameObject.layer) & _tileLayer) != 0)
            {
                clickedTile = hit.collider.GetComponent<Tile>();
            }
        }

        // 🔥 логіка
        if (clickedUnit != null)
        {
            _gameController.OnUnitClicked(clickedUnit);
            //return;
        }

        if (clickedTile != null)
        {
            _gameController.OnTileClicked(clickedTile);
        }
    }
}