using System;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.FoodChain
{
    public sealed class EncounterResolver : IFoodChainEvents
    {
        public event Action<Meal> AnimalEaten;

        private readonly IRandom _random;

        public EncounterResolver(IRandom random)
        {
            _random = random;
        }

        public void Resolve(Animal first, Animal second)
        {
            if (!first.IsAlive || !second.IsAlive)
            {
                return;
            }

            switch (FoodChainRules.Resolve(first.Role, second.Role, _random.NextValue()))
            {
                case EncounterOutcome.FirstEatsSecond:
                    Eat(first, second);
                    break;
                case EncounterOutcome.SecondEatsFirst:
                    Eat(second, first);
                    break;
            }
        }

        private void Eat(Animal eater, Animal eaten)
        {
            eaten.Die();
            AnimalEaten?.Invoke(new Meal(eater, eaten));
        }
    }
}
