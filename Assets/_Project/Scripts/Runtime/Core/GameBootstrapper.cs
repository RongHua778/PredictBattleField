using PredictBattleField.Battle;
using UnityEngine;

namespace PredictBattleField.Core
{
    public sealed class GameBootstrapper : MonoBehaviour
    {
        [SerializeField] private BattleConfig defaultBattleConfig;

        public ServiceRegistry Services { get; private set; }
        public GameLoopState State { get; private set; } = GameLoopState.None;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            Bootstrap();
        }

        private void Bootstrap()
        {
            State = GameLoopState.Bootstrapping;

            Services = new ServiceRegistry();
            Services.Register<IBattleSimulator>(new BattleSimulator());

            State = defaultBattleConfig == null
                ? GameLoopState.MainMenu
                : GameLoopState.PreparingBattle;
        }
    }
}

