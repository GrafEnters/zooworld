using UnityEngine;
using ZooWorld.Core.Area;

namespace ZooWorld.Gameplay.Area
{
    public sealed class CameraPlayArea : IPlayArea
    {
        public Rect Bounds
        {
            get
            {
                var min = GroundPointAt(Vector2.zero);
                var max = GroundPointAt(Vector2.one);
                return Rect.MinMaxRect(min.x, min.z, max.x, max.z);
            }
        }

        private static readonly Plane Ground = new(Vector3.up, Vector3.zero);

        private readonly Camera _camera;

        public CameraPlayArea(Camera camera)
        {
            _camera = camera;
        }

        private Vector3 GroundPointAt(Vector2 viewportPoint)
        {
            var ray = _camera.ViewportPointToRay(viewportPoint);
            Ground.Raycast(ray, out var distance);
            return ray.GetPoint(distance);
        }
    }
}
