using System.Collections.Generic;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class StubSpawnConfig : ISpawnConfig
    {
        public FloatRange SpawnInterval { get; }
        public IReadOnlyList<IAnimalConfig> Animals { get; }

        public StubSpawnConfig(FloatRange spawnInterval, params IAnimalConfig[] animals)
        {
            SpawnInterval = spawnInterval;
            Animals = animals;
        }
    }
}
