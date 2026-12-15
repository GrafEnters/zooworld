using System;
using UnityEngine;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AnimalFactory
    {
        public AnimalFactory(AnimalBodyPool bodies, IPlayArea area, IRandom random) => throw new NotImplementedException();

        public Animal Create(IAnimalConfig config, Vector3 position) => throw new NotImplementedException();
    }
}
