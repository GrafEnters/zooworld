using System;
using UnityEngine;

namespace ZooWorld.Core.Randomness
{
    [Serializable]
    public struct FloatRange
    {
        [field: SerializeField] public float Min { get; private set; }
        [field: SerializeField] public float Max { get; private set; }

        public FloatRange(float min, float max)
        {
            Min = min;
            Max = max;
        }
    }
}
