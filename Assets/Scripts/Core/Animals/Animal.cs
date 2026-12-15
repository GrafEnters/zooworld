using System;
using UnityEngine;
using ZooWorld.Core.FoodChain;
using ZooWorld.Core.Movement;

namespace ZooWorld.Core.Animals
{
    public sealed class Animal : IAnimal
    {
        public event Action<Animal> Died;

        public FoodChainRole Role { get; }
        public IAnimalBody Body { get; }
        public bool IsAlive { get; private set; } = true;
        public Vector3 Position => IsAlive ? Body.Position : _placeOfDeath;

        private readonly IMovement _movement;
        private Vector3 _placeOfDeath;

        public Animal(FoodChainRole role, IAnimalBody body, IMovement movement)
        {
            Role = role;
            Body = body;
            _movement = movement;
        }

        public void Tick(float deltaTime)
        {
            Body.Velocity = _movement.NextVelocity(new BodyState(Body.Position, Body.Velocity), deltaTime);
        }

        public void Die()
        {
            if (!IsAlive)
            {
                return;
            }

            _placeOfDeath = Body.Position;
            IsAlive = false;
            Died?.Invoke(this);
        }
    }
}
