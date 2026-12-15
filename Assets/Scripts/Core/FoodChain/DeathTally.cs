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

        public DeathTally Add(FoodChainRole role)
        {
            return role == FoodChainRole.Predator
                ? new DeathTally(Prey, Predators + 1)
                : new DeathTally(Prey + 1, Predators);
        }
    }
}
