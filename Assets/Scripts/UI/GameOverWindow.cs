using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;
public class GameOverWindow : BaseWindow
{
    [Header("UI Components")]
    [SerializeField] private Text winnerText;
    [SerializeField] private GameController _gameController;
    [SerializeField] private MenuController _menuController;

    [Header("Animation Settings")]
    private float duration = 0.5f;
    private Ease showEase = Ease.OutBack; // Ефект "пружини" при появі

    [Header("Buttons")]
    [SerializeField] private Button restartButton;
    [SerializeField] private Button mainMenuButton;

    private void Awake()
    {
        base.Awake();
        if (canvasGroup == null) canvasGroup = GetComponent<CanvasGroup>();
        
        restartButton.onClick.AddListener(RestartGame);
        mainMenuButton.onClick.AddListener(BackToMainMenu);

        // Початковий стан
        canvasGroup.alpha = 0f;
        _gameController.OnGameOver += HandleShow;
    }

    [SerializeField] private float showDelay = 1.5f; // Наприклад, затримка 1.5 секунди

    private void HandleShow(string winner)
    {
        winnerText.text = winner;
        Open();
    }


    private void RestartGame()
    {
        Close(()=> _gameController.StartGame());
        //Audio
        AudioController.Instance.PlayButtonSound();
    }

    private void BackToMainMenu()
    {
        Close(() => _menuController.OpenMenu());
        //Audio
        AudioController.Instance.PlayButtonSound();
    }

    private void OnDestroy()
    {
        _gameController.OnGameOver -= HandleShow;
    }
}