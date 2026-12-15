using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using VContainer.Unity;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Gameplay.Animals {
    public sealed class AnimalSpawner : IAsyncStartable {
        private readonly ISpawnConfig _config;
        private readonly IAnimalCatalog _catalog;
        private readonly AnimalBodyPool _bodies;
        private readonly AnimalFactory _factory;
        private readonly AnimalPopulation _population;
        private readonly IPlayArea _area;
        private readonly IRandom _random;

        public AnimalSpawner(
            ISpawnConfig config,
            IAnimalCatalog catalog,
            AnimalBodyPool bodies,
            AnimalFactory factory,
            AnimalPopulation population,
            IPlayArea area,
            IRandom random) {
            _config = config;
            _catalog = catalog;
            _bodies = bodies;
            _factory = factory;
            _population = population;
            _area = area;
            _random = random;
        }

        public async UniTask StartAsync(CancellationToken cancellation) {
            await SpawnEnabledAsync(cancellation).SuppressCancellationThrow();
        }

        private async UniTask SpawnEnabledAsync(CancellationToken cancellation) {
            var animals = await _catalog.LoadAsync(cancellation);
            var enabled = animals.Where(animal => animal.IsEnabled).ToArray();

            while (enabled.Length > 0) {
                await SpawnNextAsync(enabled, cancellation);
            }
        }

        private async UniTask SpawnNextAsync(IReadOnlyList<IAnimalConfig> animals, CancellationToken cancellation) {
            var config = _random.NextItem(animals);
            var interval = WaitIntervalAsync(cancellation);
            var loading = TryRentAsync(config.BodyKey, cancellation);

            await interval;
            var body = await loading;
            var position = _random.NextPointInside(_area.Bounds);

            if (body != null) {
                _population.Add(_factory.Create(config, body, position));
            }
        }

        private UniTask WaitIntervalAsync(CancellationToken cancellation) {
            var interval = TimeSpan.FromSeconds(_random.NextInRange(_config.SpawnInterval));
            return UniTask.Delay(interval, cancellationToken: cancellation);
        }

        private async UniTask<AnimalBody> TryRentAsync(string key, CancellationToken cancellation) {
            try {
                return await _bodies.RentAsync(key, cancellation);
            }
            catch (Exception exception) when (exception is not OperationCanceledException) {
                Debug.LogException(exception);
                return null;
            }
        }
    }
}
