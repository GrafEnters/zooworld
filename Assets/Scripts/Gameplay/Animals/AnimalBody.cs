using System;
using UnityEngine;
using ZooWorld.Core.Animals;

namespace ZooWorld.Gameplay.Animals
{
    [RequireComponent(typeof(Rigidbody))]
    public sealed class AnimalBody : MonoBehaviour, IAnimalBody
    {
        public event Action<IAnimalBody, IAnimalBody> Collided;

        public Vector3 Position => transform.position;

        public Vector3 Velocity
        {
            get => _rigidbody.linearVelocity;
            set => _rigidbody.linearVelocity = value;
        }

        private Rigidbody _rigidbody;

        public void AppearAt(Vector3 position)
        {
            transform.position = position;
            gameObject.SetActive(true);
            _rigidbody.position = position;
            _rigidbody.linearVelocity = Vector3.zero;
            _rigidbody.angularVelocity = Vector3.zero;
        }

        private void Awake()
        {
            _rigidbody = GetComponent<Rigidbody>();
        }

        private void OnCollisionEnter(Collision collision)
        {
            if (collision.gameObject.TryGetComponent<AnimalBody>(out var other))
            {
                Collided?.Invoke(this, other);
            }
        }
    }
}
