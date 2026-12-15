using UnityEngine;

namespace ZooWorld.Core.Movement
{
    public static class Steering
    {
        public static Vector3 TowardsHorizontal(Vector3 velocity, Vector3 targetVelocity, float maxChange)
        {
            var target = new Vector3(targetVelocity.x, velocity.y, targetVelocity.z);
            return Vector3.MoveTowards(velocity, target, maxChange);
        }
    }
}
