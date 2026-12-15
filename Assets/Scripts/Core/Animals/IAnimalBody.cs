using System;
using UnityEngine;

namespace ZooWorld.Core.Animals
{
    public interface IAnimalBody
    {
        event Action<IAnimalBody, IAnimalBody> Collided;

        Vector3 Position { get; }
        Vector3 Velocity { get; set; }
    }
}
