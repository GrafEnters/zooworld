using ZooWorld.Core.Area;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs
{
    public interface IMovementConfig
    {
        IMovement Create(IPlayArea area, IRandom random);
    }
}
