using System.Collections.Generic;
using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// The visible board: keeps one view per item and converts between cells and positions.
    /// One cell is one local unit; the whole object is scaled so that every grid size fits the screen.
    /// </summary>
    public sealed class BoardView : MonoBehaviour
    {
        private const int OrdersPerRow = 5;

        private const float TopOverhang = 0.14f;
        private const float FramePadding = 0.07f;

        [SerializeField] private ItemViewPool pool;
        [SerializeField] private SpriteRenderer frame;
        [SerializeField] private Transform mask;
        [SerializeField] private Vector2 maxSize = new Vector2(9.7f, 10.6f);
        [SerializeField] private float maxCellSize = 1.1f;

        private readonly Dictionary<BoardItem, ItemView> _views = new Dictionary<BoardItem, ItemView>();
        private Board _board;

        public void Build(Board board)
        {
            _board = board;

            float cellSize = Mathf.Min(maxCellSize, maxSize.x / board.Width, maxSize.y / board.Height);
            transform.localScale = new Vector3(cellSize, cellSize, 1f);

            var innerSize = new Vector2(board.Width, board.Height + TopOverhang);
            var center = new Vector3(0f, TopOverhang / 2f, 0f);
            frame.size = innerSize + Vector2.one * (FramePadding * 2f);
            frame.transform.localPosition = center;
            mask.localScale = new Vector3(innerSize.x, innerSize.y, 1f);
            mask.localPosition = center;

            foreach (BoardItem item in board.Items)
            {
                CreateView(item, item.Origin);
            }
        }

        public bool Contains(GridPosition cell) => _board.Contains(cell);
        public ItemView GetView(BoardItem item) => _views[item];

        public ItemView CreateView(BoardItem item, GridPosition position)
        {
            ItemView view = pool.Get(item);
            _views.Add(item, view);
            view.transform.localPosition = GetLocalPosition(item, position);
            SetRow(view, position.Y);
            return view;
        }

        public void SetRow(ItemView view, int row) => view.SetSortingOrder(row * OrdersPerRow);

        public void RemoveView(BoardItem item)
        {
            pool.Release(_views[item]);
            _views.Remove(item);
        }

        public bool TryGetCell(Vector3 worldPosition, out GridPosition cell)
        {
            Vector3 local = transform.InverseTransformPoint(worldPosition);
            cell = new GridPosition(
                Mathf.FloorToInt(local.x + _board.Width / 2f),
                Mathf.FloorToInt(local.y + _board.Height / 2f));

            return _board.Contains(cell);
        }

        public Vector3 GetLocalPosition(BoardItem item, GridPosition position)
        {
            return GetLocalPosition(position) + new Vector3((item.Width - 1) / 2f, (item.Height - 1) / 2f, 0f);
        }

        public void ShowHints(Dictionary<Cube, GroupReward> hints)
        {
            foreach (KeyValuePair<Cube, GroupReward> hint in hints)
            {
                ((CubeView)_views[hint.Key]).ShowHint(hint.Value);
            }
        }

        public Vector3 GetLocalPosition(GridPosition position)
        {
            return new Vector3(position.X - (_board.Width - 1) / 2f, position.Y - (_board.Height - 1) / 2f, 0f);
        }
    }
}