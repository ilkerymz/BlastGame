using System;
using UnityEngine;

namespace Blast.Game
{
    /// <summary>
    /// Free fall with a speed limit, as a pure function of time. Because the position is computed from the
    /// elapsed time instead of being accumulated, the fall looks the same at 30 and at 120 FPS.
    /// </summary>
    public readonly struct FallCurve
    {
        private readonly float _gravity;
        private readonly float _maxSpeed;
        private readonly float _accelerationTime;
        private readonly float _accelerationDistance;

        public FallCurve(float gravity, float maxSpeed)
        {
            _gravity = gravity;
            _maxSpeed = maxSpeed;
            _accelerationTime = maxSpeed / gravity;                      // v = g * t
            _accelerationDistance = maxSpeed * maxSpeed / (2f * gravity); // d = v^2 / 2g
        }

        public float GetDistance(float time)
        {
            return time < _accelerationTime
                ? 0.5f * _gravity * time * time
                : _accelerationDistance + _maxSpeed * (time - _accelerationTime);
        }

        /// <summary>Inverse of <see cref="GetDistance"/>: when a fall of this distance ends.</summary>
        public float GetDuration(float distance)
        {
            return distance < _accelerationDistance
                ? Mathf.Sqrt(2f * distance / _gravity)
                : _accelerationTime + (distance - _accelerationDistance) / _maxSpeed;
        }
    }
}