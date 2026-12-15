using ZooWorld.Core.FoodChain;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode.Stubs {
    public sealed class StubAnimalConfig : IAnimalConfig {
        public bool IsEnabled { get; set; } = true;
        public FoodChainRole Role { get; }
        public string BodyKey { get; }
        public IMovementConfig Movement { get; }

        public StubAnimalConfig(FoodChainRole role, string bodyKey, IMovementConfig movement) {
            Role = role;
            BodyKey = bodyKey;
            Movement = movement;
        }
    }
}
