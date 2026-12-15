using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using VContainer.Unity;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AnimalSpawner : IAsyncStartable
    {
        private readonly ISpawnConfig _config;
        private readonly AnimalFactory _factory;
        private readonly AnimalPopulation _population;
        private readonly IPlayArea _area;
        private readonly IRandom _random;

        public AnimalSpawner(
            ISpawnConfig config,
            AnimalFactory factory,
            AnimalPopulation population,
            IPlayArea area,
            IRandom random)
        {
            _config = config;
            _factory = factory;
            _population = population;
            _area = area;
            _random = random;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            while (!await WaitIntervalAsync(cancellation).SuppressCancellationThrow())
            {
                Spawn();
            }
        }

        private UniTask WaitIntervalAsync(CancellationToken cancellation)
        {
            var interval = TimeSpan.FromSeconds(_random.NextInRange(_config.SpawnInterval));
            return UniTask.Delay(interval, cancellationToken: cancellation);
        }

        private void Spawn()
        {
            var config = _random.NextItem(_config.Animals);
            var position = _random.NextPointInside(_area.Bounds);
            _population.Add(_factory.Create(config, position));
        }
    }
}
