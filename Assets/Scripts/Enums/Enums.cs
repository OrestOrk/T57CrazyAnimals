// Enums.cs (окремий файл)
public enum PlayerType
{
    Player1,
    Player2
}

public enum UnitType
{
    Mouse = 1,
    Cat = 2,
    Dog = 3,
    Wolf = 4,
    Leopard = 5,
    Tiger = 6,
    Lion = 7,
    Elephant = 8
}

public enum TileType
{
    Normal,
    Water,
    Trap_Player1,
    Trap_Player2,
    Base_Player1,
    Base_Player2
}

public enum UnitState
{
    Board,
    Captured,
    InTrap
}

public enum BotDifficulty
{
    Easy,   // повністю випадковий
    Medium,  // можна розширити пізніше
    Hard
}

public enum GameMode
{
    PvP,
    PvE
}

public enum GameState
{
    Menu,
    Battle,
}