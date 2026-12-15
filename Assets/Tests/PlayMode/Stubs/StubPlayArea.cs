using UnityEngine;
using ZooWorld.Core.Area;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class StubPlayArea : IPlayArea
    {
        public Rect Bounds { get; } = new(-50f, -50f, 100f, 100f);
    }
}
