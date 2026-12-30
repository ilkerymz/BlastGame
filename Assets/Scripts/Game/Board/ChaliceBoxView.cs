using Blast.Core;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>The body shows the empty shelves; the chalices and the doors are drawn over it.</summary>
    public sealed class ChaliceBoxView : ItemView
    {
        private static readonly float[] Columns = { 0f, -0.27f, 0.27f, -0.54f, 0.54f };
        private const float UpperShelf = 0.39f;
        private const float LowerShelf = -0.47f;

        [SerializeField] private SpriteRenderer doors;
        [SerializeField] private SpriteRenderer chalicePrefab;
        [SerializeField] private BurstSettings doorBurst;

        private readonly SpriteRenderer[] _chalices = new SpriteRenderer[ChaliceBox.ChaliceCount];

        private void Awake()
        {
            for (int i = 0; i < _chalices.Length; i++)
            {
                _chalices[i] = Instantiate(chalicePrefab, transform);
                _chalices[i].transform.localPosition = new Vector3(Columns[i / 2], i % 2 == 0 ? UpperShelf : LowerShelf, 0f);
            }
        }

        public override void SetSortingOrder(int order)
        {
            base.SetSortingOrder(order);
            doors.sortingOrder = order + 4;

            for (int i = 0; i < _chalices.Length; i++)
            {
                _chalices[i].sortingOrder = order + (i < 2 ? 3 : i < 6 ? 2 : 1);
            }
        }

        public override void PlayHit(ItemHit hit, BurstPlayer bursts)
        {
            base.PlayHit(hit, bursts);

            if (doors.enabled)
            {
                doors.enabled = false;
                PlayBurst(bursts, doorBurst);
            }

            ShowChalices(ChaliceBox.ChalicesFor(hit.RemainingHealth));

            if (!hit.IsDestroyed)
            {
                StartCoroutine(Tween.Punch(transform, 0.05f, 0.15f));
            }
        }

        protected override void OnBind(BoardItem item)
        {
            doors.enabled = true;
            ShowChalices(_chalices.Length);
        }

        private void ShowChalices(int count)
        {
            for (int i = 0; i < _chalices.Length; i++)
            {
                _chalices[i].enabled = i < count;
            }
        }
    }
}