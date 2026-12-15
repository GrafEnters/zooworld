using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Animals;
using ZooWorld.Core.FoodChain;
using ZooWorld.Tests.EditMode.Fakes;

namespace ZooWorld.Tests.EditMode.Animals
{
    public sealed class AnimalPopulationTests
    {
        private AnimalPopulation _population;

        [SetUp]
        public void SetUp()
        {
            _population = new AnimalPopulation(new EncounterResolver(new FakeRandom(0f)));
        }

        [Test]
        public void Add_IncreasesCount()
        {
            _population.Add(TestAnimals.Prey());
            _population.Add(TestAnimals.Predator());

            Assert.That(_population.Count, Is.EqualTo(2));
        }

        [Test]
        public void Tick_MovesEveryAnimal()
        {
            var first = AddMoving(Vector3.left);
            var second = AddMoving(Vector3.right);

            _population.Tick(0.02f);

            Assert.That(first.Velocity, Is.EqualTo(Vector3.left));
            Assert.That(second.Velocity, Is.EqualTo(Vector3.right));
        }

        [Test]
        public void BodiesCollide_AnimalsMeet()
        {
            var predator = TestAnimals.Predator();
            var prey = TestAnimals.Prey();
            _population.Add(predator);
            _population.Add(prey);

            ((FakeAnimalBody)prey.Body).CollideWith(predator.Body);

            Assert.That(prey.IsAlive, Is.False);
            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [Test]
        public void DeadAnimal_IsForgotten()
        {
            var prey = TestAnimals.Prey();
            _population.Add(prey);

            prey.Die();

            Assert.That(_population.Count, Is.Zero);
            Assert.That(((FakeAnimalBody)prey.Body).HasCollisionListeners, Is.False);
        }

        [Test]
        public void ReusedBody_BelongsToNewAnimal()
        {
            var body = new FakeAnimalBody();
            var former = new Animal(FoodChainRole.Prey, body, new FakeMovement());
            _population.Add(former);
            former.Die();
            var current = new Animal(FoodChainRole.Prey, body, new FakeMovement());
            _population.Add(current);
            var predator = TestAnimals.Predator();
            _population.Add(predator);

            body.CollideWith(predator.Body);

            Assert.That(current.IsAlive, Is.False);
            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [Test]
        public void CollisionWithUnknownBody_IsIgnored()
        {
            var prey = TestAnimals.Prey();
            _population.Add(prey);

            ((FakeAnimalBody)prey.Body).CollideWith(new FakeAnimalBody());

            Assert.That(prey.IsAlive, Is.True);
        }

        private FakeAnimalBody AddMoving(Vector3 velocity)
        {
            var body = new FakeAnimalBody();
            _population.Add(new Animal(FoodChainRole.Prey, body, new FakeMovement { Result = velocity }));
            return body;
        }
    }
}
