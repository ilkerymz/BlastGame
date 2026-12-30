using UnityEngine;

namespace Blast.Game
{
    /// <summary>All timing values of the board in one asset, so the feel can be tuned while playing.</summary>
    [CreateAssetMenu(menuName = "Blast/Animation Settings")]
    public sealed class AnimationSettings : ScriptableObject
    {
        [Header("Fall (cells and seconds)")]
        [SerializeField] private float gravity = 42f;
        [SerializeField] private float maxFallSpeed = 15f;
        [SerializeField] private float bounceHeight = 0.08f;
        [SerializeField] private float bounceDuration = 0.14f;

        [Header("Explosions")]
        [Tooltip("Seconds per simulation tick. A rocket needs one tick per cell.")]
        [SerializeField] private float tickDuration = 0.045f;
        [SerializeField] private float anticipationDuration = 0.14f;

        public float TickDuration => tickDuration;
        public float AnticipationDuration => anticipationDuration;

        [Header("Cubes to special item")]
        [SerializeField] private float mergeDuration = 0.24f;
        [SerializeField] private float popDuration = 0.18f;
        [SerializeField] private float pauseBeforeFall = 0.06f;

        [Header("Shuffle")]
        [SerializeField] private float shuffleDuration = 0.45f;

        public float ShuffleDuration => shuffleDuration;

        public float MergeDuration => mergeDuration;
        public float PopDuration => popDuration;
        public float PauseBeforeFall => pauseBeforeFall;

        public float Gravity => gravity;
        public float MaxFallSpeed => maxFallSpeed;
        public float BounceHeight => bounceHeight;
        public float BounceDuration => bounceDuration;
    }
}