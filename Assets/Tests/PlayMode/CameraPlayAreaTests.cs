using NUnit.Framework;
using UnityEngine;
using ZooWorld.Gameplay.Area;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class CameraPlayAreaTests
    {
        private const float Tolerance = 0.01f;
        private Camera _camera;

        [SetUp]
        public void SetUp()
        {
            _camera = new GameObject("Camera").AddComponent<Camera>();
            _camera.transform.SetPositionAndRotation(new Vector3(1f, 10f, 2f), Quaternion.Euler(90f, 0f, 0f));
            _camera.fieldOfView = 90f;
            _camera.aspect = 2f;
        }

        [TearDown]
        public void TearDown()
        {
            Object.Destroy(_camera.gameObject);
        }

        [Test]
        public void Bounds_MatchGroundVisibleFromAbove()
        {
            AssertBounds(new CameraPlayArea(_camera).Bounds, -19f, 21f, -8f, 12f);
        }

        [Test]
        public void Bounds_FollowAspectRatio()
        {
            var area = new CameraPlayArea(_camera);
            _camera.aspect = 1f;

            AssertBounds(area.Bounds, -9f, 11f, -8f, 12f);
        }

        private static void AssertBounds(Rect bounds, float xMin, float xMax, float zMin, float zMax)
        {
            Assert.That(bounds.xMin, Is.EqualTo(xMin).Within(Tolerance));
            Assert.That(bounds.xMax, Is.EqualTo(xMax).Within(Tolerance));
            Assert.That(bounds.yMin, Is.EqualTo(zMin).Within(Tolerance));
            Assert.That(bounds.yMax, Is.EqualTo(zMax).Within(Tolerance));
        }
    }
}
