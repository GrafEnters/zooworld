using UnityEngine;
using ZooWorld.Core.Movement;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakeMovement : IMovement
    {
        public BodyState LastBody { get; private set; }
        public float LastDeltaTime { get; private set; }
        public Vector3 Result { get; set; }

        public Vector3 NextVelocity(BodyState body, float deltaTime)
        {
            LastBody = body;
            LastDeltaTime = deltaTime;
            return Result;
        }
    }
}
