using Cysharp.Threading.Tasks;

namespace Game.Core.Save
{
    public interface ICloudSaveProvider
    {
        bool IsAvailable { get; }
        UniTask<bool> UploadAsync(string slot, byte[] bytes);
        UniTask<(bool ok, byte[] bytes)> DownloadAsync(string slot);
    }
}
