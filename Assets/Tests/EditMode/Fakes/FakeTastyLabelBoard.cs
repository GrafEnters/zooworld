using System.Collections.Generic;
using ZooWorld.Core.Animals;
using ZooWorld.UI.TastyLabel;

namespace ZooWorld.Tests.EditMode.Fakes
{
    public sealed class FakeTastyLabelBoard : ITastyLabelBoard
    {
        public List<IAnimal> Eaters { get; } = new();

        public void ShowUnder(IAnimal eater)
        {
            Eaters.Add(eater);
        }
    }
}
