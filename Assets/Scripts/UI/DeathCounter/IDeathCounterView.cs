using ZooWorld.Core.FoodChain;

namespace ZooWorld.UI.DeathCounter
{
    public interface IDeathCounterView
    {
        void Show(DeathTally tally);
    }
}
