using NUnit.Framework;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Tests.EditMode.FoodChain
{
    public sealed class FoodChainRulesTests
    {
        [TestCase(0f)]
        [TestCase(0.99f)]
        public void PreyAndPrey_NobodyEaten(float roll)
        {
            Assert.That(
                FoodChainRules.Resolve(FoodChainRole.Prey, FoodChainRole.Prey, roll),
                Is.EqualTo(EncounterOutcome.NobodyEaten));
        }

        [TestCase(0f)]
        [TestCase(0.99f)]
        public void PredatorAndPrey_PredatorEatsRegardlessOfRoll(float roll)
        {
            Assert.That(
                FoodChainRules.Resolve(FoodChainRole.Predator, FoodChainRole.Prey, roll),
                Is.EqualTo(EncounterOutcome.FirstEatsSecond));
            Assert.That(
                FoodChainRules.Resolve(FoodChainRole.Prey, FoodChainRole.Predator, roll),
                Is.EqualTo(EncounterOutcome.SecondEatsFirst));
        }

        [TestCase(0f, EncounterOutcome.FirstEatsSecond)]
        [TestCase(0.49f, EncounterOutcome.FirstEatsSecond)]
        [TestCase(0.5f, EncounterOutcome.SecondEatsFirst)]
        [TestCase(0.99f, EncounterOutcome.SecondEatsFirst)]
        public void PredatorAndPredator_RollDecides(float roll, EncounterOutcome expected)
        {
            Assert.That(
                FoodChainRules.Resolve(FoodChainRole.Predator, FoodChainRole.Predator, roll),
                Is.EqualTo(expected));
        }
    }
}
