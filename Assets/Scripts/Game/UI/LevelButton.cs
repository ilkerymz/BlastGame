using System;
using System.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace Blast.Game
{
    public sealed class LevelButton : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private Text label;

        public event Action Clicked;

        private void Awake() => button.onClick.AddListener(() => Clicked?.Invoke());

        public void Show(int levelNumber, bool isFinished)
        {
            label.text = isFinished ? "Finished" : $"Level {levelNumber}";
            button.interactable = !isFinished;

            if (!isFinished)
            {
                StartCoroutine(Pulse());
            }
        }

        private IEnumerator Pulse()
        {
            while (true)
            {
                yield return Tween.Punch(transform, 0.04f, 1.2f);
                yield return new WaitForSeconds(0.4f);
            }
        }
    }
}