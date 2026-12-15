using System.Threading;
using Cysharp.Threading.Tasks;

namespace ZooWorld.Gameplay.Animals
{
    public interface IBodyPrefabLoader
    {
        UniTask<AnimalBody> LoadAsync(string key, CancellationToken cancellation);
        void Unload(string key);
    }
}
