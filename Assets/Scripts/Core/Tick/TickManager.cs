using Game.Core.Tick;

namespace Game.Core.Flow
{
    public sealed class TickManager
    {
        private readonly GameFlow _flow;
        public TickManager(GameFlow flow) { _flow = flow; }
        public void Tick(TickPhase phase, float dt) => _flow?.DoPhase(phase, dt);
    }
}
