using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Gameplay.Configs
{
    [CreateAssetMenu(menuName = "Zoo World/Movement/Jump", fileName = "JumpMovement")]
    public sealed class JumpMovementConfig : MovementConfig
    {
        [SerializeField] private JumpSettings _settings = new(2f, 1f, 1.5f);

        public override IMovement Create(IPlayArea area, IRandom random)
        {
            return new JumpMovement(_settings, Physics.gravity.magnitude, area, random);
        }
    }
}
