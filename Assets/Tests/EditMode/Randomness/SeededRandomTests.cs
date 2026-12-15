using System.Linq;
using NUnit.Framework;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Tests.EditMode.Randomness
{
    public sealed class SeededRandomTests
    {
        [Test]
        public void SameSeed_ProducesSameSequence()
        {
            Assert.That(Sequence(new SeededRandom(7)), Is.EqualTo(Sequence(new SeededRandom(7))));
        }

        [Test]
        public void DifferentSeeds_ProduceDifferentSequences()
        {
            Assert.That(Sequence(new SeededRandom(7)), Is.Not.EqualTo(Sequence(new SeededRandom(8))));
        }

        [Test]
        public void Values_StayInUnitInterval()
        {
            Assert.That(Sequence(new SeededRandom(7), 10000), Has.All.GreaterThanOrEqualTo(0f).And.All.LessThan(1f));
        }

        [Test]
        public void Forks_OfSameSeed_ProduceSameSequence()
        {
            Assert.That(Sequence(new SeededRandom(7).Fork()), Is.EqualTo(Sequence(new SeededRandom(7).Fork())));
        }

        [Test]
        public void ConsecutiveForks_ProduceDifferentSequences()
        {
            var random = new SeededRandom(7);

            Assert.That(Sequence(random.Fork()), Is.Not.EqualTo(Sequence(random.Fork())));
        }

        [Test]
        public void ConsumingFork_DoesNotAffectParent()
        {
            var untouched = new SeededRandom(7);
            var consumed = new SeededRandom(7);
            untouched.Fork();
            Sequence(consumed.Fork());

            Assert.That(Sequence(consumed), Is.EqualTo(Sequence(untouched)));
        }

        private static float[] Sequence(IRandom random, int length = 20)
        {
            return Enumerable.Range(0, length).Select(_ => random.NextValue()).ToArray();
        }
    }
}
