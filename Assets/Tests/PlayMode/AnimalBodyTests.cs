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

        [SetUp]
        public void SetUp()
        {
            _world = new TestWorld();
        }

        [TearDown]
        public void TearDown()
        {
            _world.Destroy();
        }

        [UnityTest]
        public IEnumerator TouchingBodies_ReportEachOther()
        {
            var first = Appear(Vector3.zero);
            var second = Appear(Vector3.right * 1.5f);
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
            var body = Appear(Vector3.up * 0.5f);
            var encounters = 0;
            body.Collided += (_, _) => encounters++;

            yield return new WaitForSeconds(0.6f);

            Assert.That(encounters, Is.Zero);
        }

        private AnimalBody Appear(Vector3 position)
        {
            var body = Object.Instantiate(_world.BodyPrefab);
            body.AppearAt(position);
            return body;
        }
    }
}
