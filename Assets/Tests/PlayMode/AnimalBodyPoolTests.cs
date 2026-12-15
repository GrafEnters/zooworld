using System.Threading;
using NUnit.Framework;
using UnityEngine;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Tests.PlayMode.Stubs;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class AnimalBodyPoolTests
    {
        private const string Frog = "Frog";
        private const string Snake = "Snake";

        private TestWorld _world;
        private StubBodyLoader _loader;
        private AnimalBodyPool _pool;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _loader = new StubBodyLoader(_world.BodyPrefab);
            _pool = new AnimalBodyPool(_loader);
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
        }

        [Test]
        public void NothingRented_NothingLoaded()
        {
            Assert.That(_loader.Loaded, Is.Empty);
        }

        [Test]
        public void RentedBody_IsHiddenUntilItAppears()
        {
            var body = Rent(Frog);
            Assert.That(body.gameObject.activeSelf, Is.False);

            body.AppearAt(new Vector3(1f, 2f, 3f));

            Assert.That(body.gameObject.activeSelf, Is.True);
            Assert.That(body.Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        }

        [Test]
        public void ActivePrefab_IsRentedHidden()
        {
            _world.BodyPrefab.gameObject.SetActive(true);

            Assert.That(Rent(Frog).gameObject.activeSelf, Is.False);
        }

        [Test]
        public void SameAnimal_IsLoadedOnce()
        {
            var first = Rent(Frog);
            var second = Rent(Frog);

            Assert.That(second, Is.Not.SameAs(first));
            Assert.That(_loader.Loaded, Is.EqualTo(new[] { Frog }));
        }

        [Test]
        public void ReturnedBody_IsReusedAtRest()
        {
            Rent(Frog);
            var body = Rent(Frog);
            body.AppearAt(Vector3.zero);
            body.Velocity = Vector3.one;

            _pool.Return(Frog, body);
            Assert.That(body.gameObject.activeSelf, Is.False);

            var reused = Rent(Frog);
            reused.AppearAt(Vector3.forward);
            Assert.That(reused, Is.SameAs(body));
            Assert.That(reused.Position, Is.EqualTo(Vector3.forward));
            Assert.That(reused.Velocity, Is.EqualTo(Vector3.zero));
        }

        [Test]
        public void WhileOneIsLeft_AnimalStaysLoaded()
        {
            Rent(Frog);
            var second = Rent(Frog);

            _pool.Return(Frog, second);

            Assert.That(_loader.Unloaded, Is.Empty);
        }

        [Test]
        public void LastReturned_UnloadsOnlyThatAnimal()
        {
            var frog = Rent(Frog);
            Rent(Snake);

            _pool.Return(Frog, frog);

            Assert.That(_loader.Unloaded, Is.EqualTo(new[] { Frog }));
        }

        [Test]
        public void RentedAfterUnload_IsLoadedAgain()
        {
            var former = Rent(Frog);
            _pool.Return(Frog, former);

            var current = Rent(Frog);

            Assert.That(current, Is.Not.SameAs(former));
            Assert.That(_loader.Loaded, Is.EqualTo(new[] { Frog, Frog }));
        }

        [Test]
        public void FailedLoad_CanBeRetried()
        {
            _loader.FailuresLeft = 1;
            Assert.That(() => Rent(Frog), Throws.InvalidOperationException);

            Assert.That(Rent(Frog), Is.Not.Null);
        }

        private AnimalBody Rent(string key)
        {
            return _pool.RentAsync(key, CancellationToken.None).GetAwaiter().GetResult();
        }
    }
}
