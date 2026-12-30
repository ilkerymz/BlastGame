using UnityEngine;
using UnityEngine.UI;

namespace Blast.Game
{
    /// <summary>Icon of one goal with the remaining count, or a check mark when it is done.</summary>
    public sealed class GoalItemView : MonoBehaviour
    {
        [SerializeField] private Image icon;
        [SerializeField] private Text countText;
        [SerializeField] private Image checkMark;

        private int _remaining;

        public void Show(Sprite sprite, int remaining)
        {
            icon.sprite = sprite;
            SetRemaining(remaining);
        }

        public void Collect(int amount)
        {
            SetRemaining(_remaining - amount);
            StopAllCoroutines();
            StartCoroutine(Tween.Punch(transform, 0.25f, 0.2f));
        }

        private void SetRemaining(int remaining)
        {
            _remaining = remaining;
            countText.text = remaining.ToString();
            countText.enabled = remaining > 0;
            checkMark.enabled = remaining <= 0;
        }
    }
}