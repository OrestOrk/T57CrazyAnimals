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
        // Просто викликаємо метод Show, він сам знає про затримку
        //Show(winner);
        winnerText.text = winner;
        Open();
    }

    /*public void Show(string winnerName)
    {
        gameOverPanel.SetActive(true);
        winnerText.text = $"{winnerName} WINS!";

        // Скидаємо стан перед анімацією
        canvasGroup.alpha = 0f;
        panelContent.localScale = Vector3.zero;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        // Анімація появи з затримкою
        // .SetDelay(showDelay) — додає паузу перед початком
        canvasGroup.DOFade(1f, duration)
            .SetDelay(showDelay)
            .SetUpdate(true);

        panelContent.DOScale(1f, duration)
            .SetDelay(showDelay)
            .SetEase(showEase)
            .SetUpdate(true)
            .OnComplete(() => {
                // Зупиняємо час лише ПІСЛЯ того, як вікно повністю з'явилося
                Time.timeScale = 0f;
                canvasGroup.interactable = true;
                canvasGroup.blocksRaycasts = true;
            });
    }
    
    public void Hide(System.Action onComplete = null)
    {
        Time.timeScale = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;

        // Анімація зникнення
        canvasGroup.DOFade(0f, duration).SetUpdate(true);
        panelContent.DOScale(0f, duration)
            .SetEase(Ease.InBack)
            .SetUpdate(true)
            .OnComplete(() => {
                gameOverPanel.SetActive(false);
                onComplete?.Invoke();
            });
    }*/

    private void RestartGame()
    {
       // Hide(() => _gameController.StartGame());
        Close(()=> _gameController.StartGame());
        //Audio
    }

    private void BackToMainMenu()
    {
        //Hide(() => _menuController.OpenMenu());
        Close(() => _menuController.OpenMenu());
        //Audio
    }

    private void OnDestroy()
    {
        _gameController.OnGameOver -= HandleShow;
    }
}