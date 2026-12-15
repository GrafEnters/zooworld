using System.Threading;
using Cysharp.Threading.Tasks;
using TMPro;
using UnityEngine;
using ZooWorld.Core.Animals;
using ZooWorld.Tweening;

namespace ZooWorld.UI.TastyLabel
{
    public sealed class TastyLabelView : MonoBehaviour
    {
        [SerializeField] private TMP_Text _text;
        [SerializeField, Min(0.01f)] private float _duration = 1f;
        [SerializeField] private AnimationCurve _scale = AnimationCurve.Linear(0f, 1f, 1f, 1f);
        [SerializeField] private AnimationCurve _opacity = AnimationCurve.Linear(0f, 1f, 1f, 0f);

        public UniTask PlayAsync(IAnimal eater, Camera worldCamera, CancellationToken cancellation)
        {
            return Tween.PlayAsync(_duration, progress => Render(progress, eater.Position, worldCamera), cancellation);
        }

        private void Render(float progress, Vector3 eaterPosition, Camera worldCamera)
        {
            transform.position = worldCamera.WorldToScreenPoint(eaterPosition);
            _text.transform.localScale = Vector3.one * _scale.Evaluate(progress);
            _text.alpha = _opacity.Evaluate(progress);
        }
    }
}
