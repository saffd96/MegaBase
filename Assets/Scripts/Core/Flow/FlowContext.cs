using Core.SceneScripts;
using Game.Core.Tick;
using Game.Core.Config;
using Game.Core.Diagnostics;
using Game.Core.Save;

namespace Game.Core.Flow
{
    public sealed class FlowContext
    {
        public FlowBus Bus { get; }
        public TickManager Ticks { get; }
        public ModuleManager Modules { get; }
        public ConfigRegistry Configs { get; }
        public SceneBindingModule SceneBinding { get; }
        public TelemetryModule Telemetry { get; }
        public SaveModule Save { get; }

        public FlowContext(FlowBus bus, TickManager ticks, ModuleManager modules, ConfigRegistry cfg, SceneBindingModule sceneBinding, TelemetryModule telemetry, SaveModule save)
        {
            Bus = bus; Ticks = ticks; Modules = modules; Configs = cfg; SceneBinding = sceneBinding; Telemetry = telemetry; Save = save;
            FlowContextLocator.Instance = this;
        }
    }

    public static class FlowContextLocator
    {
        public static FlowContext Instance { get; internal set; }
    }
}
