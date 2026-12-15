using System.Collections;
using System.Collections.Generic;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZooWorld.Core.Animals;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Tests.PlayMode.Stubs;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class AnimalBodyTests
    {
        private TestWorld _world;
        private AnimalBodyPool _pool;

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
            _pool = new AnimalBodyPool();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
        }

        [UnityTest]
        public IEnumerator TouchingBodies_ReportEachOther()
        {
            var first = _pool.Get(_world.BodyPrefab, Vector3.zero);
            var second = _pool.Get(_world.BodyPrefab, Vector3.right * 1.5f);
            var met = new List<(IAnimalBody Self, IAnimalBody Other)>();
            first.Collided += (self, other) => met.Add((self, other));
            first.Velocity = Vector3.right * 5f;

            yield return new WaitForSeconds(0.5f);

            Assert.That(met, Is.Not.Empty);
            Assert.That(met[0].Self, Is.SameAs(first));
            Assert.That(met[0].Other, Is.SameAs(second));
        }

        [UnityTest]
        public IEnumerator TouchingGround_IsNotAnEncounter()
        {
            var body = _pool.Get(_world.BodyPrefab, Vector3.up * 0.5f);
            var encounters = 0;
            body.Collided += (_, _) => encounters++;

            yield return new WaitForSeconds(0.6f);

            Assert.That(encounters, Is.Zero);
        }

        [Test]
        public void Get_ActivatesBodyAtPosition()
        {
            var body = _pool.Get(_world.BodyPrefab, new Vector3(1f, 2f, 3f));

            Assert.That(body.gameObject.activeSelf, Is.True);
            Assert.That(body.Position, Is.EqualTo(new Vector3(1f, 2f, 3f)));
        }

        [Test]
        public void Release_HidesBody()
        {
            var body = _pool.Get(_world.BodyPrefab, Vector3.zero);

            _pool.Release(_world.BodyPrefab, body);

            Assert.That(body.gameObject.activeSelf, Is.False);
        }

        [Test]
        public void ReleasedBody_IsReusedAtRest()
        {
            var body = _pool.Get(_world.BodyPrefab, Vector3.zero);
            body.Velocity = Vector3.one;
            _pool.Release(_world.BodyPrefab, body);

            var reused = _pool.Get(_world.BodyPrefab, Vector3.forward);

            Assert.That(reused, Is.SameAs(body));
            Assert.That(reused.Position, Is.EqualTo(Vector3.forward));
            Assert.That(reused.Velocity, Is.EqualTo(Vector3.zero));
        }
    }
}
