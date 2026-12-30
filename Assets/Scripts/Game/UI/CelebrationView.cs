using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Blast.Game
{
    /// <summary>Win screen: dark background, "Perfect!", a star with particles, then tap to continue.</summary>
    public sealed class CelebrationView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup background;
        [SerializeField] private Transform title;
        [SerializeField] private Transform star;
        [SerializeField] private Text continueText;
        [SerializeField] private Button continueButton;
        [SerializeField] private BurstPlayer bursts;
        [SerializeField] private BurstSettings explosionBurst;
        [SerializeField] private BurstSettings sparkleBurst;

        public event Action Continued;

        private void Awake() => continueButton.onClick.AddListener(() => Continued?.Invoke());

        public void Show()
        {
            gameObject.SetActive(true);
            StartCoroutine(Play());
        }

        private IEnumerator Play()
        {
            title.localScale = Vector3.zero;
            star.localScale = Vector3.zero;
            continueText.enabled = false;
            continueButton.interactable = false;

            yield return Tween.Run(0.25f, Ease.Linear, t => background.alpha = t);

            StartCoroutine(Tween.Scale(title, 0f, 1f, 0.4f, Ease.OutBack));

            // The star spins in, and the particles start when it is almost at full size.
            StartCoroutine(Tween.Run(0.6f, Ease.OutBack, t =>
            {
                star.localScale = Vector3.one * t;
                star.localRotation = Quaternion.Euler(0f, 0f, 180f * (1f - t));
            }));
            yield return new WaitForSeconds(0.3f);
            bursts.Play(explosionBurst, star.position, 1f);
            yield return new WaitForSeconds(0.5f);

            continueText.enabled = true;
            continueButton.interactable = true;

            while (true)
            {
                bursts.Play(sparkleBurst, star.position, 1f);
                yield return Tween.Punch(star, 0.05f, 0.5f);
            }
        }
    }
}