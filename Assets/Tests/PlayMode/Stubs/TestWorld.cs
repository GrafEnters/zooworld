using UnityEngine;
using ZooWorld.Gameplay.Animals;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class TestWorld
    {
        private const float BodyRadius = 0.5f;
        private readonly GameObject _root = new("TestWorld");

        public AnimalBody BodyPrefab { get; }

        public TestWorld()
        {
            BodyPrefab = CreateBodyPrefab();
            CreateGround();
        }

        public void Destroy()
        {
            foreach (var body in Object.FindObjectsByType<AnimalBody>(FindObjectsInactive.Include))
            {
                Object.Destroy(body.gameObject);
            }

            Object.Destroy(_root);
        }

        private AnimalBody CreateBodyPrefab()
        {
            var body = new GameObject("BodyPrefab");
            body.SetActive(false);
            body.transform.SetParent(_root.transform);
            body.AddComponent<SphereCollider>().radius = BodyRadius;
            body.AddComponent<Rigidbody>().constraints = RigidbodyConstraints.FreezeRotation;
            return body.AddComponent<AnimalBody>();
        }

        private void CreateGround()
        {
            var ground = new GameObject("Ground");
            ground.transform.SetParent(_root.transform);
            ground.transform.position = Vector3.down * (BodyRadius + 0.5f);
            ground.AddComponent<BoxCollider>().size = new Vector3(200f, 1f, 200f);
        }
    }
}
