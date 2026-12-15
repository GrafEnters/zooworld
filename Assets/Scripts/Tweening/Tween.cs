using System;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace ZooWorld.Tweening
{
    public static class Tween
    {
        public static async UniTask PlayAsync(float duration, Action<float> onProgress, CancellationToken cancellation)
        {
            for (var elapsed = 0f; elapsed < duration; elapsed += Time.deltaTime)
            {
                onProgress(elapsed / duration);
                await UniTask.Yield(PlayerLoopTiming.Update, cancellation);
            }

            onProgress(1f);
        }
    }
}
