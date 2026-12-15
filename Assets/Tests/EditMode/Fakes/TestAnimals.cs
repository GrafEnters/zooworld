using ZooWorld.Core.Animals;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public static class TestAnimals
    {
        public static Animal Prey()
        {
            return new Animal(FoodChainRole.Prey, new FakeAnimalBody(), new FakeMovement());
        }

        public static Animal Predator()
        {
            return new Animal(FoodChainRole.Predator, new FakeAnimalBody(), new FakeMovement());
        }
    }
}
