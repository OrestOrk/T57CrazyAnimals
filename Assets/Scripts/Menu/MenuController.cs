using UnityEngine;
using UnityEngine.UI;

public class MenuController : MonoBehaviour
{
    [Header("Panels")]
    [SerializeField] private GameObject mainMenuPanel;
    [SerializeField] private GameObject botSelectionPanel;
    
    [Header("Buttons")]
    [SerializeField] private Button singlePlayerButton;
    [SerializeField] private Button twoPlayersButton;

    [Header("Bot WindowButtons")]
    [SerializeField] private Button easyButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button hardButton;

    [SerializeField] private Button exitToMenuButton;//Go To Menu
    [SerializeField] private Button closeBotSelectionButton;
    
    [Header("Controllers")]
    [SerializeField] private GameController gameController;
    [SerializeField] private BotAI botController;
    [SerializeField] private FadeWindow _fadeWindow;
    
    private void Awake()
    {
        BindButtons();
    }

    public void OpenMenu()
    {
        _fadeWindow.ShowFade();

        Invoke(nameof(OpenMenuPanel), 1f);
    }

    private void OpenMenuPanel()
    {
        mainMenuPanel.SetActive(true);
    }

    private void CloseBotSelectionPanel()
    {
        botSelectionPanel.SetActive(false);
        AudioController.Instance.PlayButtonSound();
    }
    
    private void BindButtons()
    {
        // Головне меню
        singlePlayerButton.onClick.AddListener(OnSinglePlayerClicked);
        twoPlayersButton.onClick.AddListener(OnTwoPlayersClicked);

        // Вибір складності
        easyButton.onClick.AddListener(() => OnBotSelected(BotDifficulty.Easy));
        mediumButton.onClick.AddListener(() => OnBotSelected(BotDifficulty.Medium));
        hardButton.onClick.AddListener(() => OnBotSelected(BotDifficulty.Hard));
        closeBotSelectionButton.onClick.AddListener(CloseBotSelectionPanel);
        
        exitToMenuButton.onClick.AddListener(() =>
        {
            OpenMenu();
            gameController.GameOver();
            
            AudioController.Instance.PlayButtonSound();
        });
    }

    // =========================
    // BUTTON METHODS
    // =========================

    private void OnSinglePlayerClicked()
    {
        //mainMenuPanel.SetActive(false);
        botSelectionPanel.SetActive(true);
        
        AudioController.Instance.PlayButtonSound();
    }

    private void OnTwoPlayersClicked()
    {
        gameController.SetGameMode(GameMode.PvP);
        
        gameController.StartGame();
        
        _fadeWindow.ShowFade();
        
        Invoke(nameof(CloseAllMenus),1f);
        
        AudioController.Instance.PlayButtonSound();
    }

    private void OnBotSelected(BotDifficulty difficulty)
    {
        botController.SetDifficulty(difficulty);
        gameController.SetGameMode(GameMode.PvE);
        
        gameController.StartGame();
        
        _fadeWindow.ShowFade();
        
        Invoke(nameof(CloseAllMenus),1f);
        
        AudioController.Instance.PlayButtonSound();
    }

    private void CloseAllMenus()
    {
        mainMenuPanel.SetActive(false);
        botSelectionPanel.SetActive(false);
    }
}