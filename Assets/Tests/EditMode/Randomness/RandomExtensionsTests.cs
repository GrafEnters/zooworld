using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Randomness;
using ZooWorld.Tests.EditMode.Fakes;

namespace ZooWorld.Tests.EditMode.Randomness
{
    public sealed class RandomExtensionsTests
    {
        private const float AlmostOne = 0.99999994f;
        private const float Tolerance = 0.0001f;

        [TestCase(0f, 2f)]
        [TestCase(0.5f, 3f)]
        [TestCase(0.75f, 3.5f)]
        public void NextInRange_InterpolatesBetweenMinAndMax(float value, float expected)
        {
            var result = new FakeRandom(value).NextInRange(new FloatRange(2f, 4f));

            Assert.That(result, Is.EqualTo(expected).Within(Tolerance));
        }

        [TestCase(0f, "frog")]
        [TestCase(0.5f, "snake")]
        [TestCase(AlmostOne, "crab")]
        public void NextItem_PicksItemProportionally(float value, string expected)
        {
            Assert.That(new FakeRandom(value).NextItem(new[] { "frog", "snake", "crab" }), Is.EqualTo(expected));
        }

        [TestCase(0f)]
        [TestCase(0.3f)]
        [TestCase(0.8f)]
        public void NextDirection_IsHorizontalUnitVector(float value)
        {
            var direction = new FakeRandom(value).NextDirection();

            Assert.That(direction.y, Is.Zero);
            Assert.That(direction.magnitude, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void NextDirection_CoversAllQuadrants()
        {
            var sum = Vector3.zero;
            foreach (var value in new[] { 0.125f, 0.375f, 0.625f, 0.875f })
            {
                sum += new FakeRandom(value).NextDirection();
            }

            Assert.That(sum.magnitude, Is.EqualTo(0f).Within(Tolerance));
        }

        [Test]
        public void NextPointInside_ReturnsGroundPointWithinBounds()
        {
            var bounds = new Rect(-10f, -5f, 20f, 10f);
            var random = new SeededRandom(1);

            for (var i = 0; i < 100; i++)
            {
                var point = random.NextPointInside(bounds);

                Assert.That(point.y, Is.Zero);
                Assert.That(bounds.Contains(new Vector2(point.x, point.z)), Is.True);
            }
        }
    }
}
