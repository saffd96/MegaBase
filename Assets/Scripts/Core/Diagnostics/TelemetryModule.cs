using System.Collections.Generic;
using System.Diagnostics;
using Cysharp.Threading.Tasks;
using System.Threading;
using Game.Core.Flow;

namespace Game.Core.Diagnostics
{
    public readonly struct TelemetryFrameEvent
    {
        public readonly float Fps;
        public readonly float Dt;
        public readonly long GC;
        public readonly Dictionary<string, double> PhaseMs;
        public readonly Dictionary<string, double> ModuleMs;
        public TelemetryFrameEvent(float fps, float dt, long gc, Dictionary<string,double> ph, Dictionary<string,double> mm)
        { Fps=fps; Dt=dt; GC=gc; PhaseMs=ph; ModuleMs=mm; }
    }

    public sealed class TelemetryModule : IModule
    {
        private readonly Stopwatch _sw = new();
        private float _accum; private int _frames; private float _fps;
        private readonly Dictionary<string, double> _phases = new();
        private readonly Dictionary<string, double> _modules = new();
        private static readonly Dictionary<string,double> phCache = new();
        private static readonly Dictionary<string,double> mmCache = new();
        private FlowContext _ctx;

        public UniTask InitializeAsync(FlowContext ctx, CancellationToken ct) { _ctx = ctx; return UniTask.CompletedTask; }

        public void BeginPhase(string name) { _sw.Restart(); }
        public void EndPhase(string name) { _sw.Stop(); _phases[name] = _sw.Elapsed.TotalMilliseconds; }
        public void BeginModule(string typeName) { _sw.Restart(); }
        public void EndModule(string typeName) { _sw.Stop(); _modules[typeName] = _sw.Elapsed.TotalMilliseconds; }

        public void TickEarly(float dt) { }
        public void TickLogic(float dt)
        {
            _accum += dt; _frames++;
            if (_accum >= 0.5f) { _fps = _frames / _accum; _accum = 0f; _frames = 0; }

            phCache.Clear(); mmCache.Clear();
            foreach (var kv in _phases) phCache[kv.Key] = kv.Value;
            foreach (var kv in _modules) mmCache[kv.Key] = kv.Value;

            long gcBytes = System.GC.GetTotalMemory(false);

            _ctx.Bus.Publish(new TelemetryFrameEvent(_fps, dt, gcBytes, phCache, mmCache));
            _phases.Clear(); _modules.Clear();
        }
        public void TickLate(float dt) { }
        public void TickRender(float dt) { }
        public void Enable() { } public void Disable() { } public void Dispose() { }
    }
}
