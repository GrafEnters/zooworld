using System;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using ZooWorld.Gameplay.Animals;

namespace ZooWorld.Tests.PlayMode.Stubs
{
    public sealed class StubBodyLoader : IBodyPrefabLoader
    {
        public List<string> Loaded { get; } = new();
        public List<string> Unloaded { get; } = new();
        public float Seconds { get; set; }
        public int FailuresLeft { get; set; }

        private readonly AnimalBody _prefab;

        public StubBodyLoader(AnimalBody prefab)
        {
            _prefab = prefab;
        }

        public async UniTask<AnimalBody> LoadAsync(string key, CancellationToken cancellation)
        {
            Loaded.Add(key);

            if (FailuresLeft > 0)
            {
                FailuresLeft--;
                throw new InvalidOperationException("No connection");
            }

            if (Seconds > 0f)
            {
                await UniTask.Delay(TimeSpan.FromSeconds(Seconds), cancellationToken: cancellation);
            }

            return _prefab;
        }

        public void Unload(string key)
        {
            Unloaded.Add(key);
        }
    }
}
