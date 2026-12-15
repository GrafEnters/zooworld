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

        [Test]
        public void Ground_ReachesScreenEdges([Values(22f / 9f, 20f, 50f)] float aspect)
        {
            _container.Resolve<Camera>().aspect = aspect;
            var bounds = _container.Resolve<IPlayArea>().Bounds;

            Assert.That(IsAboveGround(new Vector3(bounds.xMin, 1f, bounds.yMin)), Is.True);
            Assert.That(IsAboveGround(new Vector3(bounds.xMax, 1f, bounds.yMax)), Is.True);
        }

        private static bool IsAboveGround(Vector3 position)
        {
            return Physics.Raycast(position, Vector3.down, 2f);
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
