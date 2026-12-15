using UnityEngine;
using VContainer.Unity;
using ZooWorld.Core.Animals;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AnimalSimulation : IFixedTickable
    {
        private readonly AnimalPopulation _population;

        public AnimalSimulation(AnimalPopulation population)
        {
            _population = population;
        }

        public void FixedTick()
        {
            _population.Tick(Time.fixedDeltaTime);
        }
    }
}
