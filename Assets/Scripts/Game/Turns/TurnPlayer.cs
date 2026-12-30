using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// Replays the steps of a turn on the screen. It makes no game decision: everything it needs is in the
    /// steps, and when it is done the views match the board of the core.
    /// </summary>
    public sealed class TurnPlayer : MonoBehaviour
    {
        // Merging views fly over all rows of the board.
        private const int FlyingRow = 20;
        [SerializeField] private BoardView board;
        [SerializeField] private AnimationSettings settings;
        [SerializeField] private BurstPlayer bursts;
        [SerializeField] private ExplosionEffects explosions;

        /// <summary>Raised at the moment the player sees an obstacle being hit: type and amount.</summary>
        public event Action<ItemKind, int, Vector3> GoalCollected;

        public IEnumerator Play(IReadOnlyList<ITurnStep> steps)
        {
            foreach (ITurnStep step in steps)
            {
                yield return Play(step);
            }
        }

        private IEnumerator Play(ITurnStep step)
        {
            switch (step)
            {
                case CubeBlastStep blast:
                    return PlayBlast(blast);
                case ExplosionStep explosion:
                    return PlayExplosion(explosion);
                case FallStep fall:
                    return PlayFall(fall);
                case ShuffleStep shuffle:
                    return PlayShuffle(shuffle);
                default:
                    throw new ArgumentException($"No animation for {step.GetType().Name}.");
            }
        }

        private IEnumerator PlayBlast(CubeBlastStep step)
        {
            foreach (ItemHit hit in step.Hits)
            {
                PlayHit(hit);
            }

            if (step.CreatedItem == null)
            {
                foreach (Cube cube in step.Cubes)
                {
                    board.GetView(cube).PlayDestroy(bursts);
                    board.RemoveView(cube);
                }
            }
            else
            {
                yield return MergeInto(step.TappedCell, step.Cubes);

                ItemView created = board.CreateView(step.CreatedItem, step.TappedCell);
                yield return Tween.Scale(created.transform, 0.4f, 1f, settings.PopDuration, Ease.OutBack);
            }

            yield return new WaitForSeconds(settings.PauseBeforeFall);
        }

        private IEnumerator PlayExplosion(ExplosionStep step)
        {
            if (step.MergedItems.Count > 1)
            {
                yield return MergeInto(step.Center, step.MergedItems);
            }
            else
            {
                BoardItem item = step.MergedItems[0];
                Transform target = board.GetView(item).transform;
                yield return Tween.Scale(target, 1f, 1.25f, settings.AnticipationDuration, Ease.OutQuad);
                board.RemoveView(item);
            }

            yield return PlayTimeline(step);
            yield return new WaitForSeconds(settings.PauseBeforeFall);
        }

        /// <summary>Plays the explosions and hits when their tick is reached.</summary>
        private IEnumerator PlayTimeline(ExplosionStep step)
        {
            List<ExplosionStart> starts = step.Explosions.OrderBy(start => start.Tick).ToList();
            int nextStart = 0;
            int nextHit = 0;

            for (float time = 0f; ; time += Time.deltaTime)
            {
                float tick = time / settings.TickDuration;

                for (; nextStart < starts.Count && starts[nextStart].Tick <= tick; nextStart++)
                {
                    PlayExplosionStart(starts[nextStart]);
                }

                for (; nextHit < step.Hits.Count && step.Hits[nextHit].Tick <= tick; nextHit++)
                {
                    PlayHit(step.Hits[nextHit]);
                }

                if (nextStart == starts.Count && nextHit == step.Hits.Count)
                {
                    yield break;
                }

                yield return null;
            }
        }

        private void PlayExplosionStart(ExplosionStart start)
        {
            if (start.TriggeredItem != null)
            {
                board.RemoveView(start.TriggeredItem);
            }

            explosions.Play(start.Kind, start.Center, settings.TickDuration);
        }

        private IEnumerator MergeInto(GridPosition cell, IReadOnlyList<BoardItem> items)
        {
            Vector3 target = board.GetLocalPosition(cell);

            yield return Tween.All(this, items.Select(item =>
            {
                ItemView view = board.GetView(item);
                board.SetRow(view, FlyingRow);
                return Tween.Move(view.transform, target, settings.MergeDuration, Ease.InBack);
            }));

            foreach (BoardItem item in items)
            {
                board.RemoveView(item);
            }
        }

        private void PlayHit(ItemHit hit)
        {
            ItemView view = board.GetView(hit.Item);
            view.PlayHit(hit, bursts);

            if (hit.CollectedGoal > 0)
            {
                GoalCollected?.Invoke(hit.Item.Kind, hit.CollectedGoal, view.transform.position);
            }

            if (hit.IsDestroyed)
            {
                board.RemoveView(hit.Item);
            }
        }

        private IEnumerator PlayFall(FallStep step)
        {
            var curve = new FallCurve(settings.Gravity, settings.MaxFallSpeed);
            var falls = new List<Fall>(step.Moves.Count);
            float duration = 0f;

            foreach (ItemMove move in step.Moves)
            {
                ItemView view = move.IsSpawned ? board.CreateView(move.Item, move.From) : board.GetView(move.Item);
                board.SetRow(view, move.To.Y);

                int distance = move.From.Y - move.To.Y;
                float landingTime = curve.GetDuration(distance);
                falls.Add(new Fall(view.transform, board.GetLocalPosition(move.Item, move.To), distance, landingTime));
                duration = Mathf.Max(duration, landingTime);
            }

            // One loop moves everything. All items of a column follow the same curve, so they keep their
            // distance and can never overlap: the lower one simply stops earlier.
            for (float time = 0f; time < duration + settings.BounceDuration; time += Time.deltaTime)
            {
                foreach (Fall fall in falls)
                {
                    fall.Apply(time, curve, settings);
                }

                yield return null;
            }

            foreach (Fall fall in falls)
            {
                fall.Finish();
            }
        }

        /// <summary>All cubes slide to their new cells at the same time.</summary>
        private IEnumerator PlayShuffle(ShuffleStep step)
        {
            yield return Tween.All(this, step.Moves.Select(move =>
            {
                ItemView view = board.GetView(move.Item);
                board.SetRow(view, move.To.Y);
                Vector3 target = board.GetLocalPosition(move.Item, move.To);
                return Tween.Move(view.transform, target, settings.ShuffleDuration, Ease.InOutQuad);
            }));
        }
        private readonly struct Fall
        {
            private readonly Transform _transform;
            private readonly Vector3 _target;
            private readonly float _distance;
            private readonly float _landingTime;

            public Fall(Transform transform, Vector3 target, float distance, float landingTime)
            {
                _transform = transform;
                _target = target;
                _distance = distance;
                _landingTime = landingTime;
            }

            public void Apply(float time, FallCurve curve, AnimationSettings settings)
            {
                float height;

                if (time < _landingTime)
                {
                    height = _distance - curve.GetDistance(time);
                }
                else
                {
                    // A small hop after the landing: 0 -> 1 -> 0.
                    float bounce = Mathf.Clamp01((time - _landingTime) / settings.BounceDuration);
                    height = settings.BounceHeight * Mathf.Sin(bounce * Mathf.PI);
                }

                _transform.localPosition = _target + Vector3.up * height;
            }

            public void Finish() => _transform.localPosition = _target;
        }
    }
}