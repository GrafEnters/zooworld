using ZooWorld.Core.FoodChain;

namespace ZooWorld.Gameplay.Configs
{
    public interface IAnimalConfig
    {
        FoodChainRole Role { get; }
        string BodyKey { get; }
        IMovementConfig Movement { get; }
    }
}
