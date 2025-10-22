using Game.Core.Flow;
using UnityEngine.SceneManagement;

namespace Core.SceneScripts
{
    public interface ISceneModule
    {
        void RegisterToFlow(FlowContext ctx);
        void UnregisterFromFlow(FlowContext ctx);
        void OnSceneLoaded(Scene scene, FlowContext ctx);
    }
}
