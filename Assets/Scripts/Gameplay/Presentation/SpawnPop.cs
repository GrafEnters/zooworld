using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;
using ZooWorld.Tweening;

namespace ZooWorld.Gameplay.Presentation
{
    public sealed class SpawnPop : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _duration = 0.3f;
        [SerializeField] private AnimationCurve _scale = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private CancellationTokenSource _cancellation;

        private void OnEnable()
        {
            _cancellation = new CancellationTokenSource();
            Tween.PlayAsync(_duration, Render, _cancellation.Token).Forget();
        }

        private void OnDisable()
        {
            _cancellation.Cancel();
            _cancellation.Dispose();
        }

        private void Render(float progress)
        {
            transform.localScale = Vector3.one * _scale.Evaluate(progress);
        }
    }
}
