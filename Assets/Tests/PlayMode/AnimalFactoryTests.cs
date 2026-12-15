using System.Collections;
using System.Threading;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZooWorld.Core.Animals;
using ZooWorld.Core.FoodChain;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Gameplay.Configs;
using ZooWorld.Tests.PlayMode.Stubs;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class AnimalFactoryTests
    {
        private const string BodyKey = "Body";

        private TestWorld _world;
        private AnimalBodyPool _bodies;
        private AnimalFactory _factory;
        private AnimalPopulation _population;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _bodies = new AnimalBodyPool(new StubBodyLoader(_world.BodyPrefab));
            _factory = new AnimalFactory(_bodies, new StubPlayArea(), new SeededRandom(1));
            _population = new AnimalPopulation(new EncounterResolver(new SeededRandom(2)));
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
        }

        [Test]
        public void Create_UsesConfig()
        {
            var animal = Create(Standing(FoodChainRole.Predator), Vector3.left);

            Assert.That(animal.Role, Is.EqualTo(FoodChainRole.Predator));
            Assert.That(animal.Position, Is.EqualTo(Vector3.left));
            Assert.That(((AnimalBody)animal.Body).gameObject.activeSelf, Is.True);
        }

        [Test]
        public void DeadAnimal_ReturnsBodyForReuse()
        {
            var config = Standing(FoodChainRole.Prey);
            Create(config, Vector3.right * 5f);
            var former = Create(config, Vector3.zero);
            former.Die();

            var current = Create(config, Vector3.zero);

            Assert.That(current, Is.Not.SameAs(former));
            Assert.That(current.Body, Is.SameAs(former.Body));
        }

        [UnityTest]
        public IEnumerator PredatorTouchesPrey_PreyDisappears()
        {
            var predator = Spawn(Standing(FoodChainRole.Predator), Vector3.zero);
            var prey = Spawn(Standing(FoodChainRole.Prey), Vector3.right * 1.5f);
            predator.Body.Velocity = Vector3.right * 5f;

            yield return new WaitForSeconds(0.5f);

            Assert.That(prey.IsAlive, Is.False);
            Assert.That(((AnimalBody)prey.Body).gameObject.activeSelf, Is.False);
            Assert.That(predator.IsAlive, Is.True);
            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator PreyTouchesPrey_PushesItAway()
        {
            var first = Spawn(Standing(FoodChainRole.Prey), Vector3.zero);
            var second = Spawn(Standing(FoodChainRole.Prey), Vector3.right * 1.5f);
            first.Body.Velocity = Vector3.right * 5f;

            yield return new WaitForSeconds(0.5f);

            Assert.That(first.IsAlive && second.IsAlive, Is.True);
            Assert.That(second.Position.x, Is.GreaterThan(1.6f));
        }

        [UnityTest]
        public IEnumerator Jump_CoversFixedDistance()
        {
            var settings = new JumpSettings(3f, 1f, 2f);
            var movement = new StubMovementConfig((area, random) =>
                new JumpMovement(settings, Physics.gravity.magnitude, area, random));
            var frog = Spawn(new StubAnimalConfig(FoodChainRole.Prey, BodyKey, movement), Vector3.zero);

            for (var elapsed = 0f; elapsed < 3.5f; elapsed += Time.fixedDeltaTime)
            {
                _population.Tick(Time.fixedDeltaTime);
                yield return new WaitForFixedUpdate();
            }

            var travelled = new Vector2(frog.Position.x, frog.Position.z).magnitude;
            Assert.That(travelled, Is.EqualTo(3f).Within(0.2f));
        }

        private Animal Spawn(IAnimalConfig config, Vector3 position)
        {
            var animal = Create(config, position);
            _population.Add(animal);
            return animal;
        }

        private Animal Create(IAnimalConfig config, Vector3 position)
        {
            var body = _bodies.RentAsync(config.BodyKey, CancellationToken.None).GetAwaiter().GetResult();
            return _factory.Create(config, body, position);
        }

        private static StubAnimalConfig Standing(FoodChainRole role)
        {
            return new StubAnimalConfig(role, BodyKey, new StubMovementConfig((_, _) => new Still()));
        }
    }
}
