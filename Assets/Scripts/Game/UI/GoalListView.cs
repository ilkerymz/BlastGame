using System;
using System.Collections.Generic;
using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>One icon per goal type. Used by the top bar and by the fail popup.</summary>
    public sealed class GoalListView : MonoBehaviour
    {
        [Serializable]
        private sealed class GoalIcon
        {
            public ItemKind kind;
            public Sprite sprite;
        }

        [SerializeField] private GoalItemView itemPrefab;
        [Tooltip("Also defines the order of the goals.")]
        [SerializeField] private GoalIcon[] icons;
        [SerializeField] private float spacing = 100f;

        private readonly Dictionary<ItemKind, GoalItemView> _items = new Dictionary<ItemKind, GoalItemView>();

        public void Show(IReadOnlyDictionary<ItemKind, int> goals)
        {
            foreach (GoalIcon icon in icons)
            {
                if (goals.TryGetValue(icon.kind, out int remaining))
                {
                    GoalItemView item = Instantiate(itemPrefab, transform);
                    item.Show(icon.sprite, remaining);
                    _items.Add(icon.kind, item);
                }
            }

            Arrange();
        }

        public GoalItemView GetItem(ItemKind kind) => _items[kind];
        public Sprite GetSprite(ItemKind kind) => Array.Find(icons, icon => icon.kind == kind).sprite;

        /// <summary>One goal is centered; more goals are placed in rows of two, and every row is centered.</summary>
        private void Arrange()
        {
            const int perRow = 2;
            int index = 0;
            int rows = (_items.Count + perRow - 1) / perRow;

            foreach (GoalItemView item in _items.Values)
            {
                int row = index / perRow;
                int itemsInRow = Mathf.Min(perRow, _items.Count - row * perRow);
                float x = (index % perRow - (itemsInRow - 1) / 2f) * spacing;
                float y = ((rows - 1) / 2f - row) * spacing;

                ((RectTransform)item.transform).anchoredPosition = new Vector2(x, y);

                // The prefab has the size for a single goal.
                ((RectTransform)item.transform).sizeDelta *= _items.Count == 1 ? 1f : 0.75f;
                index++;
            }
        }
    }
}