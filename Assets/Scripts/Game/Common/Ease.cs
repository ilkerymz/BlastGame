using UnityEngine;

namespace Blast.Game
{
    public delegate float EaseFunction(float t);

    /// <summary>Easing curves: map linear progress (0..1) to animated progress.</summary>
    public static class Ease
    {
        private const float Overshoot = 1.70158f;

        public static float Linear(float t) => t;
        public static float InQuad(float t) => t * t;
        public static float OutQuad(float t) => 1f - (1f - t) * (1f - t);
        public static float InOutQuad(float t) => t < 0.5f ? 2f * t * t : 1f - 2f * (1f - t) * (1f - t);

        /// <summary>Goes slightly back before it starts.</summary>
        public static float InBack(float t) => t * t * ((Overshoot + 1f) * t - Overshoot);

        /// <summary>Goes slightly over the target before it settles.</summary>
        public static float OutBack(float t)
        {
            t -= 1f;
            return 1f + t * t * ((Overshoot + 1f) * t + Overshoot);
        }

        /// <summary>0 -> 1 -> 0, for punches and bounces.</summary>
        public static float Arc(float t) => Mathf.Sin(t * Mathf.PI);
    }
}