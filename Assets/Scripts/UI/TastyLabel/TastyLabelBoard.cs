using Cysharp.Threading.Tasks;
using UnityEngine;
using UnityEngine.Pool;
using ZooWorld.Core.Animals;

namespace ZooWorld.UI.TastyLabel
{
    public sealed class TastyLabelBoard : MonoBehaviour, ITastyLabelBoard
    {
        [SerializeField] private Camera _worldCamera;
        [SerializeField] private TastyLabelView _labelPrefab;

        private ObjectPool<TastyLabelView> _labels;

        private void Awake()
        {
            _labels = new ObjectPool<TastyLabelView>(
                () => Instantiate(_labelPrefab, transform),
                label => label.gameObject.SetActive(true),
                label => label.gameObject.SetActive(false));
        }

        public void ShowUnder(IAnimal eater)
        {
            ShowAsync(eater).Forget();
        }

        private async UniTaskVoid ShowAsync(IAnimal eater)
        {
            var label = _labels.Get();
            await label.PlayAsync(eater, _worldCamera, destroyCancellationToken);
            _labels.Release(label);
        }
    }
}
