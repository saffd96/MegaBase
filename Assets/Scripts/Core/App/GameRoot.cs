using UnityEngine;
using Cysharp.Threading.Tasks;
using Game.Core.Flow;
using Game.Core.Tick;

namespace Game.App
{
    [DefaultExecutionOrder(-10000)]
    public sealed class GameRoot : MonoBehaviour
    {
        private GameFlow _flow;

        private void Awake()
        {
            DontDestroyOnLoad(gameObject);
            _flow = new GameFlow();
            _flow.Init().Forget();
        }

        private void Update()
        {
            var dt = Time.deltaTime;
            _flow?.TickManager?.Tick(TickPhase.Early, dt);
            _flow?.TickManager?.Tick(TickPhase.Physics, dt);
            _flow?.TickManager?.Tick(TickPhase.Logic, dt);
            _flow?.TickManager?.Tick(TickPhase.Late, dt);
        }

        private void LateUpdate()
        {
            _flow?.TickManager?.Tick(TickPhase.Render, Time.deltaTime);
        }

        private void OnDestroy()
        {
            _flow?.Dispose();
        }
    }
}
