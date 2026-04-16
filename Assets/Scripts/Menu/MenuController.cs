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

    [SerializeField] private Button easyButton;
    [SerializeField] private Button mediumButton;
    [SerializeField] private Button hardButton;

    [Header("Controllers")]
    [SerializeField] private GameController gameController;
    [SerializeField] private BotAI botController;

    private void Awake()
    {
        BindButtons();
    }

    public void OpenMenu()
    {
        mainMenuPanel.SetActive(true);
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
    }

    // =========================
    // BUTTON METHODS
    // =========================

    private void OnSinglePlayerClicked()
    {
        //mainMenuPanel.SetActive(false);
        botSelectionPanel.SetActive(true);
    }

    private void OnTwoPlayersClicked()
    {
        gameController.SetGameMode(GameMode.PvP);
        CloseAllMenus();
        
        gameController.StartGame();
    }

    private void OnBotSelected(BotDifficulty difficulty)
    {
        botController.SetDifficulty(difficulty);
        gameController.SetGameMode(GameMode.PvE);
        
        gameController.StartGame();
        CloseAllMenus();
    }

    private void CloseAllMenus()
    {
        mainMenuPanel.SetActive(false);
        botSelectionPanel.SetActive(false);
    }
}