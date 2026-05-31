namespace PredictBattleField.Battle
{
    public interface IBattleSimulator
    {
        BattleState CreateBattle(BattleConfig config);
        BattleState CreateBattle(BattleConfig config, int randomSeed);
        void Step(BattleState state);
        void RunToEnd(BattleState state);
    }
}
