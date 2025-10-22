using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using Game.Core.Diagnostics;

namespace Game.Core.Flow
{
    public interface IModule
    {
        UniTask InitializeAsync(FlowContext ctx, CancellationToken ct);
        void Enable();
        void Disable();
        void Dispose();
        void TickEarly(float dt);
        void TickLogic(float dt);
        void TickLate(float dt);
        void TickRender(float dt);
    }

    public interface IPhysicsUpdatable
    {
        void TickPhysics(float dt);
    }

    public sealed class ModuleManager
    {
        private readonly List<IModule> _modules = new();
        private TelemetryModule _telemetry;

        public async UniTask RegisterManyAsync(IEnumerable<IModule> modules, FlowContext ctx, CancellationToken ct)
        {
            _telemetry = ctx.Telemetry;
            foreach (var m in modules)
            {
                _modules.Add(m);
                await m.InitializeAsync(ctx, ct);
                m.Enable();
            }
        }

        public void TickPhase(string phaseName, Action<IModule> call)
        {
            _telemetry?.BeginPhase(phaseName);
            for (int i = 0; i < _modules.Count; i++)
            {
                var m = _modules[i];
                _telemetry?.BeginModule(m.GetType().Name);
                call(m);
                _telemetry?.EndModule(m.GetType().Name);
            }
            _telemetry?.EndPhase(phaseName);
        }

        public void TickEarly(float dt)  => TickPhase("Early",  m => m.TickEarly(dt));
        public void TickPhysics(float dt)=> TickPhase("Physics",m => { if (m is IPhysicsUpdatable p) p.TickPhysics(dt); else m.TickEarly(0f); });
        public void TickLogic(float dt)  => TickPhase("Logic",  m => m.TickLogic(dt));
        public void TickLate(float dt)   => TickPhase("Late",   m => m.TickLate(dt));
        public void TickRender(float dt) => TickPhase("Render", m => m.TickRender(dt));

        public void Dispose()
        {
            for (int i=_modules.Count-1;i>=0;--i) { _modules[i].Disable(); _modules[i].Dispose(); }
            _modules.Clear();
        }
    }
}
