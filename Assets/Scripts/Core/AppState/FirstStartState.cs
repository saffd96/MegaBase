using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Core.AppState
{
    public sealed class FirstStartState : IAppState
    {
        public async UniTask Enter(AppStateMachine fsm, CancellationToken ct)
        {
            Debug.Log("[App] FirstStart");
            Game.Core.Flow.FlowContextLocator.Instance.Bus.Publish(new AppInitializedEvent());
            await UniTask.Yield();
        }
        public UniTask Exit(CancellationToken ct) => UniTask.CompletedTask;
    }
}
