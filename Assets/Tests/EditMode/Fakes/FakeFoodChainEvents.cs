using System;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakeFoodChainEvents : IFoodChainEvents
    {
        public event Action<Meal> AnimalEaten;

        public void Raise(Meal meal)
        {
            AnimalEaten?.Invoke(meal);
        }
    }
}
