using System;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.FoodChain
{
    public sealed class EncounterResolver : IFoodChainEvents
    {
        public event Action<Meal> AnimalEaten;

        public EncounterResolver(IRandom random) => throw new NotImplementedException();

        public void Resolve(Animal first, Animal second) => throw new NotImplementedException();
    }
}
