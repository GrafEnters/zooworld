using System;
using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.Movement
{
    public sealed class LinearMovement : IMovement
    {
        public LinearMovement(LinearSettings settings, IPlayArea area, IRandom random) => throw new NotImplementedException();

        public Vector3 NextVelocity(BodyState body, float deltaTime) => throw new NotImplementedException();
    }
}
