using ZooWorld.Core.FoodChain;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class StubAnimalConfig : IAnimalConfig
    {
        public FoodChainRole Role { get; }
        public AnimalBody BodyPrefab { get; }
        public IMovementConfig Movement { get; }

        public StubAnimalConfig(FoodChainRole role, AnimalBody bodyPrefab, IMovementConfig movement)
        {
            Role = role;
            BodyPrefab = bodyPrefab;
            Movement = movement;
        }
    }
}
