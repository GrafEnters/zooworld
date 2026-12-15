using System.Collections;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.TestTools;
using VContainer;
using ZooWorld.Bootstrap;
using ZooWorld.Core.Area;
using ZooWorld.Core.FoodChain;
using ZooWorld.Gameplay.Animals;

namespace ZooWorld.Tests.PlayMode
{
    public sealed class GameSceneTests
    {
        private const float GameSeconds = 60f;
        private const float AllowedOvershoot = 4f;

        private IObjectResolver _container;

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            yield return SceneManager.LoadSceneAsync("Game");
            _container = Object.FindAnyObjectByType<GameLifetimeScope>().Container;
            Time.timeScale = 10f;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            Time.timeScale = 1f;
            var empty = SceneManager.CreateScene("Empty");
            var game = SceneManager.GetActiveScene();
            SceneManager.SetActiveScene(empty);
            yield return SceneManager.UnloadSceneAsync(game);
        }

        [UnityTest]
        public IEnumerator AnimalsAppearEatEachOtherAndStayOnScreen()
        {
            var meals = 0;
            _container.Resolve<IFoodChainEvents>().AnimalEaten += _ => meals++;

            yield return new WaitForSeconds(GameSeconds);

            var bodies = Object.FindObjectsByType<AnimalBody>(FindObjectsInactive.Exclude);
            Assert.That(bodies, Is.Not.Empty);
            Assert.That(meals, Is.Positive);
            Assert.That(bodies, Has.All.Matches<AnimalBody>(IsNearArea));
        }

        private bool IsNearArea(AnimalBody body)
        {
            var bounds = _container.Resolve<IPlayArea>().Bounds;
            var position = body.Position;
            return position.x > bounds.xMin - AllowedOvershoot && position.x < bounds.xMax + AllowedOvershoot
                && position.z > bounds.yMin - AllowedOvershoot && position.z < bounds.yMax + AllowedOvershoot;
        }
    }
}
