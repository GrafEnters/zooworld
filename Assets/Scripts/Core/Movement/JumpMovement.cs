using UnityEngine;
using ZooWorld.Core.Area;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.Movement
{
    public sealed class JumpMovement : IMovement
    {
        private readonly JumpSettings _settings;
        private readonly float _gravity;
        private readonly IPlayArea _area;
        private readonly IRandom _random;
        private float _timeToJump;
        private float _timeToLanding;

        public JumpMovement(JumpSettings settings, float gravity, IPlayArea area, IRandom random)
        {
            _settings = settings;
            _gravity = gravity;
            _area = area;
            _random = random;
            _timeToJump = settings.Interval;
        }

        public Vector3 NextVelocity(BodyState body, float deltaTime)
        {
            var wasInAir = _timeToLanding > 0f;
            _timeToLanding -= deltaTime;
            _timeToJump -= deltaTime;

            if (_timeToJump <= 0f)
            {
                return Jump(body.Position);
            }

            var hasJustLanded = wasInAir && _timeToLanding <= 0f;
            return hasJustLanded ? new Vector3(0f, body.Velocity.y, 0f) : body.Velocity;
        }

        private Vector3 Jump(Vector3 position)
        {
            _timeToJump += _settings.Interval;
            _timeToLanding = BallisticJump.AirTime(_settings.Height, _gravity);

            var direction = AreaBoundary.TurnInside(position, _random.NextDirection(), _area.Bounds);
            return BallisticJump.LaunchVelocity(direction, _settings.Distance, _settings.Height, _gravity);
        }
    }
}
