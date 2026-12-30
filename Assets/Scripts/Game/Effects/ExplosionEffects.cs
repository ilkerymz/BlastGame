using System;
using System.Collections;
using Blast.Core;
using UnityEngine;
using UnityEngine.Pool;

namespace Blast.Game
{
    /// <summary>
    /// Visuals of the explosions. Rockets move exactly one cell per tick, the same speed the core uses for the
    /// damage, so a part is over a cell at the moment the cell is hit.
    /// </summary>
    public sealed class ExplosionEffects : MonoBehaviour
    {
        [Header("Rocket")]
        [SerializeField] private SpriteRenderer rocketPartPrefab;
        [SerializeField] private Sprite leftPart;
        [SerializeField] private Sprite rightPart;
        [SerializeField] private Sprite topPart;
        [SerializeField] private Sprite bottomPart;
        [SerializeField] private BurstSettings trailBurst;
        [SerializeField] private BurstSettings sparkBurst;
        [Tooltip("Far enough to leave the screen from every cell.")]
        [SerializeField] private float rocketTravel = 14f;
        [SerializeField] private float trailSpacing = 0.3f;

        [Header("TNT")]
        [SerializeField] private SpriteRenderer shockwavePrefab;
        [SerializeField] private BurstSettings tntBurst;
        [SerializeField] private float shockwaveDuration = 0.32f;

        [Header("Shared")]
        [SerializeField] private BurstPlayer bursts;
        [SerializeField] private BoardView board;

        private ObjectPool<SpriteRenderer> _rocketParts;
        private Transform _shakeTarget;
        private Vector3 _restPosition;
        private Coroutine _shake;

        private void Awake()
        {
            _shakeTarget = board.transform;
            _restPosition = _shakeTarget.localPosition;
            _rocketParts = new ObjectPool<SpriteRenderer>(
                () => Instantiate(rocketPartPrefab, transform),
                part => part.gameObject.SetActive(true),
                part => part.gameObject.SetActive(false));
        }

        public void Play(ExplosionKind kind, GridPosition center, float tickDuration)
        {
            switch (kind)
            {
                case ExplosionKind.HorizontalRocket:
                    LaunchHorizontal(center, 0, tickDuration);
                    break;
                case ExplosionKind.VerticalRocket:
                    LaunchVertical(center, 0, tickDuration);
                    break;
                case ExplosionKind.RocketRocket:
                    LaunchCross(center, 0, tickDuration);
                    break;
                case ExplosionKind.TntRocket:
                    Shake(0.1f);
                    LaunchCross(center, 1, tickDuration);
                    break;
                case ExplosionKind.Tnt:
                    Detonate(center, 2.5f, 0.12f);
                    break;
                case ExplosionKind.TntTnt:
                    Detonate(center, 3.5f, 0.22f);
                    break;
                default:
                    throw new ArgumentOutOfRangeException(nameof(kind), kind, null);
            }
        }

        /// <summary>
        /// Launches the two parts of a horizontal rocket. In a TNT-Rocket combo the core around the center is
        /// hit first and the parts leave from its edges (see CrossExplosion), so they start at an offset.
        /// </summary>
        private void LaunchHorizontal(GridPosition center, int startOffset, float tickDuration)
        {
            LaunchPart(leftPart, center, Vector3.left, startOffset, tickDuration);
            LaunchPart(rightPart, center, Vector3.right, startOffset, tickDuration);
        }

        private void LaunchVertical(GridPosition center, int startOffset, float tickDuration)
        {
            LaunchPart(topPart, center, Vector3.up, startOffset, tickDuration);
            LaunchPart(bottomPart, center, Vector3.down, startOffset, tickDuration);
        }

        private void LaunchCross(GridPosition center, int halfWidth, float tickDuration)
        {
            for (int lane = -halfWidth; lane <= halfWidth; lane++)
            {
                LaunchHorizontal(center + new GridPosition(0, lane), halfWidth, tickDuration);
                LaunchVertical(center + new GridPosition(lane, 0), halfWidth, tickDuration);
            }
        }

        private void LaunchPart(Sprite sprite, GridPosition center, Vector3 direction, int startOffset, float tickDuration)
        {
            if (board.Contains(center))
            {
                StartCoroutine(FlyPart(sprite, board.GetLocalPosition(center), direction, startOffset, tickDuration));
            }
        }

        private IEnumerator FlyPart(Sprite sprite, Vector3 center, Vector3 direction, int startOffset, float tickDuration)
        {
            SpriteRenderer part = _rocketParts.Get();
            part.sprite = sprite;
            float cellSize = transform.lossyScale.x;
            float nextTrail = 0f;

            yield return Tween.Run(rocketTravel * tickDuration, Ease.Linear, t =>
            {
                float distance = startOffset + rocketTravel * t;
                part.transform.localPosition = center + direction * distance;

                for (; nextTrail <= distance; nextTrail += trailSpacing)
                {
                    Vector3 position = transform.TransformPoint(center + direction * nextTrail);
                    bursts.Play(trailBurst, position, cellSize);
                    bursts.Play(sparkBurst, position, cellSize);
                }
            });

            _rocketParts.Release(part);
        }

        private void Detonate(GridPosition cell, float radius, float shakeStrength)
        {
            Vector3 center = board.GetLocalPosition(cell);
            bursts.Play(tntBurst, transform.TransformPoint(center), transform.lossyScale.x * radius / 2.5f);
            StartCoroutine(PlayShockwave(center, radius));
            Shake(shakeStrength);
        }

        private IEnumerator PlayShockwave(Vector3 center, float radius)
        {
            SpriteRenderer wave = Instantiate(shockwavePrefab, transform);
            wave.transform.localPosition = center;

            float fullScale = radius * 2f / (wave.sprite.bounds.size.x * 0.75f);

            yield return Tween.Run(shockwaveDuration, Ease.OutQuad, t =>
            {
                wave.transform.localScale = Vector3.one * Mathf.Lerp(0.2f, fullScale, t);
                wave.color = new Color(1f, 0.9f, 0.6f, 1f - t * t);
            });

            Destroy(wave.gameObject);
        }

        private void Shake(float strength)
        {
            if (_shake != null)
            {
                StopCoroutine(_shake);
            }

            _shake = StartCoroutine(Tween.Run(0.3f, Ease.Linear, t =>
            {
                Vector2 offset = UnityEngine.Random.insideUnitCircle * (strength * (1f - t));
                _shakeTarget.localPosition = _restPosition + (Vector3)offset;
            }));
        }
    }
}