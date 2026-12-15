namespace ZooWorld.Core.FoodChain
{
    public static class FoodChainRules
    {
        private const float FirstPredatorWinChance = 0.5f;

        public static EncounterOutcome Resolve(FoodChainRole first, FoodChainRole second, float roll)
        {
            return (first, second) switch
            {
                (FoodChainRole.Predator, FoodChainRole.Prey) => EncounterOutcome.FirstEatsSecond,
                (FoodChainRole.Prey, FoodChainRole.Predator) => EncounterOutcome.SecondEatsFirst,
                (FoodChainRole.Predator, FoodChainRole.Predator) => roll < FirstPredatorWinChance
                    ? EncounterOutcome.FirstEatsSecond
                    : EncounterOutcome.SecondEatsFirst,
                _ => EncounterOutcome.NobodyEaten
            };
        }
    }
}
