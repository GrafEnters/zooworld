using UnityEngine;

namespace ZooWorld.Gameplay.Presentation
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class VelocityFacing : MonoBehaviour
    {
        private const float MinSpeed = 0.2f;

        [SerializeField, Min(0f)] private float _degreesPerSecond = 540f;

        private Rigidbody _body;

        private void Awake()
        {
            _body = GetComponent<Rigidbody>();
        }

        private void FixedUpdate()
        {
            var heading = Vector3.ProjectOnPlane(_body.linearVelocity, Vector3.up);
            if (heading.magnitude < MinSpeed)
            {
                return;
            }

            var target = Quaternion.LookRotation(heading);
            _body.MoveRotation(Quaternion.RotateTowards(_body.rotation, target, _degreesPerSecond * Time.fixedDeltaTime));
        }
    }
}
