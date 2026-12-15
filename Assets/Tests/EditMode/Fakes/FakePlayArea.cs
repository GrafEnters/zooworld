using UnityEngine;
using ZooWorld.Core.Area;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakePlayArea : IPlayArea
    {
        public Rect Bounds { get; } = new(-10f, -5f, 20f, 10f);
    }
}
