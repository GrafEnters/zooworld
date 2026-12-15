using System.Collections;
using System.Text.RegularExpressions;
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
        private const string BodyKey = "Body";

        private TestWorld _world;
        private StubBodyLoader _loader;
        private AnimalPopulation _population;
        private CancellationTokenSource _cancellation;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _loader = new StubBodyLoader(_world.BodyPrefab);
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

        [UnityTest]
        public IEnumerator Loading_HappensWhileWaiting()
        {
            _loader.Seconds = 0.1f;
            StartSpawning();
            Assert.That(_loader.Loaded, Is.EqualTo(new[] { BodyKey }));
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.3f);

            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator SlowLoading_PostponesAppearance()
        {
            _loader.Seconds = 0.5f;
            StartSpawning();

            yield return new WaitForSeconds(0.35f);
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.25f);
            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator FailedLoading_SkipsOnlyOneAnimal()
        {
            _loader.FailuresLeft = 1;
            LogAssert.Expect(LogType.Exception, new Regex("No connection"));
            StartSpawning();

            yield return new WaitForSeconds(0.1f);
            Assert.That(_loader.Loaded, Has.Count.EqualTo(1));

            yield return new WaitForSeconds(0.2f);
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.2f);
            Assert.That(_population.Count, Is.EqualTo(1));
        }

        private void StartSpawning()
        {
            var bodies = new AnimalBodyPool(_loader);
            var area = new StubPlayArea();
            var prey = new StubAnimalConfig(
                FoodChainRole.Prey, BodyKey, new StubMovementConfig((_, _) => new Still()));
            var spawner = new AnimalSpawner(
                new StubSpawnConfig(new FloatRange(0.2f, 0.2f), prey),
                bodies,
                new AnimalFactory(bodies, area, new SeededRandom(2)),
                _population,
                area,
                new SeededRandom(3));
            spawner.StartAsync(_cancellation.Token).Forget();
        }
    }
}
