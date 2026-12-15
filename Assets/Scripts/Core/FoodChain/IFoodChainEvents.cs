using System;

namespace ZooWorld.Core.FoodChain
{
    public interface IFoodChainEvents
    {
        event Action<Meal> AnimalEaten;
    }
}
