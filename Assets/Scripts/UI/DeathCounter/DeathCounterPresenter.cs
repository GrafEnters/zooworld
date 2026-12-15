using System;
using VContainer.Unity;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.UI.DeathCounter
{
    public sealed class DeathCounterPresenter : IStartable, IDisposable
    {
        private readonly IFoodChainEvents _events;
        private readonly IDeathCounterView _view;
        private DeathTally _tally;

        public DeathCounterPresenter(IFoodChainEvents events, IDeathCounterView view)
        {
            _events = events;
            _view = view;
        }

        public void Start()
        {
            _events.AnimalEaten += OnAnimalEaten;
            _view.Show(_tally);
        }

        public void Dispose()
        {
            _events.AnimalEaten -= OnAnimalEaten;
        }

        private void OnAnimalEaten(Meal meal)
        {
            _tally = _tally.Add(meal.Eaten.Role);
            _view.Show(_tally);
        }
    }
}
