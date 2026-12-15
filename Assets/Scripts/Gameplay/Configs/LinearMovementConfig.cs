using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Zoo World/Movement/Linear", fileName = "LinearMovement")]
    public sealed class LinearMovementConfig : MovementConfig
    {
        [SerializeField] private LinearSettings _settings = new(3f, 20f, new FloatRange(2f, 5f));

        public override IMovement Create(IPlayArea area, IRandom random)
        {
            return new LinearMovement(_settings, area, random);
        }
    }
}
