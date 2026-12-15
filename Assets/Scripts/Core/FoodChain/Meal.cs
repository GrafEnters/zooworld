using ZooWorld.Core.Animals;

namespace ZooWorld.Core.FoodChain
{
    public readonly struct Meal
    {
        public IAnimal Eater { get; }
        public IAnimal Eaten { get; }

        public Meal(IAnimal eater, IAnimal eaten)
        {
            Eater = eater;
            Eaten = eaten;
        }
    }
}
