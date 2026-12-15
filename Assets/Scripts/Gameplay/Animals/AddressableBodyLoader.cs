using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ZooWorld.Gameplay.Animals
{
    public sealed class AddressableBodyLoader : IBodyPrefabLoader, IDisposable
    {
        private readonly Dictionary<string, AsyncOperationHandle<GameObject>> _handles = new();

        public async UniTask<AnimalBody> LoadAsync(string key, CancellationToken cancellation)
        {
            var handle = Addressables.LoadAssetAsync<GameObject>(key);
            _handles.Add(key, handle);

            try
            {
                var prefab = await handle.WithCancellation(cancellation);
                return prefab.GetComponent<AnimalBody>();
            }
            catch
            {
                Unload(key);
                throw;
            }
        }

        public void Unload(string key)
        {
            if (_handles.Remove(key, out var handle))
            {
                Addressables.Release(handle);
            }
        }

        public void Dispose()
        {
            foreach (var handle in _handles.Values)
            {
                Addressables.Release(handle);
            }

            _handles.Clear();
        }
    }
}
