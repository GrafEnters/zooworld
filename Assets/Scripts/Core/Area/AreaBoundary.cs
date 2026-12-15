using UnityEngine;

namespace ZooWorld.Core.Area
{
    public static class AreaBoundary
    {
        private const float MinInwardShare = 0.25f;

        public static Vector3 TurnInside(Vector3 position, Vector3 direction, Rect bounds)
        {
            if (bounds.Contains(new Vector2(position.x, position.z)))
            {
                return direction;
            }

            var x = TurnAxisInside(position.x, direction.x, bounds.xMin, bounds.xMax);
            var z = TurnAxisInside(position.z, direction.z, bounds.yMin, bounds.yMax);
            return new Vector3(x, 0f, z).normalized;
        }

        private static float TurnAxisInside(float position, float direction, float min, float max)
        {
            var inwardShare = Mathf.Max(Mathf.Abs(direction), MinInwardShare);

            if (position < min)
            {
                return inwardShare;
            }

            return position > max ? -inwardShare : direction;
        }
    }
}
