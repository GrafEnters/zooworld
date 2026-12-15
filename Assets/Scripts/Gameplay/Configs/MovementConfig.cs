using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs
{
    public abstract class MovementConfig : ScriptableObject, IMovementConfig
    {
        public abstract IMovement Create(IPlayArea area, IRandom random);
    }
}
