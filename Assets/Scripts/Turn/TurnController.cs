using System;

public class TurnController
{
    public PlayerType CurrentPlayer { get; private set; }

    private GameMode _gameMode;
    private BotAI _botAI;

    public event Action<PlayerType> OnTurnChanged;

    public TurnController(GameMode gameMode, BotAI botAI)
    {
        _gameMode = gameMode;
        _botAI = botAI;

        CurrentPlayer = PlayerType.Player1;
    }

    public void StartGame()
    {
        CurrentPlayer = PlayerType.Player1;
        OnTurnChanged?.Invoke(CurrentPlayer);

        HandleBotTurn();
    }

    public void EndTurn()
    {
        CurrentPlayer = CurrentPlayer == PlayerType.Player1
            ? PlayerType.Player2
            : PlayerType.Player1;

        OnTurnChanged?.Invoke(CurrentPlayer);

        HandleBotTurn();
    }

    private void HandleBotTurn()
    {
        if (_gameMode == GameMode.PvE &&
            CurrentPlayer == PlayerType.Player2 &&
            _botAI != null)
        {
            _botAI.StartBotTurn();
        }
    }
}