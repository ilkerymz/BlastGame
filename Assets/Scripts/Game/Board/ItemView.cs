using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// Shows one board item. Views never read the health of their item: the core is already ahead of the
    /// animation, so everything that changes comes from the <see cref="ItemHit"/> snapshot.
    /// </summary>
    public abstract class ItemView : MonoBehaviour
    {
        [SerializeField] private SpriteRenderer body;
        [SerializeField] private BurstSettings destroyBurst;

        public BoardItem Item { get; private set; }

        protected SpriteRenderer Body => body;

        public void Bind(BoardItem item)
        {
            Item = item;
            transform.localScale = Vector3.one;
            transform.localRotation = Quaternion.identity;
            OnBind(item);
        }

        public virtual void SetSortingOrder(int order) => body.sortingOrder = order;

        public virtual void PlayHit(ItemHit hit, BurstPlayer bursts)
        {
            if (hit.IsDestroyed)
            {
                PlayDestroy(bursts);
            }
        }

        public virtual void PlayDestroy(BurstPlayer bursts) => PlayBurst(bursts, destroyBurst);

        protected abstract void OnBind(BoardItem item);

        protected void PlayBurst(BurstPlayer bursts, BurstSettings settings)
        {
            if (settings != null)
            {
                bursts.Play(settings, transform.position, transform.lossyScale.x);
            }
        }
    }
}