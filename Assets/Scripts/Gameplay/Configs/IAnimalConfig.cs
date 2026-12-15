using ZooWorld.Core.FoodChain;

namespace ZooWorld.Gameplay.Configs {
    public interface IAnimalConfig {
        bool IsEnabled { get; }
        FoodChainRole Role { get; }
        string BodyKey { get; }
        IMovementConfig Movement { get; }
    }
}
