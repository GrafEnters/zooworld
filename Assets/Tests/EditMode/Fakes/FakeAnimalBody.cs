using System;
using UnityEngine;
using ZooWorld.Core.Animals;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakeAnimalBody : IAnimalBody
    {
        public event Action<IAnimalBody, IAnimalBody> Collided;

        public Vector3 Position { get; set; }
        public Vector3 Velocity { get; set; }
        public bool HasCollisionListeners => Collided != null;

        public void CollideWith(IAnimalBody other)
        {
            Collided?.Invoke(this, other);
        }
    }
}
