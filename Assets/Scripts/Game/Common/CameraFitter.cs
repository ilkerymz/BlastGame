using UnityEngine;

namespace Blast.Game
{
    /// <summary>Keeps the 10.8 x 19.2 unit design area (9:16) visible on every screen.</summary>
    [RequireComponent(typeof(Camera))]
    public sealed class CameraFitter : MonoBehaviour
    {
        private const float DesignWidth = 10.8f;
        private const float DesignHeight = 19.2f;

        private Camera _camera;
        private float _fittedAspect;

        private void Awake()
        {
            _camera = GetComponent<Camera>();
            Fit();
        }

        private void Update()
        {
            // The game view can be resized while playing.
            if (!Mathf.Approximately(_fittedAspect, _camera.aspect))
            {
                Fit();
            }
        }

        private void Fit()
        {
            _fittedAspect = _camera.aspect;
            _camera.orthographicSize = Mathf.Max(DesignHeight, DesignWidth / _fittedAspect) / 2f;
        }
    }
}