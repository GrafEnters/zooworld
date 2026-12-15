using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs {
    public interface ISpawnConfig {
        FloatRange SpawnInterval { get; }
    }
}
