using UnityEngine;

namespace ZooWorld.Core.Movement
{
    public readonly struct BodyState
    {
        public Vector3 Position { get; }
        public Vector3 Velocity { get; }

        public BodyState(Vector3 position, Vector3 velocity)
        {
            Position = position;
            Velocity = velocity;
        }
    }
}
