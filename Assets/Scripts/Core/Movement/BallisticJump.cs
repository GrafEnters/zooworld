using UnityEngine;

namespace ZooWorld.Core.Movement
{
    public static class BallisticJump
    {
        public static float AirTime(float height, float gravity)
        {
            return 2f * LaunchSpeed(height, gravity) / gravity;
        }

        public static Vector3 LaunchVelocity(Vector3 direction, float distance, float height, float gravity)
        {
            var horizontal = direction * (distance / AirTime(height, gravity));
            var vertical = Vector3.up * LaunchSpeed(height, gravity);
            return horizontal + vertical;
        }

        private static float LaunchSpeed(float height, float gravity)
        {
            return Mathf.Sqrt(2f * gravity * height);
        }
    }
}
