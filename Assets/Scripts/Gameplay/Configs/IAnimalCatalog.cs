using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;

namespace ZooWorld.Gameplay.Configs {
    public interface IAnimalCatalog {
        UniTask<IReadOnlyList<IAnimalConfig>> LoadAsync(CancellationToken cancellation);
    }
}
