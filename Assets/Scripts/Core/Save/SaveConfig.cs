using UnityEngine;

namespace Game.Core.Save
{
    [CreateAssetMenu(menuName="Runtime/Save Config")]
    public sealed class SaveConfig : ScriptableObject
    {
        public string AppId = "com.company.app";
        public bool UseCompression = true;
        public bool UseEncryption = true;
        public int BackupCount = 2;
        public float AutoSaveIntervalSec = 0f;
    }
}
