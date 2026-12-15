using System.Collections.Generic;
using UnityEngine;

namespace ZooWorld.Core.Randomness
{
    public static class RandomExtensions
    {
        private const float FullTurn = 2f * Mathf.PI;

        public static float NextInRange(this IRandom random, FloatRange range)
        {
            return Mathf.Lerp(range.Min, range.Max, random.NextValue());
        }

        public static T NextItem<T>(this IRandom random, IReadOnlyList<T> items)
        {
            return items[(int)(random.NextValue() * items.Count)];
        }

        public static Vector3 NextDirection(this IRandom random)
        {
            var angle = random.NextValue() * FullTurn;
            return new Vector3(Mathf.Cos(angle), 0f, Mathf.Sin(angle));
        }

        public static Vector3 NextPointInside(this IRandom random, Rect bounds)
        {
            var x = random.NextInRange(new FloatRange(bounds.xMin, bounds.xMax));
            var z = random.NextInRange(new FloatRange(bounds.yMin, bounds.yMax));
            return new Vector3(x, 0f, z);
        }
    }
}
