using System;
using System.Collections.Generic;
using Blast.Core;
using UnityEngine;
using UnityEngine.UI;

namespace Blast.Game
{
    public sealed class FailPopup : MonoBehaviour
    {
        [SerializeField] private CanvasGroup group;
        [SerializeField] private Transform window;
        [SerializeField] private Text levelText;
        [SerializeField] private GoalListView remainingGoals;
        [SerializeField] private Button closeButton;
        [SerializeField] private Button tryAgainButton;

        public event Action CloseClicked;
        public event Action TryAgainClicked;

        private void Awake()
        {
            closeButton.onClick.AddListener(() => CloseClicked?.Invoke());
            tryAgainButton.onClick.AddListener(() => TryAgainClicked?.Invoke());
        }

        public void Show(int levelNumber, IReadOnlyDictionary<ItemKind, int> goals)
        {
            // The object starts inactive; Awake runs here.
            gameObject.SetActive(true);
            levelText.text = $"Level {levelNumber}";
            remainingGoals.Show(goals);

            StartCoroutine(Tween.Run(0.2f, Ease.Linear, t => group.alpha = t));
            StartCoroutine(Tween.Scale(window, 0.6f, 1f, 0.35f, Ease.OutBack));
        }
    }
}