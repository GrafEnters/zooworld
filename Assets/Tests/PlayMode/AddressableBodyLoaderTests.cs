using System;
using System.Collections;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine.TestTools;
using ZooWorld.Gameplay.Animals;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class AddressableBodyLoaderTests
    {
        private const string Frog = "Frog";
        private const string Missing = "Missing";

        private AddressableBodyLoader _loader;

        [SetUp]
        public void SetUp()
        {
            _loader = new AddressableBodyLoader();
        }

        [TearDown]
        public void TearDown()
        {
            LogAssert.ignoreFailingMessages = false;
            _loader.Dispose();
        }

        [UnityTest]
        public IEnumerator Load_ReturnsPrefab()
        {
            return UniTask.ToCoroutine(async () =>
            {
                var prefab = await _loader.LoadAsync(Frog, CancellationToken.None);

                Assert.That(prefab.name, Is.EqualTo(Frog));
                Assert.That(prefab.gameObject.scene.IsValid(), Is.False);
            });
        }

        [UnityTest]
        public IEnumerator Unloaded_CanBeLoadedAgain()
        {
            return UniTask.ToCoroutine(async () =>
            {
                await _loader.LoadAsync(Frog, CancellationToken.None);
                _loader.Unload(Frog);

                var prefab = await _loader.LoadAsync(Frog, CancellationToken.None);

                Assert.That(prefab.name, Is.EqualTo(Frog));
            });
        }

        [UnityTest]
        public IEnumerator FailedLoad_ThrowsEveryTime()
        {
            return UniTask.ToCoroutine(async () =>
            {
                LogAssert.ignoreFailingMessages = true;

                Assert.That(await FailsToLoad(Missing), Is.True);
                Assert.That(await FailsToLoad(Missing), Is.True);
            });
        }

        private async UniTask<bool> FailsToLoad(string key)
        {
            try
            {
                await _loader.LoadAsync(key, CancellationToken.None);
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }
}
