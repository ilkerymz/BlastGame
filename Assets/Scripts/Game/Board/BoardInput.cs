using System;
using Blast.Core;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Blast.Game
{
    /// <summary>
    /// Invisible full screen graphic behind the UI. Using the event system instead of polling the mouse means
    /// that buttons and popups block the board automatically, and touch works without extra code.
    /// </summary>
    public sealed class BoardInput : MonoBehaviour, IPointerDownHandler
    {
        [SerializeField] private Camera worldCamera;
        [SerializeField] private BoardView board;

        public event Action<GridPosition> CellTapped;

        public void OnPointerDown(PointerEventData eventData)
        {
            Vector3 worldPosition = worldCamera.ScreenToWorldPoint(eventData.position);

            if (board.TryGetCell(worldPosition, out GridPosition cell))
            {
                CellTapped?.Invoke(cell);
            }
        }
    }
}