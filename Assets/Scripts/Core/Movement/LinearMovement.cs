using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.Movement
{
    public sealed class LinearMovement : IMovement
    {
        private readonly LinearSettings _settings;
        private readonly IPlayArea _area;
        private readonly IRandom _random;
        private Vector3 _heading;
        private float _timeToTurn;

        public LinearMovement(LinearSettings settings, IPlayArea area, IRandom random)
        {
            _settings = settings;
            _area = area;
            _random = random;
            Turn();
        }

        public Vector3 NextVelocity(BodyState body, float deltaTime)
        {
            _timeToTurn -= deltaTime;

            if (_timeToTurn <= 0f)
            {
                Turn();
            }

            _heading = AreaBoundary.TurnInside(body.Position, _heading, _area.Bounds);
            return Steering.TowardsHorizontal(
                body.Velocity, _heading * _settings.Speed, _settings.Acceleration * deltaTime);
        }

        private void Turn()
        {
            _heading = _random.NextDirection();
            _timeToTurn = _random.NextInRange(_settings.TurnInterval);
        }
    }
}
