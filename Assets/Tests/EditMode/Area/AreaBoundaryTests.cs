using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Area;

namespace ZooWorld.Tests.EditMode.Area
{
    public sealed class AreaBoundaryTests
    {
        private const float Tolerance = 0.0001f;
        private static readonly Rect Bounds = new(-10f, -5f, 20f, 10f);

        [Test]
        public void InsideArea_KeepsDirection()
        {
            var direction = new Vector3(0.6f, 0f, 0.8f);

            Assert.That(AreaBoundary.TurnInside(Vector3.zero, direction, Bounds), Is.EqualTo(direction));
        }

        [TestCase(11f, 0f, 0.6f, 0.8f, -0.6f, 0.8f)]
        [TestCase(-11f, 0f, -0.6f, 0.8f, 0.6f, 0.8f)]
        [TestCase(0f, 6f, 0.6f, 0.8f, 0.6f, -0.8f)]
        [TestCase(0f, -6f, 0.6f, -0.8f, 0.6f, 0.8f)]
        [TestCase(11f, 6f, 0.6f, 0.8f, -0.6f, -0.8f)]
        public void OutsideAndLeaving_ReflectsDirectionBack(
            float x, float z, float directionX, float directionZ, float expectedX, float expectedZ)
        {
            var result = AreaBoundary.TurnInside(
                new Vector3(x, 0f, z), new Vector3(directionX, 0f, directionZ), Bounds);

            AssertClose(result, new Vector3(expectedX, 0f, expectedZ));
        }

        [Test]
        public void OutsideButReturning_KeepsDirection()
        {
            var direction = new Vector3(-0.6f, 0f, 0.8f);

            AssertClose(AreaBoundary.TurnInside(new Vector3(11f, 0f, 0f), direction, Bounds), direction);
        }

        [TestCase(11f, 0f, 0f, 1f)]
        [TestCase(-11f, 0f, 0f, 1f)]
        [TestCase(0f, 6f, 1f, 0f)]
        [TestCase(0f, -6f, 1f, 0f)]
        public void OutsideAndParallelToEdge_GainsInwardComponent(
            float x, float z, float directionX, float directionZ)
        {
            var position = new Vector3(x, 0f, z);

            var result = AreaBoundary.TurnInside(position, new Vector3(directionX, 0f, directionZ), Bounds);

            Assert.That(Vector3.Dot(result, -position.normalized), Is.GreaterThan(0.2f));
        }

        [TestCase(11f, 6f, 0f, 1f)]
        [TestCase(11f, 0f, 0.1f, 1f)]
        [TestCase(0f, -6f, 1f, 0f)]
        public void Result_IsHorizontalUnitVector(float x, float z, float directionX, float directionZ)
        {
            var direction = new Vector3(directionX, 0f, directionZ).normalized;

            var result = AreaBoundary.TurnInside(new Vector3(x, 0f, z), direction, Bounds);

            Assert.That(result.y, Is.Zero);
            Assert.That(result.magnitude, Is.EqualTo(1f).Within(Tolerance));
        }

        private static void AssertClose(Vector3 actual, Vector3 expected)
        {
            Assert.That(Vector3.Distance(actual, expected), Is.LessThan(Tolerance), $"{actual} != {expected}");
        }
    }
}
