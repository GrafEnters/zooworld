using UnityEngine;
using ZooWorld.Core.FoodChain;
using ZooWorld.Gameplay.Animals;

namespace ZooWorld.Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Zoo World/Animal", fileName = "Animal")]
    public sealed class AnimalConfig : ScriptableObject, IAnimalConfig
    {
        [SerializeField] private FoodChainRole _role;
        [SerializeField] private AnimalBody _bodyPrefab;
        [SerializeField] private MovementConfig _movement;

        public FoodChainRole Role => _role;
        public AnimalBody BodyPrefab => _bodyPrefab;
        public IMovementConfig Movement => _movement;
    }
}
