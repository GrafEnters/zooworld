using System.Collections.Generic;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs
{
    public interface ISpawnConfig
    {
        FloatRange SpawnInterval { get; }
        IReadOnlyList<IAnimalConfig> Animals { get; }
    }
}
