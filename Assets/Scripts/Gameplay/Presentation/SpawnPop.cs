using DG.Tweening;
using UnityEngine;

namespace ZooWorld.Gameplay.Presentation
{
    public sealed class SpawnPop : MonoBehaviour
    {
        [SerializeField, Min(0.01f)] private float _duration = 0.3f;
        [SerializeField] private AnimationCurve _scale = AnimationCurve.EaseInOut(0f, 0f, 1f, 1f);

        private Tween _pop;

        private void OnEnable()
        {
            transform.localScale = Vector3.zero;
            _pop = transform.DOScale(Vector3.one, _duration).SetEase(_scale);
        }

        private void OnDisable()
        {
            _pop.Kill();
        }
    }
}
