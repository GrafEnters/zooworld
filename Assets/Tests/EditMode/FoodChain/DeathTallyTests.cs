using NUnit.Framework;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Tests.EditMode.FoodChain
{
    public sealed class DeathTallyTests
    {
        [Test]
        public void Add_CountsRolesSeparately()
        {
            var tally = default(DeathTally)
                .Add(FoodChainRole.Prey)
                .Add(FoodChainRole.Predator)
                .Add(FoodChainRole.Prey);

            Assert.That(tally, Is.EqualTo(new DeathTally(2, 1)));
        }

        [Test]
        public void Add_LeavesOriginalUnchanged()
        {
            var original = new DeathTally(3, 4);

            original.Add(FoodChainRole.Prey);

            Assert.That(original, Is.EqualTo(new DeathTally(3, 4)));
        }
    }
}
