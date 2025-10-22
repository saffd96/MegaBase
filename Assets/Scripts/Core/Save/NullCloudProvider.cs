using Cysharp.Threading.Tasks;

namespace Game.Core.Save
{
    public sealed class NullCloudProvider : ICloudSaveProvider
    {
        public bool IsAvailable => false;
        public UniTask<bool> UploadAsync(string slot, byte[] bytes) => UniTask.FromResult(false);
        public UniTask<(bool ok, byte[] bytes)> DownloadAsync(string slot) => UniTask.FromResult((false, (byte[])null));
    }
}
