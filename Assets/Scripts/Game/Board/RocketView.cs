using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    public sealed class RocketView : ItemView
    {
        [SerializeField] private Sprite horizontal;
        [SerializeField] private Sprite vertical;

        protected override void OnBind(BoardItem item)
        {
            Body.sprite = ((Rocket)item).Orientation == RocketOrientation.Horizontal ? horizontal : vertical;
        }
    }
}