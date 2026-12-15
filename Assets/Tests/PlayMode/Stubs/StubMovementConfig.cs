using System;
using ZooWorld.Core.Area;
using ZooWorld.Core.Movement;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class StubMovementConfig : IMovementConfig
    {
        private readonly Func<IPlayArea, IRandom, IMovement> _create;

        public StubMovementConfig(Func<IPlayArea, IRandom, IMovement> create)
        {
            _create = create;
        }

        public IMovement Create(IPlayArea area, IRandom random)
        {
            return _create(area, random);
        }
    }
}
