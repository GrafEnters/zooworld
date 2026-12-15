using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Movement;

namespace ZooWorld.Tests.EditMode.Movement
{
    public sealed class BallisticJumpTests
    {
        private const float Tolerance = 0.0001f;
        private const float Gravity = 8f;

        [TestCase(1f, 1f)]
        [TestCase(4f, 2f)]
        public void AirTime_IsTimeUpAndDown(float height, float expected)
        {
            Assert.That(BallisticJump.AirTime(height, Gravity), Is.EqualTo(expected).Within(Tolerance));
        }

        [Test]
        public void LaunchVelocity_CoversDistanceDuringAirTime()
        {
            var velocity = BallisticJump.LaunchVelocity(Vector3.right, 3f, 4f, Gravity);

            Assert.That(velocity.x * 2f, Is.EqualTo(3f).Within(Tolerance));
            Assert.That(velocity.z, Is.Zero);
        }

        [Test]
        public void LaunchVelocity_ReachesHeight()
        {
            var velocity = BallisticJump.LaunchVelocity(Vector3.right, 3f, 4f, Gravity);

            Assert.That(velocity.y * velocity.y / (2f * Gravity), Is.EqualTo(4f).Within(Tolerance));
        }
    }
}
