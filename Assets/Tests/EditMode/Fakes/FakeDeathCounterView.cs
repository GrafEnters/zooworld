using ZooWorld.Core.FoodChain;
using ZooWorld.UI.DeathCounter;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakeDeathCounterView : IDeathCounterView
    {
        public DeathTally? Shown { get; private set; }

        public void Show(DeathTally tally)
        {
            Shown = tally;
        }
    }
}
