using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AnimalBodyPool
    {
        private readonly IBodyPrefabLoader _loader;
        private readonly Dictionary<string, ObjectPool<AnimalBody>> _pools = new();

        public AnimalBodyPool(IBodyPrefabLoader loader)
        {
            _loader = loader;
        }

        public async UniTask<AnimalBody> RentAsync(string key, CancellationToken cancellation)
        {
            if (!_pools.TryGetValue(key, out var pool))
            {
                pool = CreatePool(await _loader.LoadAsync(key, cancellation));
                _pools.Add(key, pool);
            }

            return pool.Get();
        }

        public void Return(string key, AnimalBody body)
        {
            var pool = _pools[key];
            pool.Release(body);

            if (pool.CountActive == 0)
            {
                pool.Dispose();
                _pools.Remove(key);
                _loader.Unload(key);
            }
        }

        private static ObjectPool<AnimalBody> CreatePool(AnimalBody prefab)
        {
            return new ObjectPool<AnimalBody>(
                createFunc: () => CreateHidden(prefab),
                actionOnRelease: Hide,
                actionOnDestroy: body => Object.Destroy(body.gameObject));
        }

        private static AnimalBody CreateHidden(AnimalBody prefab)
        {
            var body = Object.Instantiate(prefab);
            Hide(body);
            return body;
        }

        private static void Hide(AnimalBody body)
        {
            body.gameObject.SetActive(false);
        }
    }
}
