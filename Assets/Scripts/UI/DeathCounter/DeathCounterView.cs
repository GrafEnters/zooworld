using TMPro;
using UnityEngine;
using ZooWorld.Core.FoodChain;

namespace ZooWorld.UI.DeathCounter
{
    public sealed class DeathCounterView : MonoBehaviour, IDeathCounterView
    {
        [SerializeField] private TMP_Text _preyCount;
        [SerializeField] private TMP_Text _predatorCount;

        public void Show(DeathTally tally)
        {
            _preyCount.text = tally.Prey.ToString();
            _predatorCount.text = tally.Predators.ToString();
        }
    }
}
