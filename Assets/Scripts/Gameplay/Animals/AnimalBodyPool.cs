using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Pool;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AnimalBodyPool
    {
        private readonly Dictionary<AnimalBody, ObjectPool<AnimalBody>> _pools = new();

        public AnimalBody Get(AnimalBody prefab, Vector3 position)
        {
            if (!_pools.TryGetValue(prefab, out var pool))
            {
                pool = CreatePool(prefab);
                _pools.Add(prefab, pool);
            }

            var body = pool.Get();
            body.PlaceAt(position);
            return body;
        }

        public void Release(AnimalBody prefab, AnimalBody body)
        {
            _pools[prefab].Release(body);
        }

        private static ObjectPool<AnimalBody> CreatePool(AnimalBody prefab)
        {
            return new ObjectPool<AnimalBody>(
                createFunc: () => Object.Instantiate(prefab),
                actionOnGet: body => body.gameObject.SetActive(true),
                actionOnRelease: body => body.gameObject.SetActive(false),
                actionOnDestroy: body => Object.Destroy(body.gameObject));
        }
    }
}
