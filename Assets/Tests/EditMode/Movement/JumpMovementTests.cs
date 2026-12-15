using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;
using ZooWorld.Tests.EditMode.Fakes;

namespace ZooWorld.Tests.EditMode.Movement
{
    public sealed class JumpMovementTests
    {
        private const float Tolerance = 0.001f;
        private const float Gravity = 8f;
        private const float Step = 0.25f;
        private static readonly JumpSettings Settings = new(3f, 1f, 2f);
        private static readonly Vector3 Knock = new(1f, -2f, 3f);

        [Test]
        public void BeforeInterval_LeavesVelocityToPhysics()
        {
            var movement = CreateMovement();

            for (var elapsed = Step; elapsed < 2f; elapsed += Step)
            {
                Assert.That(movement.NextVelocity(new BodyState(Vector3.zero, Knock), Step), Is.EqualTo(Knock));
            }
        }

        [Test]
        public void AfterInterval_LaunchesForFixedDistance()
        {
            var movement = CreateMovement();
            Skip(movement, 2f - Step);

            var launch = movement.NextVelocity(new BodyState(Vector3.zero, Knock), Step);

            Assert.That(launch.y, Is.EqualTo(4f).Within(Tolerance));
            Assert.That(new Vector2(launch.x, launch.z).magnitude, Is.EqualTo(3f).Within(Tolerance));
        }

        [Test]
        public void Jumps_RepeatEveryInterval()
        {
            var movement = CreateMovement();
            var jumps = 0;

            for (var elapsed = Step; elapsed <= 8f; elapsed += Step)
            {
                if (movement.NextVelocity(default, Step).y > 0f)
                {
                    jumps++;
                }
            }

            Assert.That(jumps, Is.EqualTo(4));
        }

        [Test]
        public void AfterAirTime_StopsSlidingOnce()
        {
            var movement = CreateMovement();
            Skip(movement, 2f);
            Skip(movement, 1f - Step);

            var landing = movement.NextVelocity(new BodyState(Vector3.zero, Knock), Step);
            var afterLanding = movement.NextVelocity(new BodyState(Vector3.zero, Knock), Step);

            Assert.That(landing, Is.EqualTo(new Vector3(0f, Knock.y, 0f)));
            Assert.That(afterLanding, Is.EqualTo(Knock));
        }

        [Test]
        public void OutsideArea_AlwaysJumpsBackInside()
        {
            var movement = CreateMovement();
            var outside = new BodyState(new Vector3(11f, 0f, 0f), Vector3.zero);

            for (var elapsed = Step; elapsed <= 40f; elapsed += Step)
            {
                Assert.That(movement.NextVelocity(outside, Step).x, Is.LessThanOrEqualTo(0f));
            }
        }

        [Test]
        public void Directions_VaryBetweenJumps()
        {
            var movement = CreateMovement();
            Skip(movement, 2f - Step);
            var first = movement.NextVelocity(default, Step);
            Skip(movement, 2f - Step);
            var second = movement.NextVelocity(default, Step);

            Assert.That(Vector3.Distance(first, second), Is.GreaterThan(Tolerance));
        }

        private static JumpMovement CreateMovement()
        {
            return new JumpMovement(Settings, Gravity, new FakePlayArea(), new SeededRandom(1));
        }

        private static void Skip(IMovement movement, float duration)
        {
            for (var elapsed = Step; elapsed <= duration; elapsed += Step)
            {
                movement.NextVelocity(default, Step);
            }
        }
    }
}
