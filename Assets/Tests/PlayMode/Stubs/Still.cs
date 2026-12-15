using UnityEngine;
using ZooWorld.Core.Movement;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class Still : IMovement
    {
        public Vector3 NextVelocity(BodyState body, float deltaTime)
        {
            return body.Velocity;
        }
    }
}
