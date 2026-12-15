using UnityEngine;
using VContainer;
using VContainer.Unity;
using ZooWorld.Core.Animals;
using ZooWorld.Core.Area;
using ZooWorld.Core.FoodChain;
using ZooWorld.Core.Randomness;
using ZooWorld.Gameplay.Animals;
using ZooWorld.Gameplay.Area;
using ZooWorld.Gameplay.Configs;
using ZooWorld.UI.DeathCounter;
using ZooWorld.UI.TastyLabel;

namespace ZooWorld.Bootstrap {
    public sealed class GameLifetimeScope : LifetimeScope {
        [SerializeField] private GameConfig _config;
        [SerializeField] private Camera _camera;
        [SerializeField] private DeathCounterView _deathCounter;
        [SerializeField] private TastyLabelBoard _tastyLabels;

        protected override void Configure(IContainerBuilder builder) {
            RegisterRandom(builder);
            RegisterFoodChain(builder);
            RegisterAnimals(builder);
            RegisterUI(builder);
        }

        private void RegisterRandom(IContainerBuilder builder) {
            var root = new SeededRandom(_config.Seed);
            builder.Register<IRandom>(_ => root.Fork(), Lifetime.Transient);
        }

        private static void RegisterFoodChain(IContainerBuilder builder) {
            builder.Register<EncounterResolver>(Lifetime.Singleton).AsSelf().As<IFoodChainEvents>();
        }

        private void RegisterAnimals(IContainerBuilder builder) {
            builder.RegisterInstance<ISpawnConfig>(_config);
            builder.RegisterInstance(_camera);
            builder.Register<IPlayArea, CameraPlayArea>(Lifetime.Singleton);
            builder.Register<IAnimalCatalog, AddressableAnimalCatalog>(Lifetime.Singleton);
            builder.Register<IBodyPrefabLoader, AddressableBodyLoader>(Lifetime.Singleton);
            builder.Register<AnimalBodyPool>(Lifetime.Singleton);
            builder.Register<AnimalFactory>(Lifetime.Singleton);
            builder.Register<AnimalPopulation>(Lifetime.Singleton);
            builder.RegisterEntryPoint<AnimalSpawner>();
            builder.RegisterEntryPoint<AnimalSimulation>();
        }

        private void RegisterUI(IContainerBuilder builder) {
            builder.RegisterInstance<IDeathCounterView>(_deathCounter);
            builder.RegisterInstance<ITastyLabelBoard>(_tastyLabels);
            builder.RegisterEntryPoint<DeathCounterPresenter>();
            builder.RegisterEntryPoint<TastyLabelPresenter>();
        }
    }
}
