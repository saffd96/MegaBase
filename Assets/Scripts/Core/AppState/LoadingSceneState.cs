using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.SceneManagement;

namespace Game.Core.AppState
{
    public sealed class LoadingSceneState : IAppState
    {
        private readonly string _scene;
        public LoadingSceneState(string scene) { _scene = scene; }

        public async UniTask Enter(AppStateMachine fsm, CancellationToken ct)
        {
            var op = SceneManager.LoadSceneAsync(_scene);
            while (!op.isDone) await UniTask.Yield();
            Game.Core.Flow.FlowContextLocator.Instance.Bus.Publish(new SceneLoadedEvent(_scene));
        }

        public UniTask Exit(CancellationToken ct) => UniTask.CompletedTask;
    }
}
