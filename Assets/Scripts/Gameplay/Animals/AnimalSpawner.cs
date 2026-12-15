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
        public AnimalSpawner(
            ISpawnConfig config,
            AnimalFactory factory,
            AnimalPopulation population,
            IPlayArea area,
            IRandom random) => throw new NotImplementedException();

        public UniTask StartAsync(CancellationToken cancellation) => throw new NotImplementedException();
    }
}
