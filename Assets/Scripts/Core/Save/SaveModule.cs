using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using Cysharp.Threading.Tasks;
using Game.Core.Flow;
using UnityEngine;

namespace Game.Core.Save
{
    public sealed class SaveModule : IModule
    {
        private FlowContext _ctx;
        private readonly Dictionary<string, Func<object>> _writers = new();
        private readonly Dictionary<string, Action<object>> _readers = new();
        private ICloudSaveProvider _cloud = new NullCloudProvider();

        public UniTask InitializeAsync(FlowContext ctx, System.Threading.CancellationToken ct)
        {
            _ctx = ctx;
            ctx.Bus.Subscribe<SaveRequestedEvent>(e => SaveAsync(e.Slot).Forget());
            ctx.Bus.Subscribe<LoadRequestedEvent>(e => LoadAsync(e.Slot).Forget());
            return UniTask.CompletedTask;
        }

        public void Register<T>(string key, Func<T> capture, Action<T> apply) where T : class, ISaveData
        {
            _writers[key] = () => capture();
            _readers[key] = o => { if (o is T t) apply(t); };
        }

        public void RegisterRef<T>(string key, Func<T> capture, Action<T> apply) where T : class, ISaveData
            => Register(key, capture, apply);

        private string PathFor(string slot) => Path.Combine(Application.persistentDataPath, $"{slot}.sav");

        private async UniTaskVoid SaveAsync(string slot)
        {
            var doc = new Dictionary<string, object>();
            foreach (var kv in _writers) doc[kv.Key] = kv.Value();

            var json = JsonUtility.ToJson(new Wrapper(doc));
            var bytes = Encoding.UTF8.GetBytes(json);
            File.WriteAllBytes(PathFor(slot), bytes);
            if (_cloud.IsAvailable) await _cloud.UploadAsync(slot, bytes);
            _ctx.Bus.Publish(new SaveCompletedEvent(slot));
        }

        private async UniTaskVoid LoadAsync(string slot)
        {
            byte[] bytes = null;
            var path = PathFor(slot);
            if (File.Exists(path)) bytes = File.ReadAllBytes(path);
            else if (_cloud.IsAvailable)
            {
                var (ok, cloud) = await _cloud.DownloadAsync(slot);
                if (ok) bytes = cloud;
            }

            if (bytes != null)
            {
                var json = Encoding.UTF8.GetString(bytes);
                var wrap = JsonUtility.FromJson<Wrapper>(json);
                if (wrap != null && wrap.Map != null)
                {
                    foreach (var kv in wrap.Map)
                        if (_readers.TryGetValue(kv.Key, out var apply)) apply(kv.Value);
                }
                _ctx.Bus.Publish(new LoadCompletedEvent(slot, true));
            }
            else
            {
                _ctx.Bus.Publish(new LoadCompletedEvent(slot, false));
            }
        }

        [Serializable] private sealed class Wrapper { public Dictionary<string, object> Map; public Wrapper(Dictionary<string, object> m){Map=m;} }

        public void TickEarly(float dt) { } public void TickLogic(float dt) { }
        public void TickLate(float dt) { } public void TickRender(float dt) { }
        public void Enable() { } public void Disable() { } public void Dispose() { }
    }
}
