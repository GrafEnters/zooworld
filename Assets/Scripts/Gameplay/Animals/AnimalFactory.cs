using UnityEngine;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AnimalFactory
    {
        private readonly AnimalBodyPool _bodies;
        private readonly IPlayArea _area;
        private readonly IRandom _random;

        public AnimalFactory(AnimalBodyPool bodies, IPlayArea area, IRandom random)
        {
            _bodies = bodies;
            _area = area;
            _random = random;
        }

        public Animal Create(IAnimalConfig config, Vector3 position)
        {
            var body = _bodies.Get(config.BodyPrefab, position);
            var movement = config.Movement.Create(_area, _random.Fork());
            var animal = new Animal(config.Role, body, movement);
            animal.Died += _ => _bodies.Release(config.BodyPrefab, body);
            return animal;
        }
    }
}
