using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode.Stubs {
    public sealed class StubAnimalCatalog : IAnimalCatalog {
        private readonly IReadOnlyList<IAnimalConfig> _animals;

        public StubAnimalCatalog(params IAnimalConfig[] animals) {
            _animals = animals;
        }

        public UniTask<IReadOnlyList<IAnimalConfig>> LoadAsync(CancellationToken cancellation) {
            return UniTask.FromResult(_animals);
        }
    }
}
