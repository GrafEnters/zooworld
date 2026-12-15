using System;
using System.Collections;
using System.Linq;
using System.Threading;
using Cysharp.Threading.Tasks;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.PlayMode {
    public sealed class AddressableAnimalCatalogTests {
        [UnityTest]
        public IEnumerator Load_FindsEveryAnimalInNameOrder() {
            return UniTask.ToCoroutine(async () => {
                using var catalog = new AddressableAnimalCatalog();

                var animals = await catalog.LoadAsync(CancellationToken.None);

                var names = animals.Cast<AnimalConfig>().Select(animal => animal.name).ToArray();
                Assert.That(names, Is.SupersetOf(new[] { "Frog", "Snake" }));
                Assert.That(names, Is.EqualTo(names.OrderBy(name => name, StringComparer.Ordinal)));
            });
        }

        [Test]
        public void Dispose_WithoutLoading_IsSafe() {
            var catalog = new AddressableAnimalCatalog();

            Assert.DoesNotThrow(catalog.Dispose);
        }

        [UnityTest]
        public IEnumerator Dispose_DuringLoading_LogsNoErrors() {
            var catalog = new AddressableAnimalCatalog();
            using var cancellation = new CancellationTokenSource();
            catalog.LoadAsync(cancellation.Token).SuppressCancellationThrow().Forget();

            catalog.Dispose();
            cancellation.Cancel();

            yield return new WaitForSeconds(0.5f);
        }

        [UnityTest]
        public IEnumerator Load_AfterCancelledLoad_Succeeds() {
            return UniTask.ToCoroutine(async () => {
                using var catalog = new AddressableAnimalCatalog();
                using var cancellation = new CancellationTokenSource();
                var cancelled = catalog.LoadAsync(cancellation.Token).SuppressCancellationThrow();
                cancellation.Cancel();
                await cancelled;

                var animals = await catalog.LoadAsync(CancellationToken.None);

                Assert.That(animals, Is.Not.Empty);
            });
        }
    }
}
