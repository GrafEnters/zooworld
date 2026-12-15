using System.Collections.Generic;
using System.Linq;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.AddressableAssets;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Gameplay.Configs;

namespace ZooWorld.Tests.EditMode.Assets {
    public sealed class AnimalConfigTests {
        private const string ConfigFolder = "Assets/Configs/Animals/";
        private const string PrefabFolder = "Assets/Prefabs/Animals/";

        private static IEnumerable<string> Paths =>
            AssetDatabase.FindAssets("t:AnimalConfig").Select(AssetDatabase.GUIDToAssetPath);

        [Test]
        public void Animals_Exist() {
            Assert.That(Paths, Is.Not.Empty);
        }

        [TestCaseSource(nameof(Paths))]
        public void Animal_LiesInFolderTheGameLoads(string path) {
            Assert.That(path, Does.StartWith(ConfigFolder));
        }

        [TestCaseSource(nameof(Paths))]
        public void Animal_HasMovement(string path) {
            Assert.That(Load(path).Movement, Is.InstanceOf<MovementConfig>());
        }

        [TestCaseSource(nameof(Paths))]
        public void Animal_HasAddressableBody(string path) {
            var key = Load(path).BodyKey;

            var body = AssetDatabase.LoadAssetAtPath<AnimalBody>(AssetDatabase.GUIDToAssetPath(key));
            var entry = AddressableAssetSettingsDefaultObject.Settings.FindAssetEntry(key, true);

            Assert.That(body != null, Is.True);
            Assert.That(entry, Is.Not.Null);
        }

        [TestCaseSource(nameof(Paths))]
        public void Animal_DoesNotPullPrefabs(string path) {
            Assert.That(PrefabsPulledBy(path), Is.Empty);
        }

        [Test]
        public void Scene_DoesNotPullPrefabs() {
            Assert.That(PrefabsPulledBy("Assets/Scenes/Game.unity"), Is.Empty);
        }

        private static AnimalConfig Load(string path) {
            return AssetDatabase.LoadAssetAtPath<AnimalConfig>(path);
        }

        private static IEnumerable<string> PrefabsPulledBy(string path) {
            return AssetDatabase.GetDependencies(path, true).Where(dependency => dependency.StartsWith(PrefabFolder));
        }
    }
}
