using Game.Core.Flow;
using Cysharp.Threading.Tasks;
using System.Threading;
using UnityEngine;
using UnityEngine.UI;
using Game.Core.Diagnostics;
using System.Text;

namespace Game.Core.DiagnosticsRuntime
{
    public sealed class RuntimeInspectorModule : IModule
    {
        private Text _text;
        private readonly StringBuilder _sb = new StringBuilder();

        public UniTask InitializeAsync(FlowContext ctx, CancellationToken ct)
        {
#if UNITY_EDITOR
            if (Application.isEditor) return UniTask.CompletedTask;
#endif
            if (!Debug.isDebugBuild) return UniTask.CompletedTask;

            var goCanvas = new GameObject("[RuntimeInspector]");
            var canvas = goCanvas.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            Object.DontDestroyOnLoad(goCanvas);

            var goText = new GameObject("Text");
            goText.transform.SetParent(goCanvas.transform);
            _text = goText.AddComponent<Text>();
            _text.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            _text.fontSize = 14; _text.color = Color.white;
            _text.alignment = TextAnchor.UpperLeft;
            _text.raycastTarget = false;
            var r = _text.rectTransform;
            r.anchorMin = Vector2.zero; r.anchorMax = new Vector2(0,1);
            r.pivot = new Vector2(0,1); r.anchoredPosition = new Vector2(10,-10);
            _text.horizontalOverflow = HorizontalWrapMode.Overflow;
            _text.verticalOverflow = VerticalWrapMode.Overflow;

            ctx.Bus.Subscribe<TelemetryFrameEvent>(OnTel);
            return UniTask.CompletedTask;
        }

        private void OnTel(TelemetryFrameEvent e)
        {
            _sb.Clear();
            _sb.AppendLine("Runtime Status");
            _sb.Append("FPS: ").AppendLine(e.Fps.ToString("F1"));
            _sb.Append("Δt (ms): ").AppendLine((e.Dt*1000f).ToString("F2"));
#if !UNITY_EDITOR
            _sb.Append("GC: ").Append((e.GC/1048576f).ToString("F1")).AppendLine(" MB");
#endif
            _sb.AppendLine().AppendLine("Phases (ms):");
            foreach (var kv in e.PhaseMs) _sb.Append(kv.Key).Append(": ").Append(kv.Value.ToString("F3")).AppendLine();
            _sb.AppendLine().AppendLine("Modules (ms):");
            foreach (var kv in e.ModuleMs) _sb.Append(kv.Key).Append(": ").Append(kv.Value.ToString("F3")).AppendLine();

            if (_text) _text.text = _sb.ToString();
        }

        public void TickEarly(float dt) { } public void TickLogic(float dt) { }
        public void TickLate(float dt) { } public void TickRender(float dt) { }
        public void Enable() { } public void Disable() { } public void Dispose() { }
    }
}
