using NUnit.Framework;
using ZooWorld.Core.FoodChain;
using ZooWorld.Tests.EditMode.Fakes;
using ZooWorld.UI.TastyLabel;

namespace ZooWorld.Tests.EditMode.UI
{
    public sealed class TastyLabelPresenterTests
    {
        [Test]
        public void Meal_ShowsLabelUnderEater()
        {
            var events = new FakeFoodChainEvents();
            var board = new FakeTastyLabelBoard();
            var predator = TestAnimals.Predator();
            new TastyLabelPresenter(events, board).Start();

            events.Raise(new Meal(predator, TestAnimals.Prey()));

            Assert.That(board.Eaters, Is.EqualTo(new[] { predator }));
        }

        [Test]
        public void AfterDispose_IgnoresMeals()
        {
            var events = new FakeFoodChainEvents();
            var board = new FakeTastyLabelBoard();
            var presenter = new TastyLabelPresenter(events, board);
            presenter.Start();
            presenter.Dispose();

            events.Raise(new Meal(TestAnimals.Predator(), TestAnimals.Prey()));

            Assert.That(board.Eaters, Is.Empty);
        }
    }
}
