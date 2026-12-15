using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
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
        private readonly AnimalBodyPool _bodies;
        private readonly AnimalFactory _factory;
        private readonly AnimalPopulation _population;
        private readonly IPlayArea _area;
        private readonly IRandom _random;

        public AnimalSpawner(
            ISpawnConfig config,
            AnimalBodyPool bodies,
            AnimalFactory factory,
            AnimalPopulation population,
            IPlayArea area,
            IRandom random)
        {
            _config = config;
            _bodies = bodies;
            _factory = factory;
            _population = population;
            _area = area;
            _random = random;
        }

        public async UniTask StartAsync(CancellationToken cancellation)
        {
            var isCancelled = false;
            while (!isCancelled)
            {
                isCancelled = await SpawnNextAsync(cancellation).SuppressCancellationThrow();
            }
        }

        private async UniTask SpawnNextAsync(CancellationToken cancellation)
        {
            var config = _random.NextItem(_config.Animals);
            var interval = WaitIntervalAsync(cancellation);
            var loading = TryRentAsync(config.BodyKey, cancellation);

            await interval;
            var body = await loading;

            if (body != null)
            {
                var position = _random.NextPointInside(_area.Bounds);
                _population.Add(_factory.Create(config, body, position));
            }
        }

        private UniTask WaitIntervalAsync(CancellationToken cancellation)
        {
            var interval = TimeSpan.FromSeconds(_random.NextInRange(_config.SpawnInterval));
            return UniTask.Delay(interval, cancellationToken: cancellation);
        }

        private async UniTask<AnimalBody> TryRentAsync(string key, CancellationToken cancellation)
        {
            try
            {
                return await _bodies.RentAsync(key, cancellation);
            }
            catch (Exception exception) when (exception is not OperationCanceledException)
            {
                Debug.LogException(exception);
                return null;
            }
        }
    }
}
