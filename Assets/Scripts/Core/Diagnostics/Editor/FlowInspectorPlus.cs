#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using Game.Core.Flow;
using Game.Core.Diagnostics;
using System.Collections.Generic;

public sealed class FlowInspectorPlus : EditorWindow
{
    private float _fps, _dt;
    private Dictionary<string,double> _ph = new();
    private Dictionary<string,double> _mm = new();
    private Vector2 _scroll;

    [MenuItem("Window/Runtime Framework/Flow Inspector+")]
    public static void Open()
    {
        var w = GetWindow<FlowInspectorPlus>();
        w.titleContent = new GUIContent("Flow Inspector+");
        w.Show();
    }

    private void OnEnable()
    {
        EditorApplication.playModeStateChanged += OnPlayModeChanged;
        TryHook();
    }

    private void OnDisable()
    {
        EditorApplication.playModeStateChanged -= OnPlayModeChanged;
        Unhook();
    }

    private void OnPlayModeChanged(PlayModeStateChange st)
    {
        if (st == PlayModeStateChange.EnteredPlayMode)
        {
            Unhook();
            TryHook();
        }
    }

    private void TryHook()
    {
        var ctx = FlowContextLocator.Instance;
        if (ctx == null) return;
        ctx.Bus.Subscribe<TelemetryFrameEvent>(OnTelemetry);
    }

    private void Unhook()
    {
        var ctx = FlowContextLocator.Instance;
        if (ctx == null) return;
        ctx.Bus.Unsubscribe<TelemetryFrameEvent>(OnTelemetry);
    }

    private void OnTelemetry(TelemetryFrameEvent e)
    {
        _fps = e.Fps; _dt = e.Dt;
        _ph = e.PhaseMs; _mm = e.ModuleMs;
        Repaint();
    }

    private void OnGUI()
    {
        GUILayout.Label("Runtime Status", EditorStyles.boldLabel);
        EditorGUILayout.LabelField("FPS", _fps.ToString("F1"));
        EditorGUILayout.LabelField("Δt (ms)", (_dt*1000f).ToString("F2"));
        GUILayout.Space(6);
        _scroll = GUILayout.BeginScrollView(_scroll);
        GUILayout.Label("Phases (ms):", EditorStyles.boldLabel);
        foreach (var kv in _ph) EditorGUILayout.LabelField(kv.Key, kv.Value.ToString("F3"));
        GUILayout.Space(6);
        GUILayout.Label("Modules (ms):", EditorStyles.boldLabel);
        foreach (var kv in _mm) EditorGUILayout.LabelField(kv.Key, kv.Value.ToString("F3"));
        GUILayout.EndScrollView();
    }
}
#endif
