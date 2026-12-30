using System.Collections;
using System.Collections.Generic;
using Blast.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Blast.Game
{
    /// <summary>Top bar with goals and moves.</summary>
    public sealed class HudView : MonoBehaviour
    {
        [SerializeField] private GoalListView goals;
        [SerializeField] private Text movesText;
        [SerializeField] private Image flyingIconPrefab;
        [SerializeField] private float flyDuration = 0.5f;
        [Tooltip("Time between two icons that leave from the same obstacle.")]
        [SerializeField] private float flyInterval = 0.05f;

        private int _flyingCount;

        /// <summary>True while icons are on their way to the goals.</summary>
        public bool IsCollecting => _flyingCount > 0;

        public void Show(IReadOnlyDictionary<ItemKind, int> remainingGoals, int moves)
        {
            goals.Show(remainingGoals);
            movesText.text = moves.ToString();
        }

        public void SetMoves(int moves)
        {
            movesText.text = moves.ToString();
            StartCoroutine(Tween.Punch(movesText.transform, 0.25f, 0.2f));
        }

        /// <summary>
        /// Chalices are collected: they fly to the goal and are counted when they arrive. Other obstacles are
        /// destroyed on the board, so their counter changes at once.
        /// </summary>
        public void CollectGoal(ItemKind kind, int amount, Vector3 worldPosition)
        {
            if (kind != ItemKind.ChaliceBox)
            {
                goals.GetItem(kind).Collect(amount);
                return;
            }

            for (int i = 0; i < amount; i++)
            {
                StartCoroutine(FlyToGoal(kind, worldPosition, i * flyInterval));
            }
        }

        private IEnumerator FlyToGoal(ItemKind kind, Vector3 worldPosition, float delay)
        {
            _flyingCount++;
            yield return new WaitForSeconds(delay);

            GoalItemView goal = goals.GetItem(kind);
            Image icon = Instantiate(flyingIconPrefab, transform);
            icon.sprite = goals.GetSprite(kind);

            // The canvas is drawn by the same camera as the board, so world positions can be used directly.
            Vector3 to = goal.transform.position;
            Vector2 offset = Random.insideUnitCircle * 0.3f; // icons of the same box do not overlap
            var from = new Vector3(worldPosition.x + offset.x, worldPosition.y + offset.y, to.z);
            float side = from.x < to.x ? -1.5f : 1.5f;

            yield return Tween.Run(flyDuration, Ease.InOutQuad, t =>
            {
                Vector3 position = Vector3.Lerp(from, to, t);
                position.x += side * Ease.Arc(t);
                icon.transform.position = position;
                icon.transform.localScale = Vector3.one * (1f + 0.4f * Ease.Arc(t));
            });

            Destroy(icon.gameObject);
            goal.Collect(1);
            _flyingCount--;
        }
    }
}