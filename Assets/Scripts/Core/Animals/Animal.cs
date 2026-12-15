using System;
using UnityEngine;
using ZooWorld.Core.FoodChain;
using ZooWorld.Core.Movement;

namespace ZooWorld.Core.Animals
{
    public sealed class Animal : IAnimal
    {
        public event Action<Animal> Died;

        public FoodChainRole Role => throw new NotImplementedException();
        public IAnimalBody Body => throw new NotImplementedException();
        public bool IsAlive => throw new NotImplementedException();
        public Vector3 Position => throw new NotImplementedException();

        public Animal(FoodChainRole role, IAnimalBody body, IMovement movement) => throw new NotImplementedException();

        public void Tick(float deltaTime) => throw new NotImplementedException();

        public void Die() => throw new NotImplementedException();
    }
}
