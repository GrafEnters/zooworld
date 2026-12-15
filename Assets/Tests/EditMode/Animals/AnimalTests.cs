using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Animals;
using ZooWorld.Core.FoodChain;
using ZooWorld.Tests.EditMode.Fakes;

namespace ZooWorld.Tests.EditMode.Animals
{
    public sealed class AnimalTests
    {
        private FakeAnimalBody _body;
        private FakeMovement _movement;
        private Animal _animal;

        [SetUp]
        public void SetUp()
        {
            _body = new FakeAnimalBody { Position = Vector3.right, Velocity = Vector3.forward };
            _movement = new FakeMovement { Result = Vector3.up };
            _animal = new Animal(FoodChainRole.Prey, _body, _movement);
        }

        [Test]
        public void NewAnimal_IsAliveAndExposesItsParts()
        {
            Assert.That(_animal.IsAlive, Is.True);
            Assert.That(_animal.Role, Is.EqualTo(FoodChainRole.Prey));
            Assert.That(_animal.Body, Is.SameAs(_body));
            Assert.That(_animal.Position, Is.EqualTo(Vector3.right));
        }

        [Test]
        public void Tick_AppliesMovementToBody()
        {
            _animal.Tick(0.02f);

            Assert.That(_movement.LastBody.Position, Is.EqualTo(Vector3.right));
            Assert.That(_movement.LastBody.Velocity, Is.EqualTo(Vector3.forward));
            Assert.That(_movement.LastDeltaTime, Is.EqualTo(0.02f));
            Assert.That(_body.Velocity, Is.EqualTo(Vector3.up));
        }

        [Test]
        public void Die_RaisesDiedOnce()
        {
            var deaths = 0;
            _animal.Died += _ => deaths++;

            _animal.Die();
            _animal.Die();

            Assert.That(_animal.IsAlive, Is.False);
            Assert.That(deaths, Is.EqualTo(1));
        }

        [Test]
        public void DeadAnimal_KeepsPlaceOfDeathWhenBodyIsReused()
        {
            _animal.Die();
            _body.Position = Vector3.back;

            Assert.That(_animal.Position, Is.EqualTo(Vector3.right));
        }
    }
}
