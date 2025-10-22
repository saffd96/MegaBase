using System.Threading;
using Cysharp.Threading.Tasks;

namespace Game.Core.AppState
{
    public sealed class GameplayState : IAppState
    {
        public UniTask Enter(AppStateMachine fsm, CancellationToken ct)
        {
            Game.Core.Flow.FlowContextLocator.Instance.Bus.Publish(new GameplayStartedEvent());
            return UniTask.CompletedTask;
        }
        public UniTask Exit(CancellationToken ct) => UniTask.CompletedTask;
    }
}
