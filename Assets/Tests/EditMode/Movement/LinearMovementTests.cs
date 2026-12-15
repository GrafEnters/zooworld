using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;
using ZooWorld.Tests.EditMode.Fakes;

namespace ZooWorld.Tests.EditMode.Movement
{
    public sealed class LinearMovementTests
    {
        private const float Tolerance = 0.001f;
        private const float Step = 0.25f;

        [Test]
        public void Speed_IsConstantOnceReached()
        {
            var movement = CreateMovement(1000f);
            var velocity = Vector3.zero;

            for (var i = 0; i < 40; i++)
            {
                velocity = movement.NextVelocity(new BodyState(Vector3.zero, velocity), Step);

                Assert.That(velocity.magnitude, Is.EqualTo(3f).Within(Tolerance));
            }
        }

        [Test]
        public void AfterBounce_RegainsSpeedGradually()
        {
            var movement = CreateMovement(4f);

            var velocity = movement.NextVelocity(default, Step);

            Assert.That(velocity.magnitude, Is.EqualTo(1f).Within(Tolerance));
        }

        [Test]
        public void FallingSpeed_IsLeftToPhysics()
        {
            var movement = CreateMovement(1000f);

            var velocity = movement.NextVelocity(new BodyState(Vector3.zero, Vector3.down * 5f), Step);

            Assert.That(velocity.y, Is.EqualTo(-5f));
        }

        [Test]
        public void BetweenTurns_MovesStraight()
        {
            var movement = CreateMovement(1000f);
            var first = movement.NextVelocity(default, Step);

            for (var elapsed = 2f * Step; elapsed < 2f; elapsed += Step)
            {
                var next = movement.NextVelocity(default, Step);

                Assert.That(Vector3.Distance(next, first), Is.LessThan(Tolerance));
            }
        }

        [Test]
        public void AfterTurnInterval_ChangesDirection()
        {
            var movement = CreateMovement(1000f);
            var first = movement.NextVelocity(default, Step);
            var latest = first;

            for (var elapsed = 2f * Step; elapsed <= 2f + Step; elapsed += Step)
            {
                latest = movement.NextVelocity(default, Step);
            }

            Assert.That(Vector3.Distance(latest, first), Is.GreaterThan(Tolerance));
        }

        [Test]
        public void OutsideArea_AlwaysHeadsBackInside()
        {
            var movement = CreateMovement(1000f);
            var outside = new BodyState(new Vector3(0f, 0f, 6f), Vector3.zero);

            for (var i = 0; i < 100; i++)
            {
                Assert.That(movement.NextVelocity(outside, Step).z, Is.LessThan(0f));
            }
        }

        [Test]
        public void ReturnHeading_IsKeptAfterReentry()
        {
            var movement = CreateMovement(1000f);
            var returning = movement.NextVelocity(new BodyState(new Vector3(0f, 0f, 6f), Vector3.zero), Step);

            var inside = movement.NextVelocity(default, Step);

            Assert.That(Vector3.Distance(inside, returning), Is.LessThan(Tolerance));
        }

        private static LinearMovement CreateMovement(float acceleration)
        {
            var settings = new LinearSettings(3f, acceleration, new FloatRange(2f, 2f));
            return new LinearMovement(settings, new FakePlayArea(), new SeededRandom(1));
        }
    }
}
