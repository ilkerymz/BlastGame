using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    public sealed class VaseView : ItemView
    {
        [SerializeField] private Sprite intact;
        [SerializeField] private Sprite broken;
        [SerializeField] private BurstSettings crackBurst;

        public override void PlayHit(ItemHit hit, BurstPlayer bursts)
        {
            base.PlayHit(hit, bursts);

            if (!hit.IsDestroyed)
            {
                Body.sprite = broken;
                PlayBurst(bursts, crackBurst);
                StartCoroutine(Tween.Punch(transform, 0.15f, 0.18f));
            }
        }

        protected override void OnBind(BoardItem item) => Body.sprite = intact;
    }
}