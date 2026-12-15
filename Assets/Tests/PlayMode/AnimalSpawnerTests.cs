using System.Collections;
using System.Collections.Generic;
using System.Linq;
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
using ZooWorld.Gameplay.Configs;
using ZooWorld.Tests.PlayMode.Stubs;

namespace ZooWorld.Tests.PlayMode {
    public sealed class AnimalSpawnerTests {
        private const string BodyKey = "Body";
        private const int OrderLength = 8;

        private TestWorld _world;
        private StubBodyLoader _loader;
        private AnimalPopulation _population;
        private CancellationTokenSource _cancellation;

        [SetUp]
        public void SetUp() {
            _world = new TestWorld();
            _loader = new StubBodyLoader(_world.BodyPrefab);
            _population = new AnimalPopulation(new EncounterResolver(new SeededRandom(1)));
            _cancellation = new CancellationTokenSource();
        }

        [TearDown]
        public void TearDown() {
            _cancellation.Cancel();
            _cancellation.Dispose();
            _world.Destroy();
        }

        [UnityTest]
        public IEnumerator Animals_AppearOneByOneAtIntervals() {
            StartSpawning();
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.3f);
            Assert.That(_population.Count, Is.EqualTo(1));

            yield return new WaitForSeconds(0.2f);
            Assert.That(_population.Count, Is.EqualTo(2));
        }

        [UnityTest]
        public IEnumerator AfterCancellation_NobodyAppears() {
            StartSpawning();
            yield return new WaitForSeconds(0.3f);
            _cancellation.Cancel();

            yield return new WaitForSeconds(0.4f);

            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator Loading_HappensWhileWaiting() {
            _loader.Seconds = 0.1f;
            StartSpawning();
            Assert.That(_loader.Loaded, Is.EqualTo(new[] { BodyKey }));
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.3f);

            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator SlowLoading_PostponesAppearance() {
            _loader.Seconds = 0.5f;
            StartSpawning();

            yield return new WaitForSeconds(0.35f);
            Assert.That(_population.Count, Is.Zero);

            yield return new WaitForSeconds(0.25f);
            Assert.That(_population.Count, Is.EqualTo(1));
        }

        [UnityTest]
        public IEnumerator FailedLoading_SkipsOnlyOneAnimal() {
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

        [UnityTest]
        public IEnumerator DisabledAnimals_NeverAppear() {
            var disabled = Standing("Disabled");
            disabled.IsEnabled = false;
            StartSpawning(disabled, Standing(BodyKey), disabled);

            yield return new WaitForSeconds(1.1f);

            Assert.That(_population.Count, Is.GreaterThanOrEqualTo(4));
            Assert.That(_loader.Loaded, Has.No.Member("Disabled"));
        }

        [UnityTest]
        public IEnumerator EverybodyDisabled_NobodyAppears() {
            var disabled = Standing(BodyKey);
            disabled.IsEnabled = false;
            StartSpawning(disabled);

            yield return new WaitForSeconds(0.5f);

            Assert.That(_population.Count, Is.Zero);
            Assert.That(_loader.Loaded, Is.Empty);
        }

        [UnityTest]
        public IEnumerator DisabledAnimals_DoNotChangeOrder() {
            var expected = new List<string>();
            var actual = new List<string>();
            var disabled = Recorded("Disabled", actual);
            disabled.IsEnabled = false;

            StartSpawning(Recorded("A", expected), Recorded("B", expected), Recorded("C", expected));
            StartSpawning(disabled, Recorded("A", actual), disabled, Recorded("B", actual), Recorded("C", actual), disabled);
            yield return new WaitUntil(() => expected.Count >= OrderLength && actual.Count >= OrderLength);

            Assert.That(actual.Take(OrderLength), Is.EqualTo(expected.Take(OrderLength)));
        }

        [UnityTest]
        public IEnumerator FailedLoading_DoesNotChangeOrderOfOthers() {
            var expected = new List<string>();
            var actual = new List<string>();
            var failingLoader = new StubBodyLoader(_world.BodyPrefab) { FailuresLeft = 1 };
            LogAssert.Expect(LogType.Exception, new Regex("No connection"));

            StartSpawning(Recorded("A", expected), Recorded("B", expected), Recorded("C", expected));
            StartSpawning(failingLoader, Recorded("A", actual), Recorded("B", actual), Recorded("C", actual));
            yield return new WaitUntil(() => expected.Count > OrderLength && actual.Count >= OrderLength);

            Assert.That(actual.Take(OrderLength), Is.EqualTo(expected.Skip(1).Take(OrderLength)));
        }

        private void StartSpawning() {
            StartSpawning(Standing(BodyKey));
        }

        private void StartSpawning(params IAnimalConfig[] animals) {
            StartSpawning(_loader, animals);
        }

        private void StartSpawning(StubBodyLoader loader, params IAnimalConfig[] animals) {
            var bodies = new AnimalBodyPool(loader);
            var area = new StubPlayArea();
            var spawner = new AnimalSpawner(
                new StubSpawnConfig(new FloatRange(0.2f, 0.2f)),
                new StubAnimalCatalog(animals),
                bodies,
                new AnimalFactory(bodies, area, new SeededRandom(2)),
                _population,
                area,
                new SeededRandom(3));
            spawner.StartAsync(_cancellation.Token).Forget();
        }

        private static StubAnimalConfig Standing(string bodyKey) {
            return new StubAnimalConfig(FoodChainRole.Prey, bodyKey, new StubMovementConfig((_, _) => new Still()));
        }

        private static StubAnimalConfig Recorded(string bodyKey, List<string> order) {
            var movement = new StubMovementConfig((_, _) => {
                order.Add(bodyKey);
                return new Still();
            });
            return new StubAnimalConfig(FoodChainRole.Prey, bodyKey, movement);
        }
    }
}
