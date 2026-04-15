using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class TurnView : MonoBehaviour
{
    [SerializeField] private Text _turnText;

    private void Start()
    {
        GameController.OnTurnChanged += UpdateTurnText;
    }

    private void OnDestroy()
    {
        GameController.OnTurnChanged -= UpdateTurnText;
    }

    private void UpdateTurnText(PlayerType player)
    {
        string newText = player == PlayerType.Player1
            ? "PLAYER 1's Turn"
            : "PLAYER 2's Turn";

        AnimateTextChange(newText, player);
    }

    private void AnimateTextChange(string newText, PlayerType player)
    {
        // 🔥 убиваємо попередні анімації (важливо)
        _turnText.DOKill();
        _turnText.transform.DOKill();

        Sequence seq = DOTween.Sequence();

        // Fade out
        seq.Append(_turnText.DOFade(0f, 0.2f));

        // Зміна тексту
        seq.AppendCallback(() =>
        {
            _turnText.text = newText;

            // (опціонально) колір гравця
            _turnText.color = player == PlayerType.Player1
                ? Color. yellow
                : Color.red;
        });

        // Fade in
        seq.Append(_turnText.DOFade(1f, 0.2f));

        // Punch scale (ефект "поп")
        seq.Join(_turnText.transform
            .DOPunchScale(Vector3.one * 0.2f, 0.3f, 10, 1));
    }
}