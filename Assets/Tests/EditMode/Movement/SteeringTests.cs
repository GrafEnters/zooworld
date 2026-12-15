using NUnit.Framework;
using UnityEngine;
using ZooWorld.Core.Movement;

namespace ZooWorld.Tests.EditMode.Movement
{
    public sealed class SteeringTests
    {
        [Test]
        public void SmallChange_IsLimited()
        {
            var result = Steering.TowardsHorizontal(Vector3.zero, new Vector3(5f, 0f, 0f), 2f);

            Assert.That(result, Is.EqualTo(new Vector3(2f, 0f, 0f)));
        }

        [Test]
        public void LargeChange_StopsAtTarget()
        {
            var result = Steering.TowardsHorizontal(Vector3.zero, new Vector3(3f, 0f, 4f), 100f);

            Assert.That(result, Is.EqualTo(new Vector3(3f, 0f, 4f)));
        }

        [Test]
        public void VerticalVelocity_IsPreserved()
        {
            var result = Steering.TowardsHorizontal(new Vector3(0f, -7f, 0f), new Vector3(3f, 0f, 4f), 100f);

            Assert.That(result, Is.EqualTo(new Vector3(3f, -7f, 4f)));
        }
    }
}
