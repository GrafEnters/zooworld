using System;
using UnityEngine;

namespace ZooWorld.Core.Movement
{
    [Serializable]
    public struct JumpSettings
    {
        [field: SerializeField, Min(0f)] public float Distance { get; private set; }
        [field: SerializeField, Min(0.01f)] public float Height { get; private set; }
        [field: SerializeField, Min(0.01f)] public float Interval { get; private set; }

        public JumpSettings(float distance, float height, float interval)
        {
            Distance = distance;
            Height = height;
            Interval = interval;
        }
    }
}
