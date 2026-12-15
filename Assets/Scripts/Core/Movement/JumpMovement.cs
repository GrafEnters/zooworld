using System;
using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.Movement
{
    public sealed class JumpMovement : IMovement
    {
        public JumpMovement(JumpSettings settings, float gravity, IPlayArea area, IRandom random) => throw new NotImplementedException();

        public Vector3 NextVelocity(BodyState body, float deltaTime) => throw new NotImplementedException();
    }
}
