using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// Minimal coroutine based tweening. A tween is an IEnumerator, so tweens can be chained with
    /// "yield return" and run in parallel with <see cref="All"/>.
    /// </summary>
    public static class Tween
    {
        /// <summary>Calls <paramref name="apply"/> every frame with the eased progress. It always ends with exactly 1.</summary>
        public static IEnumerator Run(float duration, EaseFunction ease, Action<float> apply)
        {
            for (float time = 0f; time < duration; time += Time.deltaTime)
            {
                apply(ease(time / duration));
                yield return null;
            }

            apply(ease(1f));
        }

        public static IEnumerator Move(Transform target, Vector3 localTo, float duration, EaseFunction ease)
        {
            Vector3 from = target.localPosition;
            return Run(duration, ease, t => target.localPosition = Vector3.LerpUnclamped(from, localTo, t));
        }

        public static IEnumerator Scale(Transform target, float from, float to, float duration, EaseFunction ease)
        {
            return Run(duration, ease, t => target.localScale = Vector3.one * Mathf.LerpUnclamped(from, to, t));
        }

        public static IEnumerator Punch(Transform target, float strength, float duration)
        {
            return Run(duration, Ease.Arc, t => target.localScale = Vector3.one * (1f + strength * t));
        }

        /// <summary>Starts all animations on the host and finishes when the last one has finished.</summary>
        public static IEnumerator All(MonoBehaviour host, IEnumerable<IEnumerator> animations)
        {
            var running = new List<Coroutine>();

            foreach (IEnumerator animation in animations)
            {
                running.Add(host.StartCoroutine(animation));
            }

            foreach (Coroutine coroutine in running)
            {
                yield return coroutine;
            }
        }
    }
}