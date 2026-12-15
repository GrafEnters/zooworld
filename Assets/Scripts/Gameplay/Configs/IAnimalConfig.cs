using ZooWorld.Core.FoodChain;
using ZooWorld.Gameplay.Animals;

namespace ZooWorld.Gameplay.Configs
{
    public interface IAnimalConfig
    {
        FoodChainRole Role { get; }
        AnimalBody BodyPrefab { get; }
        IMovementConfig Movement { get; }
    }
}
