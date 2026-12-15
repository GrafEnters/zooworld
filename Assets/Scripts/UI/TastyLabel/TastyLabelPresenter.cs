using System;
using VContainer.Unity;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.UI.TastyLabel
{
    public sealed class TastyLabelPresenter : IStartable, IDisposable
    {
        private readonly IFoodChainEvents _events;
        private readonly ITastyLabelBoard _board;

        public TastyLabelPresenter(IFoodChainEvents events, ITastyLabelBoard board)
        {
            _events = events;
            _board = board;
        }

        public void Start()
        {
            _events.AnimalEaten += OnAnimalEaten;
        }

        public void Dispose()
        {
            _events.AnimalEaten -= OnAnimalEaten;
        }

        private void OnAnimalEaten(Meal meal)
        {
            _board.ShowUnder(meal.Eater);
        }
    }
}
