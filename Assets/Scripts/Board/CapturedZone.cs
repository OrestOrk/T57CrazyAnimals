using UnityEngine;
using System.Collections.Generic;

public class CapturedZone : MonoBehaviour
{
    [Header("Налаштування зони захоплених")]
    [SerializeField] private PlayerType _owner;                    // Для кого ця зона
    [SerializeField] private Transform _startPoint;                // Точка, де стоїть перша (права) фігура
    [SerializeField] private float _spacing = 1.2f;                // Відстань між фігурами по X
    [SerializeField] private float _yOffset = -0.5f;               // Невелике зміщення по Y (для краси)

    private readonly List<UnitController> _capturedUnits = new List<UnitController>();

    /// <summary>
    /// Додає захоплену фігуру в зону і відразу розміщує її
    /// </summary>
    public void AddCapturedUnit(UnitController unitСontroller)
    {
        if (unitСontroller == null) return;

        unitСontroller.gameObject.SetActive(true);           // на всяк випадок
        _capturedUnits.Add(unitСontroller);

        RearrangeUnits();
    }

    /// <summary>
    /// Видаляє фігуру зі списку захоплених (коли гравець ставить її назад у ловушку/паску)
    /// </summary>
    public void RemoveCapturedUnit(UnitController unitСontroller)
    {
        if (unitСontroller == null) return;

        _capturedUnits.Remove(unitСontroller);
        RearrangeUnits();
    }

    /// <summary>
    /// Перераховує позиції всіх захоплених фігур горизонтально
    /// Остання додана фігура — найправіша (біля _startPoint)
    /// </summary>
    private void RearrangeUnits()
    {
        for (int i = 0; i < _capturedUnits.Count; i++)
        {
            UnitController unitСontroller = _capturedUnits[i];

            // Розраховуємо позицію: чим більший індекс — тим лівіше
            float xOffset = -i * _spacing;
            Vector3 newPosition = _startPoint.position + new Vector3(xOffset, _yOffset, 0);

            // Плавно переміщуємо (або можна без твіну, якщо не потрібно)
            unitСontroller.transform.position = newPosition;

            // Орієнтація — дивиться "в бік поля" (опціонально)
            unitСontroller.transform.rotation = Quaternion.Euler(0, _owner == PlayerType.Player1 ? 0 : 180, 0);
        }
    }

    /// <summary>
    /// Повертає список захоплених фігур (для GameController)
    /// </summary>
    public IReadOnlyList<UnitController> GetCapturedUnits()
    {
        return _capturedUnits.AsReadOnly();
    }

    /// <summary>
    /// Очищає всю зону (наприклад, при рестарті)
    /// </summary>
    public void Clear()
    {
        _capturedUnits.Clear();
    }
}