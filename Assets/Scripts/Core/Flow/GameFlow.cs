using System.Collections.Generic;
using System.Threading;
using Core.SceneScripts;
using Cysharp.Threading.Tasks;
using Game.Core.AppState;
using Game.Core.Config;
using Game.Core.Diagnostics;
using Game.Core.Save;
using Game.Core.Tick;

namespace Game.Core.Flow
{
    public sealed class GameFlow
    {
        public TickManager TickManager { get; private set; }
        private FlowContext _ctx;
        private ModuleManager _modules;
        private AppStateMachine _states;

        public async UniTaskVoid Init()
        {
            var bus = new FlowBus();
            TickManager = new TickManager(this);
            _modules = new ModuleManager();
            var cfg = new ConfigRegistry();
            var telemetry = new TelemetryModule();
            var sceneBinding = new SceneBindingModule();
            var save = new SaveModule();

            _ctx = new FlowContext(bus, TickManager, _modules, cfg, sceneBinding, telemetry, save);

            var baseModules = new List<IModule>
            {
                sceneBinding,
                telemetry,
                save,
                new Game.Core.DiagnosticsRuntime.RuntimeInspectorModule()
            };
            await _modules.RegisterManyAsync(baseModules, _ctx, CancellationToken.None);

            _states = new AppStateMachine(_ctx);
            await _states.SwitchTo(new FirstStartState());
            await _states.SwitchTo(new LoadingSceneState("MainScene"));
            await _states.SwitchTo(new GameplayState());
        }

        public void Dispose()
        {
            _modules?.Dispose();
        }

        internal void DoPhase(TickPhase phase, float dt)
        {
            switch (phase)
            {
                case TickPhase.Early:  _modules.TickEarly(dt); break;
                case TickPhase.Physics:_modules.TickPhysics(dt); break;
                case TickPhase.Logic:  _modules.TickLogic(dt); break;
                case TickPhase.Late:   _modules.TickLate(dt); break;
                case TickPhase.Render: _modules.TickRender(dt); break;
            }
        }
    }
}
