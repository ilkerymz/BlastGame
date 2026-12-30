using System;
using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    public sealed class CubeView : ItemView
    {
        [Serializable]
        private sealed class ColorVisual
        {
            public CubeColor color;
            public Sprite normal;
            public Sprite rocketHint;
            public Sprite tntHint;
            public BurstSettings burst;
        }

        [SerializeField] private ColorVisual[] visuals;

        private ColorVisual _visual;

        public void ShowHint(GroupReward reward)
        {
            switch (reward)
            {
                case GroupReward.Rocket:
                    Body.sprite = _visual.rocketHint;
                    break;
                case GroupReward.Tnt:
                    Body.sprite = _visual.tntHint;
                    break;
                default:
                    Body.sprite = _visual.normal;
                    break;
            }
        }

        public override void PlayDestroy(BurstPlayer bursts) => PlayBurst(bursts, _visual.burst);

        protected override void OnBind(BoardItem item)
        {
            CubeColor color = ((Cube)item).Color;
            _visual = Array.Find(visuals, visual => visual.color == color);
            ShowHint(GroupReward.None);
        }
    }
}