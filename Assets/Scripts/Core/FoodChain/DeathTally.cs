using System;

namespace ZooWorld.Core.FoodChain
{
    public readonly struct DeathTally
    {
        public int Prey { get; }
        public int Predators { get; }

        public DeathTally(int prey, int predators)
        {
            Prey = prey;
            Predators = predators;
        }

        public DeathTally Add(FoodChainRole role) => throw new NotImplementedException();
    }
}
