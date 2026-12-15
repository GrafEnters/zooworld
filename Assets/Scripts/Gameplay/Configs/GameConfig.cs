using System.Collections.Generic;
using UnityEngine;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Zoo World/Game", fileName = "Game")]
    public sealed class GameConfig : ScriptableObject, ISpawnConfig
    {
        [SerializeField] private int _seed = 2026;
        [SerializeField] private FloatRange _spawnInterval = new(1f, 2f);
        [SerializeField] private AnimalConfig[] _animals;

        public int Seed => _seed;
        public FloatRange SpawnInterval => _spawnInterval;
        public IReadOnlyList<IAnimalConfig> Animals => _animals;
    }
}
