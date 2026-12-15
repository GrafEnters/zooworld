using System.Collections.Generic;
using NUnit.Framework;
using ZooWorld.Core.FoodChain;
using ZooWorld.Tests.EditMode.Fakes;

namespace ZooWorld.Tests.EditMode.FoodChain
{
    public sealed class EncounterResolverTests
    {
        private readonly List<Meal> _meals = new();

        [SetUp]
        public void SetUp()
        {
            _meals.Clear();
        }

        [Test]
        public void PredatorMeetsPrey_PreyDiesAndMealIsReported()
        {
            var predator = TestAnimals.Predator();
            var prey = TestAnimals.Prey();

            CreateResolver().Resolve(prey, predator);

            Assert.That(prey.IsAlive, Is.False);
            Assert.That(predator.IsAlive, Is.True);
            Assert.That(_meals, Has.Count.EqualTo(1));
            Assert.That(_meals[0].Eater, Is.SameAs(predator));
            Assert.That(_meals[0].Eaten, Is.SameAs(prey));
        }

        [Test]
        public void PreyMeetsPrey_BothSurvive()
        {
            var first = TestAnimals.Prey();
            var second = TestAnimals.Prey();

            CreateResolver().Resolve(first, second);

            Assert.That(first.IsAlive && second.IsAlive, Is.True);
            Assert.That(_meals, Is.Empty);
        }

        [TestCase(0.1f, true)]
        [TestCase(0.9f, false)]
        public void PredatorMeetsPredator_ExactlyOneSurvives(float roll, bool firstSurvives)
        {
            var first = TestAnimals.Predator();
            var second = TestAnimals.Predator();

            CreateResolver(roll).Resolve(first, second);

            Assert.That(first.IsAlive, Is.EqualTo(firstSurvives));
            Assert.That(second.IsAlive, Is.EqualTo(!firstSurvives));
        }

        [Test]
        public void SameCollisionReportedByBothSides_CountsOnce()
        {
            var first = TestAnimals.Predator();
            var second = TestAnimals.Predator();
            var resolver = CreateResolver();

            resolver.Resolve(first, second);
            resolver.Resolve(second, first);

            Assert.That(_meals, Has.Count.EqualTo(1));
            Assert.That(first.IsAlive ^ second.IsAlive, Is.True);
        }

        [Test]
        public void EatenAnimal_IsAlreadyDeadWhenMealIsReported()
        {
            var resolver = new EncounterResolver(new FakeRandom(0f));
            bool? wasAlive = null;
            resolver.AnimalEaten += meal => wasAlive = meal.Eaten.IsAlive;

            resolver.Resolve(TestAnimals.Predator(), TestAnimals.Prey());

            Assert.That(wasAlive, Is.False);
        }

        private EncounterResolver CreateResolver(float roll = 0f)
        {
            var resolver = new EncounterResolver(new FakeRandom(roll));
            resolver.AnimalEaten += _meals.Add;
            return resolver;
        }
    }
}
