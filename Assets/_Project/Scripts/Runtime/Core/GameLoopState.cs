namespace PredictBattleField.Core
{
    public enum GameLoopState
    {
        None = 0,
        Bootstrapping = 10,
        MainMenu = 20,
        PreparingBattle = 30,
        InBattle = 40,
        BattleResult = 50,
        Shutdown = 100
    }
}

