namespace PredictBattleField.Battle
{
    public interface IBattleRule
    {
        void Apply(BattleState state);
    }
}

