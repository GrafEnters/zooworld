using System;
using UnityEngine;
using ZooWorld.Core.Randomness;

namespace ZooWorld.Core.Movement
{
    [Serializable]
    public struct LinearSettings
    {
        [field: SerializeField, Min(0f)] public float Speed { get; private set; }
        [field: SerializeField, Min(0f)] public float Acceleration { get; private set; }
        [field: SerializeField] public FloatRange TurnInterval { get; private set; }

        public LinearSettings(float speed, float acceleration, FloatRange turnInterval)
        {
            Speed = speed;
            Acceleration = acceleration;
            TurnInterval = turnInterval;
        }
    }
}
