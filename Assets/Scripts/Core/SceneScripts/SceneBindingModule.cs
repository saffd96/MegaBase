using Cysharp.Threading.Tasks;
using Game.Core.Flow;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace Core.SceneScripts
{
    public sealed class SceneBindingModule : IModule
    {
        private FlowContext _ctx;

        public UniTask InitializeAsync(FlowContext ctx, System.Threading.CancellationToken ct)
        {
            _ctx = ctx;
            SceneManager.sceneLoaded += OnSceneLoaded;
            RegisterExisting();
            return UniTask.CompletedTask;
        }

        private void RegisterExisting()
        {
#if UNITY_2022_2_OR_NEWER
            var roots = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
#else
            var roots = Object.FindObjectsOfType<MonoBehaviour>();
#endif
            foreach (var mb in roots)
                if (mb is ISceneModule sm) sm.RegisterToFlow(_ctx);
        }

        private void OnSceneLoaded(Scene s, LoadSceneMode m)
        {
#if UNITY_2022_2_OR_NEWER
            var roots = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
#else
            var roots = Object.FindObjectsOfType<MonoBehaviour>();
#endif
            foreach (var mb in roots)
                if (mb is ISceneModule sm) sm.OnSceneLoaded(s, _ctx);
        }

        public void TickEarly(float dt) { } public void TickLogic(float dt) { }
        public void TickLate(float dt) { } public void TickRender(float dt) { }
        public void Enable() { } public void Disable() { }
        public void Dispose()
        {
            SceneManager.sceneLoaded -= OnSceneLoaded;
#if UNITY_2022_2_OR_NEWER
            var roots = Object.FindObjectsByType<MonoBehaviour>(FindObjectsSortMode.None);
#else
            var roots = Object.FindObjectsOfType<MonoBehaviour>();
#endif
            foreach (var mb in roots)
                if (mb is ISceneModule sm) sm.UnregisterFromFlow(_ctx);
        }
    }
}
