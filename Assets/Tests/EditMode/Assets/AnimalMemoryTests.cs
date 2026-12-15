using System.Linq;
using NUnit.Framework;
using UnityEditor;

namespace ZooWorld.Tests.EditMode.Assets
{
    public sealed class AnimalMemoryTests
    {
        [Test]
        public void GameScene_DoesNotPullAnimalPrefabs()
        {
            var dependencies = AssetDatabase.GetDependencies("Assets/Scenes/Game.unity", true);

            Assert.That(dependencies, Has.Member("Assets/Configs/Animals/Frog.asset"));
            Assert.That(dependencies.Where(path => path.StartsWith("Assets/Prefabs/Animals/")), Is.Empty);
        }
    }
}
