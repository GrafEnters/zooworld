using System;
using UnityEngine;
using ZooWorld.Core.Animals;

namespace ZooWorld.Gameplay.Animals
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class AnimalBody : MonoBehaviour, IAnimalBody
    {
        public event Action<IAnimalBody, IAnimalBody> Collided;

        public Vector3 Position => throw new NotImplementedException();

        public Vector3 Velocity
        {
            get => throw new NotImplementedException();
            set => throw new NotImplementedException();
        }

        public void PlaceAt(Vector3 position) => throw new NotImplementedException();
    }
}
