using UnityEngine;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.Core.Animals
{
    public interface IAnimal
    {
        FoodChainRole Role { get; }
        bool IsAlive { get; }
        Vector3 Position { get; }
    }
}
