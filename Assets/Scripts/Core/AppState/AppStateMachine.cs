using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Core.Flow;

namespace Game.Core.AppState
{
    public interface IAppState
    {
        UniTask Enter(AppStateMachine fsm, CancellationToken ct);
        UniTask Exit(CancellationToken ct);
    }

    public sealed class AppStateMachine
    {
        private readonly FlowContext _ctx;
        private IAppState _current;

        public AppStateMachine(FlowContext ctx) { _ctx = ctx; }

        public async UniTask SwitchTo(IAppState next, CancellationToken ct = default)
        {
            if (_current != null) await _current.Exit(ct);
            _current = next;
            await _current.Enter(this, ct);
        }
    }

    public readonly struct AppInitializedEvent { }
    public readonly struct SceneLoadedEvent { public readonly string Name; public SceneLoadedEvent(string n)=>Name=n; }
    public readonly struct GameplayStartedEvent { }
}
