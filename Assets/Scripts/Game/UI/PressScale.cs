using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Blast.Game
{
    /// <summary>Makes a button shrink while it is pressed.</summary>
    [RequireComponent(typeof(Button))]
    public sealed class PressScale : MonoBehaviour, IPointerDownHandler, IPointerUpHandler
    {
        [SerializeField] private float pressedScale = 0.92f;

        private Button _button;

        private void Awake() => _button = GetComponent<Button>();

        public void OnPointerDown(PointerEventData eventData)
        {
            // The button of the main menu is disabled when all levels are finished.
            if (_button.interactable)
            {
                transform.localScale = Vector3.one * pressedScale;
            }
        }

        public void OnPointerUp(PointerEventData eventData) => transform.localScale = Vector3.one;
    }
}