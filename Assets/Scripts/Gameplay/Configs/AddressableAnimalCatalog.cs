using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine.AddressableAssets;
using UnityEngine.ResourceManagement.AsyncOperations;

namespace ZooWorld.Gameplay.Configs {
    public sealed class AddressableAnimalCatalog : IAnimalCatalog, IDisposable {
        private const string Label = "AnimalConfig";

        private AsyncOperationHandle<IList<AnimalConfig>> _handle;

        public async UniTask<IReadOnlyList<IAnimalConfig>> LoadAsync(CancellationToken cancellation) {
            _handle = Addressables.LoadAssetsAsync<AnimalConfig>(Label);

            try {
                var animals = await _handle.ToUniTask().AttachExternalCancellation(cancellation);
                return animals.OrderBy(animal => animal.name, StringComparer.Ordinal).ToArray();
            }
            catch {
                Dispose();
                throw;
            }
        }

        public void Dispose() {
            var handle = _handle;
            _handle = default;

            if (!handle.IsValid()) {
                return;
            }

            if (handle.IsDone) {
                handle.Release();
            }
            else {
                handle.ReleaseHandleOnCompletion();
            }
        }
    }
}
