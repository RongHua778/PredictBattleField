namespace PredictBattleField.Battle
{
    public enum BattlePhase
    {
        NotStarted = 0,
        Setup = 10,
        RoundStart = 20,
        TurnStart = 30,
        Acting = 40,
        TurnEnd = 50,
        RoundEnd = 60,
        Finished = 100
    }
}

