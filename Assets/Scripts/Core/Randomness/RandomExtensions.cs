using System;
using System.Collections.Generic;
using UnityEngine;

namespace ZooWorld.Core.Randomness
{
    public static class RandomExtensions
    {
        public static float NextInRange(this IRandom random, FloatRange range) => throw new NotImplementedException();

        public static T NextItem<T>(this IRandom random, IReadOnlyList<T> items) => throw new NotImplementedException();

        public static Vector3 NextDirection(this IRandom random) => throw new NotImplementedException();

        public static Vector3 NextPointInside(this IRandom random, Rect bounds) => throw new NotImplementedException();
    }
}
