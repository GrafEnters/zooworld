using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZooWorld.Core.Animals;
using ZooWorld.Core.FoodChain;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Tests.PlayMode.Stubs;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class AnimalSpawnerTests
    {
        private TestWorld _world;
        private AnimalPopulation _population;
        private CancellationTokenSource _cancellation;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _population = new AnimalPopulation(new EncounterResolver(new SeededRandom(1)));
            _cancellation = new CancellationTokenSource();
        }

        [TearDown]
        public void TearDown()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
            _world.Destroy();
        }

        [UnityTest]
        public IEnumerator Animals_AppearOneByOneAtIntervals()
        {
            StartSpawning();
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.3f);
            Assert.That(_population.Count, Is.EqualTo(1));

            yield return new WaitForSeconds(0.2f);
            Assert.That(_population.Count, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator AfterCancellation_NobodyAppears()
        {
            StartSpawning();
            yield return new WaitForSeconds(0.3f);
            _cancellation.Cancel();

            yield return new WaitForSeconds(0.4f);

            Assert.That(_population.Count, Is.EqualTo(1));
        }

        private void StartSpawning()
        {
            var area = new StubPlayArea();
            var prey = new StubAnimalConfig(
                FoodChainRole.Prey, _world.BodyPrefab, new StubMovementConfig((_, _) => new Still()));
            var spawner = new AnimalSpawner(
                new StubSpawnConfig(new FloatRange(0.2f, 0.2f), prey),
                new AnimalFactory(new AnimalBodyPool(), area, new SeededRandom(2)),
                _population,
                area,
                new SeededRandom(3));
            spawner.StartAsync(_cancellation.Token).Forget();
        }
    }
}
