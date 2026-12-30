using UnityEngine;

namespace Blast.Game
{
    /// <summary>Describes a particle burst. Distances are in cells, times in seconds.</summary>
    [CreateAssetMenu(menuName = "Blast/Burst Settings")]
    public sealed class BurstSettings : ScriptableObject
    {
        [Tooltip("Particles use these in turn, so every piece appears if the count is high enough.")]
        [SerializeField] private Sprite[] sprites;
        [Tooltip("Optional. Empty means the default sprite material.")]
        [SerializeField] private Material material;
        [SerializeField] private Color color = Color.white;
        [SerializeField] private int count = 6;
        [SerializeField] private float spawnRadius = 0.25f;
        [SerializeField] private Vector2 speed = new Vector2(2f, 5f);
        [Tooltip("Added to the start velocity, so pieces jump before they drop.")]
        [SerializeField] private float upwardSpeed = 2f;
        [SerializeField] private float gravity = 18f;
        [SerializeField] private Vector2 lifetime = new Vector2(0.4f, 0.7f);
        [SerializeField] private Vector2 startSize = new Vector2(0.35f, 0.6f);
        [Tooltip("Size at the end of the life, relative to the start size.")]
        [SerializeField] private float endSize = 0.3f;
        [Tooltip("Degrees per second.")]
        [SerializeField] private float maxSpin = 360f;
        [SerializeField] private int sortingOrder = 200;

        public Sprite[] Sprites => sprites;
        public Material Material => material;
        public Color Color => color;
        public int Count => count;
        public float SpawnRadius => spawnRadius;
        public Vector2 Speed => speed;
        public float UpwardSpeed => upwardSpeed;
        public float Gravity => gravity;
        public Vector2 Lifetime => lifetime;
        public Vector2 StartSize => startSize;
        public float EndSize => endSize;
        public float MaxSpin => maxSpin;
        public int SortingOrder => sortingOrder;
    }
}