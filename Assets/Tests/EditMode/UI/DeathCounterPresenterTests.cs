using NUnit.Framework;
using ZooWorld.Core.FoodChain;
using ZooWorld.Tests.EditMode.Fakes;
using ZooWorld.UI.DeathCounter;

namespace ZooWorld.Tests.EditMode.UI
{
    public sealed class DeathCounterPresenterTests
    {
        private FakeFoodChainEvents _events;
        private FakeDeathCounterView _view;
        private DeathCounterPresenter _presenter;

        [SetUp]
        public void SetUp()
        {
            _events = new FakeFoodChainEvents();
            _view = new FakeDeathCounterView();
            _presenter = new DeathCounterPresenter(_events, _view);
        }

        [Test]
        public void Start_ShowsZeroes()
        {
            _presenter.Start();

            Assert.That(_view.Shown, Is.EqualTo(new DeathTally(0, 0)));
        }

        [Test]
        public void Meals_AreCountedByRoleOfEatenAnimal()
        {
            _presenter.Start();

            _events.Raise(new Meal(TestAnimals.Predator(), TestAnimals.Prey()));
            _events.Raise(new Meal(TestAnimals.Predator(), TestAnimals.Prey()));
            _events.Raise(new Meal(TestAnimals.Predator(), TestAnimals.Predator()));

            Assert.That(_view.Shown, Is.EqualTo(new DeathTally(2, 1)));
        }

        [Test]
        public void AfterDispose_IgnoresMeals()
        {
            _presenter.Start();
            _presenter.Dispose();

            _events.Raise(new Meal(TestAnimals.Predator(), TestAnimals.Prey()));

            Assert.That(_view.Shown, Is.EqualTo(new DeathTally(0, 0)));
        }
    }
}
