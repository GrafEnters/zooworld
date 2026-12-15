using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode.Stubs {
    public sealed class StubSpawnConfig : ISpawnConfig {
        public FloatRange SpawnInterval { get; }

        public StubSpawnConfig(FloatRange spawnInterval) {
            SpawnInterval = spawnInterval;
        }
    }
}
