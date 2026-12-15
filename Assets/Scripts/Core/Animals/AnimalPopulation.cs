using System.Collections.Generic;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Core.Animals
{
    public sealed class AnimalPopulation
    {
        public int Count => _animals.Count;

        private readonly Dictionary<IAnimalBody, Animal> _animals = new();
        private readonly EncounterResolver _encounters;

        public AnimalPopulation(EncounterResolver encounters)
        {
            _encounters = encounters;
        }

        public void Add(Animal animal)
        {
            _animals.Add(animal.Body, animal);
            animal.Body.Collided += OnBodiesCollided;
            animal.Died += OnAnimalDied;
        }

        public void Tick(float deltaTime)
        {
            foreach (var animal in _animals.Values)
            {
                animal.Tick(deltaTime);
            }
        }

        private void OnBodiesCollided(IAnimalBody firstBody, IAnimalBody secondBody)
        {
            if (_animals.TryGetValue(firstBody, out var first) && _animals.TryGetValue(secondBody, out var second))
            {
                _encounters.Resolve(first, second);
            }
        }

        private void OnAnimalDied(Animal animal)
        {
            animal.Died -= OnAnimalDied;
            animal.Body.Collided -= OnBodiesCollided;
            _animals.Remove(animal.Body);
        }
    }
}
